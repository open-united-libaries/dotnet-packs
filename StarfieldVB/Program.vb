' option strict on
' option infer on

' imports System
' imports System.Diagnostics
' imports System.Threading
' imports System.Threading.Tasks
' imports OpenUL.Devices
' imports OpenUL.Devices.Events
' imports OpenUL.Drawing
' imports OpenUL.Graphics
' imports OpenUL.Graphics.Minimal2D
' imports OpenUL.Graphics.Vulkan
' imports OpenUL.Windowing
' imports OpenUL.Windowing.Desktop
' imports OpenUL.Windowing.Events
' imports OpenUL.Windowing.GLFW

' public module Program

'   private structure Star
'     public X as single
'     public Y as single
'     public Z as single
'     public PrevZ as single
'     public Tint as single
'   end structure

'   private const StarCount as integer = 450
'   private readonly Rng as new Random()
'   private readonly Stars(StarCount - 1) as Star

'   private Window as GLFWWindow
'   private Keyboard as IKeyboard
'   private RenderTask as Task

'   private Running as integer = 1
'   private HasPendingResize as integer = 0
'   private PendingWidth as integer = 0
'   private PendingHeight as integer = 0

'   public sub Main()
'     for i = 0 to StarCount - 1
'       Stars(i) = NewStar(randomDepth:=true)
'     next

'     dim windowing = GLFWProvider.Backend
'     dim props as new DesktopWindowProps("OpenUL VB.NET Starfield (Threaded)", 960, 640) with {.Resizable = true}
'     Window = windowing.OpenWindow(props)
'     Keyboard = Window.GetFirstDevice(of IKeyboard)()

'     addhandler Window.Resized, addressof OnResized
'     if Keyboard isnot nothing then
'       addhandler Keyboard.KeyDown, addressof OnKeyDown
'     end if

'     Window.Show()

'     ' Render loop runs on its own task while the main thread only pumps OS window events
'     RenderTask = Task.Run(addressof RenderLoop)

'     while windowing.OpenCount > 0
'       windowing.WaitEvents()
'       if Window.ShouldClose then StopRenderThread()
'       windowing.UpdateAllClients()
'     end while

'     StopRenderThread()
'     Window.Dispose()
'     windowing.Dispose()
'   end sub

'   private sub RenderLoop()
'     dim canvas = Canvas2D.Create(Of VulkanProvider)(Window)

'     dim baseSpeed as single = 0.45F
'     dim bg as new ColorRGBA(of single)(0.02F, 0.025F, 0.06F, 1.0F)
'     dim clock = Stopwatch.StartNew()
'     dim lastTime = clock.Elapsed.TotalSeconds

'     while Volatile.Read(Running) <> 0
'       if Interlocked.Exchange(HasPendingResize, 0) <> 0 then
'         dim rw = Volatile.Read(PendingWidth)
'         dim rh = Volatile.Read(PendingHeight)
'         if rw > 0 andalso rh > 0 then
'           canvas.Resize(new PixelSize(rw, rh))
'         end if
'       end if

'       dim now = clock.Elapsed.TotalSeconds
'       dim dt = csng(Math.Clamp(now - lastTime, 0.0, 0.05))
'       lastTime = now

'       dim hyperdrive = false
'       if Keyboard isnot nothing then
'         if Keyboard.IsKeyDown(Key.Up) orelse Keyboard.IsKeyDown(Key.W) then baseSpeed = Math.Min(2.5F, baseSpeed + 1.2F * dt)
'         if Keyboard.IsKeyDown(Key.Down) orelse Keyboard.IsKeyDown(Key.S) then baseSpeed = Math.Max(0.1F, baseSpeed - 1.2F * dt)
'         hyperdrive = Keyboard.IsKeyDown(Key.Space)
'       end if

'       dim speed = if(hyperdrive, baseSpeed * 4.5F, baseSpeed)
'       dim w = csng(canvas.Width)
'       dim h = csng(canvas.Height)
'       dim cx = w * 0.5F
'       dim cy = h * 0.5F
'       dim scale = Math.Min(w, h) * 0.55F

'       canvas.Clear(bg)

'       for i = 0 to StarCount - 1
'         Stars(i).PrevZ = Stars(i).Z
'         Stars(i).Z -= speed * dt

'         if Stars(i).Z <= 0.015F then
'           Stars(i) = NewStar(randomDepth:=false)
'           continue for
'         end if

'         dim sx = cx + (Stars(i).X / Stars(i).Z) * scale
'         dim sy = cy + (Stars(i).Y / Stars(i).Z) * scale

'         if sx < -20 orelse sx > w + 20 orelse sy < -20 orelse sy > h + 20 then
'           Stars(i) = NewStar(randomDepth:=false)
'           continue for
'         end if

'         dim trailZ = if(hyperdrive, Math.Min(1.0F, Stars(i).PrevZ + 0.06F), Stars(i).PrevZ)
'         dim px = cx + (Stars(i).X / trailZ) * scale
'         dim py = cy + (Stars(i).Y / trailZ) * scale

'         dim brightness = Math.Clamp(1.15F - Stars(i).Z, 0.1F, 1.0F)
'         dim r = if(hyperdrive, brightness * 0.55F, brightness * (0.85F + 0.15F * Stars(i).Tint))
'         dim g = if(hyperdrive, brightness * 0.85F, brightness * 0.92F)
'         dim b = brightness
'         dim color as new ColorRGBA(of single)(r, g, b, 1.0F)

'         dim size = Math.Clamp((1.0F - Stars(i).Z) * 3.5F, 0.8F, 4.0F)
'         canvas.DrawLine(px, py, sx, sy, color, size * 0.85F)
'         canvas.FillCircle(sx, sy, size * 0.55F, color, 8)
'       next

'       canvas.Render()
'     end while

'     canvas.Dispose()
'   end sub

'   private sub StopRenderThread()
'     Volatile.Write(Running, 0)
'     if RenderTask isnot nothing then
'       RenderTask.Wait()
'       RenderTask = nothing
'     end if
'   end sub

'   private sub OnResized(args as WindowResizedEventArgs)
'     Volatile.Write(PendingWidth, args.Width)
'     Volatile.Write(PendingHeight, args.Height)
'     Interlocked.Exchange(HasPendingResize, 1)
'   end sub

'   private sub OnKeyDown(args as KeyEventArgs)
'     if args.Key = Key.Escape then
'       Window.Close()
'     end if
'   end sub

'   private function NewStar(randomDepth as boolean) as Star
'     dim z = if(randomDepth, csng(Rng.NextDouble() * 0.95 + 0.05), 1.0F)
'     return new Star with {
'       .X = csng(Rng.NextDouble() * 2.0 - 1.0),
'       .Y = csng(Rng.NextDouble() * 2.0 - 1.0),
'       .Z = z,
'       .PrevZ = z,
'       .Tint = csng(Rng.NextDouble())
'     }
'   end function

' end module
