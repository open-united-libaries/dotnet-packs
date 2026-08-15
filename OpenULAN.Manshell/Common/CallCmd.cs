using System.Numerics;
using System.Reflection;
using System.Runtime.InteropServices;
using VB = Microsoft.VisualBasic;

namespace OpenULAN.Manshell.Common;

public sealed class CallCmd : ManshellCmd
{
  public override Type[] Args { get; } =
  [
    typeof(ManshellAnyArg),
    typeof(ManshellNameArg),
    typeof(object[]),
    typeof(object[]),
    typeof(ManshellNameArg),
  ];
  public override int MinimumArgs => 4;
  public override string[] Names { get; } = ["call"];

  protected override object? OnRun(ManshellContext context, ReadOnlySpan<ManshellArg> args)
  {
    var self = args[0];
    var methodName = args[1].Name;
    var typeArgObjs = args[2].Value as object?[] ?? throw new InvalidOperationException();
    var objParams = args[3].Value as object?[] ?? throw new InvalidOperationException();
    var typeParams = new Type[objParams.Length];
    for (uint i = 0; i < objParams.Length; i++)
    {
      typeParams[i] = objParams[i]?.GetType() ?? typeof(object);
    }
    object? selfObj = context.GetValue(self);

    if (selfObj == null)
    {
      context.LastException = new NullReferenceException();
      return null;
    }

    Type type = selfObj as Type ?? selfObj.GetType();

    MethodInfo? methInfo;
    if (typeArgObjs.Length == 0)
    {
      methInfo = type.GetMethod(methodName, typeParams);
    }
    else
    {
      var typeArgs = new Type[typeArgObjs.Length];
      for (int i = 0; i < typeArgObjs.Length; i++)
      {
        if (typeArgObjs[i] is not Type typeArg)
        {
          context.LastException = new InvalidOperationException("Expected a Type for each generic type argument");
          return null;
        }
        typeArgs[i] = typeArg;
      }

      methInfo = ResolveGenericMethod(type, methodName, typeArgs, typeParams);
    }

    if (methInfo != null)
    {
      var resultObj = methInfo.Invoke((object)type == selfObj && methInfo.IsStatic ? null : selfObj, objParams);
      if (args.Length > 4)
      {
        var resultName = args[4].Name;
        context.SetVar(resultName, resultObj);
      }
      else
      {
        return resultObj;
      }
      return null;
    }

    context.LastException = new MemberAccessException();
    return null;
  }

  private static MethodInfo? ResolveGenericMethod(Type type, string methodName, Type[] typeArgs, Type[] typeParams)
  {
    foreach (var candidate in type.GetMethods())
    {
      if (candidate.Name != methodName || !candidate.IsGenericMethodDefinition)
      {
        continue;
      }
      if (candidate.GetGenericArguments().Length != typeArgs.Length)
      {
        continue;
      }

      MethodInfo constructed;
      try
      {
        constructed = candidate.MakeGenericMethod(typeArgs);
      }
      catch (ArgumentException)
      {
        continue;
      }

      var parameters = constructed.GetParameters();
      if (parameters.Length != typeParams.Length)
      {
        continue;
      }

      bool match = true;
      for (int i = 0; i < parameters.Length; i++)
      {
        if (parameters[i].ParameterType != typeParams[i])
        {
          match = false;
          break;
        }
      }

      if (match)
      {
        return constructed;
      }
    }

    return null;
  }
}
