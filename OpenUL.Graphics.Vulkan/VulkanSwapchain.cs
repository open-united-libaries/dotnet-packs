using OpenUL.Drawing;
using OpenUL.Windowing;
using OpenUL.Windowing.Platform;
using Silk.NET.Vulkan;
using Silk.NET.Vulkan.Extensions.KHR;
using VkSemaphore = Silk.NET.Vulkan.Semaphore;

namespace OpenUL.Graphics.Vulkan;

internal sealed unsafe class VulkanSwapchain : ISwapchain
{
  private readonly VulkanDevice Device;
  private readonly KhrSurface KhrSurface;
  private readonly KhrSwapchain KhrSwapchain;
  private readonly SurfaceKHR Surface;
  private readonly bool VSync;
  private readonly TextureFormat PreferredFormat;

  private SwapchainKHR Swapchain;
  private Image[] Images = [];
  private ImageView[] ImageViews = [];
  private VulkanTexture[] Textures = [];

  internal VkSemaphore ImageAvailableSemaphore;
  internal VkSemaphore RenderFinishedSemaphore;
  internal Fence InFlightFence;

  private bool NeedsResize;
  private bool Disposed;

  public VulkanSwapchain(VulkanDevice device, SwapchainDesc desc)
  {
    Device = device;
    VSync = desc.VSync;
    PreferredFormat = desc.Format;

    if (!device.Vk.TryGetInstanceExtension(device.Instance, out KhrSurface))
    {
      throw new NotSupportedException("VK_KHR_surface extension is not available.");
    }
    if (!device.Vk.TryGetDeviceExtension(device.Instance, device.Device, out KhrSwapchain))
    {
      throw new NotSupportedException("VK_KHR_swapchain extension is not available.");
    }

    Surface = CreateSurface(device, desc.WindowHandle);

    var semInfo = new SemaphoreCreateInfo { SType = StructureType.SemaphoreCreateInfo };
    VulkanHelpers.Check(device.Vk.CreateSemaphore(device.Device, &semInfo, null, out ImageAvailableSemaphore), nameof(Vk.CreateSemaphore));
    VulkanHelpers.Check(device.Vk.CreateSemaphore(device.Device, &semInfo, null, out RenderFinishedSemaphore), nameof(Vk.CreateSemaphore));

    var fenceInfo = new FenceCreateInfo
    {
      SType = StructureType.FenceCreateInfo,
      Flags = FenceCreateFlags.SignaledBit,
    };
    VulkanHelpers.Check(device.Vk.CreateFence(device.Device, &fenceInfo, null, out InFlightFence), nameof(Vk.CreateFence));

    CreateSwapchainResources(desc.Size);
  }

  public PixelSize Size { get; private set; }
  public TextureFormat Format { get; private set; }

  private static SurfaceKHR CreateSurface(VulkanDevice device, WindowHandle windowHandle)
  {
    if (windowHandle.TryGet<X11WindowHandle>() is { } x11)
    {
      if (!device.Vk.TryGetInstanceExtension(device.Instance, out KhrXlibSurface xlib))
      {
        throw new NotSupportedException("VK_KHR_xlib_surface extension is not available.");
      }
      var info = new XlibSurfaceCreateInfoKHR
      {
        SType = StructureType.XlibSurfaceCreateInfoKhr,
        Dpy = (nint*)x11.Display,
        Window = (nint)x11.Window,
      };
      VulkanHelpers.Check(xlib.CreateXlibSurface(device.Instance, &info, null, out SurfaceKHR surface), nameof(KhrXlibSurface.CreateXlibSurface));
      return surface;
    }

    if (windowHandle.TryGet<WaylandWindowHandle>() is { } wl)
    {
      if (!device.Vk.TryGetInstanceExtension(device.Instance, out KhrWaylandSurface wayland))
      {
        throw new NotSupportedException("VK_KHR_wayland_surface extension is not available.");
      }
      var info = new WaylandSurfaceCreateInfoKHR
      {
        SType = StructureType.WaylandSurfaceCreateInfoKhr,
        Display = (nint*)wl.Display,
        Surface = (nint*)wl.Surface,
      };
      VulkanHelpers.Check(wayland.CreateWaylandSurface(device.Instance, &info, null, out SurfaceKHR surface), nameof(KhrWaylandSurface.CreateWaylandSurface));
      return surface;
    }

    if (windowHandle.TryGet<Win32WindowHandle>() is { } win32)
    {
      if (!device.Vk.TryGetInstanceExtension(device.Instance, out KhrWin32Surface win32Ext))
      {
        throw new NotSupportedException("VK_KHR_win32_surface extension is not available.");
      }
      var info = new Win32SurfaceCreateInfoKHR
      {
        SType = StructureType.Win32SurfaceCreateInfoKhr,
        Hinstance = win32.HInstance,
        Hwnd = win32.HWnd,
      };
      VulkanHelpers.Check(win32Ext.CreateWin32Surface(device.Instance, &info, null, out SurfaceKHR surface), nameof(KhrWin32Surface.CreateWin32Surface));
      return surface;
    }

    throw new NotSupportedException("Unsupported WindowHandle platform for Vulkan surface creation.");
  }

