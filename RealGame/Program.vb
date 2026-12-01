option strict off
option infer on
option explicit off
option compare binary

imports OpenUL.Manshell
imports OpenUL.Manshell.Common
imports OpenUL.Windowing
imports OpenUL.Windowing.Desktop
imports OpenUL.Windowing.GLFW
imports OpenUL.Utility.Unsafe
imports OpenUL.Utility.RefCounted

public module Program

  public sub Main
    dim arr = new RCArray(of integer)(30)
    ProcessArray(arr)
    arr.Dispose
  end sub

  public sub ProcessArray(array as RC(of RCArray(of integer)))
    dim array_ = array.Object
    for each elem in array_
      Console.Writeline(elem)
    next
    array_.Dispose
  end sub

end module