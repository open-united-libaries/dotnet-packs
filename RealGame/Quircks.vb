option strict off
option infer on
option explicit off
option compare binary

imports System
Imports System.Runtime.CompilerServices

public module Quircks
  public sub Foo
    FileOpen(1, "/dev/stdout", OpenMode.Output)
    PrintLine(1, "Hello")
    dim x = #12/3/2020#
    dim col = new Collection
    dim a% = 10i
    dim b# = 40r
    dim c$ = "str"
    dim d! = 20.53f
    dim e@ = 29.32d
    dim f& = 39l
    dim g = "s"c
    dim xml =
      <Person>
        <Id>
          <Name><%= c$ %></>
          <BirthDate><%= x %></>
        </>
        <Roles>
          <%= col %>
        </>
      </>

    dim idE = xml.<Id>
    dim nameE = xml.<Id>.<Name>
    dim rolesE = xml.<Roles>

    dim id = xml.@Id
    dim name = xml.<Id>.@Name
    dim roles = xml.@Roles

    dim arr$()
    redim arr$(30)
    for i = 1 to arr.Length step 2

    next

    for each x in arr
    next
    col.Add(10) : col.Add(x, cstr(x))
    erase arr
  end sub

  public function DoDo
    DoDo = new integer
  end function
end module