  private void CreateSwapchainResources(PixelSize requestedSize)
  {
    VulkanHelpers.Check(
      KhrSurface.GetPhysicalDeviceSurfaceCapabilities(Device.PhysicalDevice, Surface, out SurfaceCapabilitiesKHR caps),
      nameof(KhrSurface.GetPhysicalDeviceSurfaceCapabilities));

    uint formatCount = 0;
    KhrSurface.GetPhysicalDeviceSurfaceFormats(Device.PhysicalDevice, Surface, &formatCount, null);
    Span<SurfaceFormatKHR> formats = stackalloc SurfaceFormatKHR[(int)formatCount];
    fixed (SurfaceFormatKHR* pFormats = formats)
    {
      KhrSurface.GetPhysicalDeviceSurfaceFormats(Device.PhysicalDevice, Surface, &formatCount, pFormats);
    }

    Format targetVkFmt = VulkanHelpers.ToVkFormat(PreferredFormat);
    SurfaceFormatKHR chosenFormat = formats[0];
    for (int i = 0; i < formats.Length; i++)
    {
      if (formats[i].Format == targetVkFmt && formats[i].ColorSpace == ColorSpaceKHR.SpaceSrgbNonlinearKhr)
      {
        chosenFormat = formats[i];
        break;
      }
    }

    uint presentModeCount = 0;
    KhrSurface.GetPhysicalDeviceSurfacePresentModes(Device.PhysicalDevice, Surface, &presentModeCount, null);
    Span<PresentModeKHR> modes = stackalloc PresentModeKHR[(int)presentModeCount];
    fixed (PresentModeKHR* pModes = modes)
    {
      KhrSurface.GetPhysicalDeviceSurfacePresentModes(Device.PhysicalDevice, Surface, &presentModeCount, pModes);
    }

    PresentModeKHR chosenMode = PresentModeKHR.FifoKhr;
    if (!VSync)
    {
      for (int i = 0; i < modes.Length; i++)
      {
        if (modes[i] == PresentModeKHR.MailboxKhr || modes[i] == PresentModeKHR.ImmediateKhr)
        {
          chosenMode = modes[i];
          break;
        }
      }
    }

    Extent2D extent = caps.CurrentExtent.Width != uint.MaxValue
      ? caps.CurrentExtent
      : new Extent2D(
          Math.Clamp((uint)requestedSize.Width, caps.MinImageExtent.Width, caps.MaxImageExtent.Width),
          Math.Clamp((uint)requestedSize.Height, caps.MinImageExtent.Height, caps.MaxImageExtent.Height));

    uint imageCount = caps.MinImageCount + 1;
    if (caps.MaxImageCount > 0 && imageCount > caps.MaxImageCount)
    {
      imageCount = caps.MaxImageCount;
    }

    var createInfo = new SwapchainCreateInfoKHR
    {
      SType = StructureType.SwapchainCreateInfoKhr,
      Surface = Surface,
      MinImageCount = imageCount,
      ImageFormat = chosenFormat.Format,
      ImageColorSpace = chosenFormat.ColorSpace,
      ImageExtent = extent,
      ImageArrayLayers = 1,
      ImageUsage = ImageUsageFlags.ColorAttachmentBit | ImageUsageFlags.TransferDstBit,
      ImageSharingMode = SharingMode.Exclusive,
      PreTransform = caps.CurrentTransform,
      CompositeAlpha = CompositeAlphaFlagsKHR.OpaqueBitKhr,
      PresentMode = chosenMode,
      Clipped = true,
      OldSwapchain = Swapchain,
    };

    SwapchainKHR oldSwapchain = Swapchain;
    VulkanHelpers.Check(KhrSwapchain.CreateSwapchain(Device.Device, &createInfo, null, out Swapchain), nameof(KhrSwapchain.CreateSwapchain));

    DestroyImageViews();
    if (oldSwapchain.Handle != 0)
    {
      KhrSwapchain.DestroySwapchain(Device.Device, oldSwapchain, null);
    }

    Size = new PixelSize((int)extent.Width, (int)extent.Height);
    Format = VulkanHelpers.FromVkFormat(chosenFormat.Format);

    uint actualCount = 0;
    KhrSwapchain.GetSwapchainImages(Device.Device, Swapchain, &actualCount, null);
    Images = new Image[actualCount];
    fixed (Image* pImages = Images)
    {
      KhrSwapchain.GetSwapchainImages(Device.Device, Swapchain, &actualCount, pImages);
    }

    ImageViews = new ImageView[actualCount];
    Textures = new VulkanTexture[actualCount];
    for (int i = 0; i < actualCount; i++)
    {
      var viewInfo = new ImageViewCreateInfo
      {
        SType = StructureType.ImageViewCreateInfo,
        Image = Images[i],
        ViewType = ImageViewType.Type2D,
        Format = chosenFormat.Format,
        SubresourceRange = new ImageSubresourceRange
        {
          AspectMask = ImageAspectFlags.ColorBit,
          BaseMipLevel = 0,
          LevelCount = 1,
          BaseArrayLayer = 0,
          LayerCount = 1,
        },
      };
      VulkanHelpers.Check(Device.Vk.CreateImageView(Device.Device, &viewInfo, null, out ImageViews[i]), nameof(Vk.CreateImageView));
      Textures[i] = new VulkanTexture(Device, Images[i], ImageViews[i], Size.Width, Size.Height, Format);
    }
  }

