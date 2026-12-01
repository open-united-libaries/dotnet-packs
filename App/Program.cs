
using System.Diagnostics.CodeAnalysis;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Xml.Serialization;
using OpenUL.Assets;
using OpenUL.Audio;
using OpenUL.Audio.ALSA;
using OpenUL.Audio.FFmpeg;
using OpenUL.Devices;
using OpenUL.Imaging;
using OpenUL.Imaging.STB;
using OpenUL.Windowing;
using OpenUL.Windowing.Desktop;
using OpenUL.Windowing.GLFW;
//using QXAudio = QuantiX.Engine.Audio;

var props = new DesktopWindowProps("title", 800, 600)
{
  Resizable = true
};

using var backend = WindowingBackend.SelectDesktop<GLFWWindow>(GLFWProvider.Backend);
using var window1 = backend.OpenWindow(props);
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

using var assetManager = new AssetManagerBuilder()
  .Map<Image, STBImage>()
  .MapLoader<FFmpegDecoder, FFmpegAudio>()
  .Create(new FileProvider("assets"));


assetManager.Save("result.png", image);
using var music1 = assetManager.Load<FFmpegDecoder>("4. Another Visitor.mp3");

Console.WriteLine($"music1.Duration = {music1.Duration}");

using var player = AudioPlayer.Create(AudioFormat.Stereo16Bit);
using var mixer = new AudioMixer(player.Format);
var controller = mixer.Add(music1);
player.TryLoad(mixer);
player.Play();

controller.EndOfPlayback += controller.Reset;
controller.EndOfPlayback += controller.Play;
controller.Play();

var keyboard = window1.GetFirstDevice<IKeyboard>();
if (keyboard == null)
{
  throw new DeviceException("Not available in the current GLFW context.", keyboard);
}


bool playing = true;
keyboard.KeyDown += (args) =>
{
  if (args.Key == Key.Space)
  {
    if (playing)
    {
      controller.Pause();
    }
    else
    {
      controller.Play();
    }
    playing = !playing;
  }

  if (args.Key == Key.Left)
  {
    controller.Seek(TimeSpan.FromSeconds(-2), SeekOrigin.Current);
  }

  if (args.Key == Key.Right)
  {
    controller.Seek(TimeSpan.FromSeconds(2), SeekOrigin.Current);
  }
};

while (backend.OpenCount > 0)
{
  backend.PollEvents();
  backend.UpdateAllClients();
}