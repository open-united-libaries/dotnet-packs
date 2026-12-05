' imports OpenUL.Windowing
' imports OpenUL.Windowing.Desktop
' imports OpenUL.Windowing.Events
' imports OpenUL.Windowing.GLFW
' imports OpenUL.Devices
' imports OpenUL.Graphics
' imports OpenUL.Drawing
' imports OpenUL.Graphics.Minimal2D
' imports OpenUL.Graphics.Vulkan

' public module Game

'   public sub Main
'     dim windowBackend = GLFWProvider.Backend
'     dim window = windowBackend.OpenWindow(new DesktopWindowProps("Title", 800, 600) with {.Resizable = true})
'     window.Show

'     dim canvas = Canvas2D.Create(VulkanProvider.Backend, window, true)

'     dim x, y as integer
'     x = 0 : y = 0

'     while window.IsOpen
'       canvas.Clear(Color.BlackF)
'       canvas.DrawCircle(x, y, 100, Color.BlueF, 3)
'       if window.Keyboard.IsKeyDown(Key.D) then x += 1
'       if window.Keyboard.IsKeyDown(Key.A) then x -= 1
'       if window.Keyboard.IsKeyDown(Key.W) then y -= 1
'       if window.Keyboard.IsKeyDown(Key.S) then y += 1
'       canvas.Render

'       windowBackend.PollEvents
'       windowBackend.UpdateAllClients
'     end while

'     canvas.Dispose
'     windowBackend.Dispose
'   end sub

' end module