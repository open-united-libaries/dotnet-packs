using OpenULAN.Windowing.Desktop;
using OpenULAN.Windowing.Desktop.Events;
using OpenULAN.Windowing.Events;
using OpenULAN.Windowing.GLFW;

WindowServer server1 = new();
var task1 = Task.Run(server1.Run);

WindowServer server2 = new();
var task2 = Task.Run(server2.Run);

Task.WaitAll(task1, task2);

// PERFECT