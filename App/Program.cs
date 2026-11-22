
using System.Reflection.Metadata;
using System.Runtime.InteropServices;
using OpenUL.Assets;
using OpenUL.Audio;
using OpenUL.Audio.FFmpeg;
using OpenUL.Imaging;
using OpenUL.Imaging.STB;
using OpenUL.Utility.RefCounted;
using OpenUL.Windowing;
using OpenUL.Windowing.Desktop;
using OpenUL.Windowing.GLFW;
using OpenUL.Windowing.Platform;

var props = new DesktopWindowProps("title", 800, 600)
{
  Resizable = true
};

using var backend = WindowingBackend.Select(GLFWProvider.Backend);
using var window1 = Window.OpenDesktop<GLFWProvider>(props);
using var window2 = backend.OpenWindow(props);
window1.Show();
window2.Show();

var image = Image.Create(800, 600, ImageChannels.RGBA, ImageChannelFormat.Byte);
for (int i = 0; i < image.Data.Length; i++)
{
  image.Data[i] = (i % 4) switch
  {
    0 => 255,
    1 => 0,
    2 => 255,
    3 => 255,
    _ => 0,
  };
}

using var diskAssets = new FileProvider("assets");
using (diskAssets.BeginOwning())
{
  var ffmpegOptions = new FFmpegLoadOptions()
  {
    LengthMode = FFmpegLengthMode.Measure,
  };

  STBImage.Save(diskAssets.OwnedStream("result.png", StreamLookupMode.Create), image);
  using var music1 =
    FFmpegAudio.Load(diskAssets.DetachedStream("Epoch.wav", StreamLookupMode.Find), ffmpegOptions);
  using var music2 =
    FFmpegAudio.Load(diskAssets.DetachedStream("PassingDownTheTorch.mp3", StreamLookupMode.Find), ffmpegOptions);

  Console.WriteLine($"music1.Duration = {music1.Duration}");
  Console.WriteLine($"music2.Duration = {music2.Duration}");
}

while (backend.OpenCount > 0)
{
  Window.PollEvents<GLFWProvider>();
  Window.UpdateAllClients<GLFWProvider>();
}