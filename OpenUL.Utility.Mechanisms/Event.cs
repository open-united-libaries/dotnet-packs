using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using OpenUL.Utility.Collections;

namespace OpenUL.Utility.Mechanisms;

public abstract class MulticastEvent
{
  protected EventHeader Header;
  protected MulticastEvent(nint funcPtr)
  {
    Header.SingleInstance = funcPtr;
  }

  public void operator +=(MulticastEvent? other)
  {
    if (other == default)
    {
      return;
    }

    var count = other.Header.DelegationList.Count;
    Header.DelegationList.Capacity += count;
    for (int i = 0; i < count; i++)
    {
      Header.DelegationList.Add(other.Header.DelegationList[i]);
    }
  }

  public void operator -=(MulticastEvent? other)
  {
    if (other == default)
    {
      return;
    }
    var count = other.Header.DelegationList.Count;
    for (int i = 0; i < count; i++)
    {
      Header.DelegationList.Remove(other.Header.DelegationList[i]);
    }
  }


}

[StructLayout(LayoutKind.Explicit)]
public struct EventHeader
{
  [FieldOffset(0)]
  public nint SingleInstance;
  [FieldOffset(0)]
  public UnorderedArrayList<nint> DelegationList;
}