  public void Resize(PixelSize size)
  {
    if (size.Width <= 0 || size.Height <= 0)
    {
      return;
    }
    Device.WaitIdle();
    CreateSwapchainResources(size);
  }

  public ISwapchainFrame? AcquireNextFrame()
  {
    if (Size.Width <= 0 || Size.Height <= 0)
    {
      return null;
    }

    if (NeedsResize)
    {
      NeedsResize = false;
      Resize(Size);
    }

    Fence fence = InFlightFence;
    VulkanHelpers.Check(Device.Vk.WaitForFences(Device.Device, 1, &fence, true, ulong.MaxValue), nameof(Vk.WaitForFences));
    Device.FlushPendingCommandBuffers();

    uint imageIndex = 0;
    Result res = KhrSwapchain.AcquireNextImage(Device.Device, Swapchain, ulong.MaxValue, ImageAvailableSemaphore, default, &imageIndex);
    if (res == Result.ErrorOutOfDateKhr)
    {
      Resize(Size);
      return null;
    }
    if (res != Result.Success && res != Result.SuboptimalKhr)
    {
      VulkanHelpers.Check(res, nameof(KhrSwapchain.AcquireNextImage));
    }

    VulkanHelpers.Check(Device.Vk.ResetFences(Device.Device, 1, &fence), nameof(Vk.ResetFences));
    Device.ActiveSwapchain = this;
    return new VulkanSwapchainFrame(this, imageIndex, Textures[imageIndex].DefaultView);
  }

  internal void PresentFrame(uint imageIndex)
  {
    Device.ActiveSwapchain = null;
    VkSemaphore waitSem = RenderFinishedSemaphore;
    SwapchainKHR sc = Swapchain;

    var presentInfo = new PresentInfoKHR
    {
      SType = StructureType.PresentInfoKhr,
      WaitSemaphoreCount = 1,
      PWaitSemaphores = &waitSem,
      SwapchainCount = 1,
      PSwapchains = &sc,
      PImageIndices = &imageIndex,
    };

    Result res = KhrSwapchain.QueuePresent(Device.GraphicsQueue, &presentInfo);
    if (res == Result.ErrorOutOfDateKhr)
    {
      NeedsResize = true;
    }
    else if (res != Result.Success && res != Result.SuboptimalKhr)
    {
      VulkanHelpers.Check(res, nameof(KhrSwapchain.QueuePresent));
    }
  }

  internal void CancelFrame()
  {
    if (ReferenceEquals(Device.ActiveSwapchain, this))
    {
      Device.ActiveSwapchain = null;
    }
  }

  private void DestroyImageViews()
  {
    for (int i = 0; i < ImageViews.Length; i++)
    {
      if (ImageViews[i].Handle != 0)
      {
        Device.Vk.DestroyImageView(Device.Device, ImageViews[i], null);
      }
    }
    ImageViews = [];
    Textures = [];
  }

  public void Dispose()
  {
    if (Disposed) return;
    Disposed = true;

    Device.WaitIdle();
    DestroyImageViews();
    if (Swapchain.Handle != 0)
    {
      KhrSwapchain.DestroySwapchain(Device.Device, Swapchain, null);
    }
    Device.Vk.DestroySemaphore(Device.Device, ImageAvailableSemaphore, null);
    Device.Vk.DestroySemaphore(Device.Device, RenderFinishedSemaphore, null);
    Device.Vk.DestroyFence(Device.Device, InFlightFence, null);
    KhrSurface.DestroySurface(Device.Instance, Surface, null);
  }
}
