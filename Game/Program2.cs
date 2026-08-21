using System.Text.RegularExpressions;
using OpenULAN.Utility.RefCounted;

namespace Game;

internal static class Program2
{
  public static async Task Mains()
  {
    await RunFileTest();
  }

  private static Task RunFileTest()
  {
    using var files = new RCInputFiles()
    {
      ProgramInput = File.Open("program.in", FileMode.Open),
      UserInput = File.Open("user.in", FileMode.Open),
    };

    Console.WriteLine(nameof(RunFileTest));
    return Task.WhenAll(Dispatch(files));
  }

  private static Task[] Dispatch(RC<RCInputFiles> filesRC)
  {
    using var files = filesRC.Object;
    Console.WriteLine(nameof(Dispatch));
    return
    [
      ReadFilesAsync(files, "task1.out", 1000),
      ReadFilesAsync(files, "task2.out", 2000),
      ReadFilesAsync(files, "task3.out", 3000),
    ];
  }

  private static Task ReadFilesAsync(RC<RCInputFiles> filesRC, string output, int milliseconds)
  {
    using var files = filesRC.Object;

    return Task.Run(() => ReadFiles(files, output, milliseconds));
  }

  private static void ReadFiles(RC<RCInputFiles> filesRC, string output, int milliseconds)
  {
    using var files = filesRC.Object;

    StreamReader programReader = new(files.ProgramInput);
    StreamReader userReader = new(files.UserInput);

    using StreamWriter writer = new(File.Open(output, FileMode.Create));

    string? line;
    writer.WriteLine("program:");

    while (!programReader.EndOfStream)
    {
      line = programReader.ReadLine();
      writer.WriteLine(line);
      Console.WriteLine($"{output} <- {line}");
      Thread.Sleep(milliseconds);
    }

    writer.WriteLine("user:");

    while (!userReader.EndOfStream)
    {
      line = userReader.ReadLine();
      writer.WriteLine(line);
      Console.WriteLine($"{output} <- {line}");
      Thread.Sleep(milliseconds);
    }

    writer.Flush();
  }
}

public class RCInputFiles : RCObject
{
  public required FileStream UserInput { get; init; }
  public required FileStream ProgramInput { get; init; }

  protected override void OnTerminate()
  {
    Console.WriteLine(nameof(OnTerminate));
    UserInput.Dispose();
    ProgramInput.Dispose();
  }

  protected override void OnAquire()
  {
    Console.WriteLine($"Aquired: {RefCount}");
  }
  protected override void OnDispose()
  {
    Console.WriteLine($"Disposed: {RefCount}");
  }
}