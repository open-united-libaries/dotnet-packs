Imports System
Imports OpenULAN.Windowing.Desktop
Imports OpenULAN.Windowing
Imports OpenULAN.Windowing.GLFW

Module Program
  Sub Main(args As String())
    Dim backend = DesktopWindowingBackend.SelectContract(Of IDesktopWindow)({GLFWWindowingBackend.Instance})
    Dim win = CallByName(backend, "OpenWindow", CallType.Method)
    CallByName(win, "Show", CallType.Method)
    While CallByName(win, "Update", CallType.Method)
      CallByName(backend, "PollEvents", CallType.Method)
      Dim col As New Collection
      col.Add("Hehe", 10)
    End While
  End Sub
End Module
