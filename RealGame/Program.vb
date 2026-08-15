Imports System
Imports OpenULAN.Windowing.Desktop
Imports OpenULAN.Windowing.GLFW

Module Program
  Sub Main(args As String())
    Dim backend = DesktopWindowingBackend.Select({GLFWWindowingBackend.Instance})
    Dim win = CallByName(backend, "OpenWindow", CallType.Method)
    CallByName(win, "Show", CallType.Method)
    Dim res = MsgBox("Hello", MsgBoxStyle.DefaultButton1, "Lol")
    While CallByName(win, "Update", CallType.Method)
      CallByName(backend, "PollEvents", CallType.Method)
      Dim col As New Collection
      Dim x = col(10)
      x = 10
    End While
  End Sub
End Module
