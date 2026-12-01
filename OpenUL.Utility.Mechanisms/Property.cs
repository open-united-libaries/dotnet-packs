using System.Diagnostics.CodeAnalysis;

namespace OpenUL.Utility.Mechanisms;

public delegate T Getter<T>(ref T field);
public delegate void Setter<T>(ref T field, T value);

public struct Property<T>
{
  public Property(T initialized, Getter<T>? get = default, Setter<T>? set = default)
  {
    Field = initialized;
    this.Getter = get ?? DefaultGetter;
    this.Setter = set ?? DefaultSetter;
  }
  public Setter<T>? set { init { if (value != null) Setter = value; } }
  public Getter<T>? get { init { if (value != null) Getter = value; } }


  private readonly Setter<T> Setter;
  private readonly Getter<T> Getter;
  private T Field;
  public T Get() => Getter(ref Field);
  public void Set(T value) => Setter(ref Field, value);

  public static readonly Getter<T> DefaultGetter = (ref field) => field;
  public static readonly Setter<T> DefaultSetter = (ref field, value) => field = value;
}


public struct GetProperty<T>
{
  public GetProperty(T initialized, Getter<T>? get = default)
  {
    this.Getter = get ?? Property<T>.DefaultGetter;
    Field = initialized;
  }

  public readonly Getter<T>? get { init { if (value != null) Getter = value; } }

  private readonly Getter<T> Getter;
  private T Field;
  public T Get() => Getter(ref Field);
}

public struct SetProperty<T>
{
  public SetProperty(T initialized, Setter<T>? set = default)
  {
    Setter = set ?? Property<T>.DefaultSetter;
    Field = initialized;
  }

  public readonly Setter<T>? set { init { if (value != null) Setter = value; } }

  private readonly Setter<T> Setter;
  private T Field;
  public void Set(T value) => Setter(ref Field, value);
}