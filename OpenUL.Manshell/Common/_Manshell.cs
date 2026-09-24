using System.Numerics;

namespace OpenUL.Manshell.Common;

public static class ManshellLib
{
  public static IReadOnlyList<ManshellCmd> Common { get; } =
  [
    new HelpCmd(),
    new CallCmd(),
    new ClearCmd(),
    new ExitCmd(),
    new CmdCmd(),

    new GetCmd(),
    new Get_AtCmd(),
    new Get_TypeCmd(),

    new SetCmd(),
    new Set_AtCmd(),

    new List_MembersCmd(),
    new List_TypesCmd(),
    new List_VarsCmd(),

    new NewCmd(),
    new New_ArrayCmd(),

    new Read_InCmd(),
    new Write_OutCmd(),
  ];

  public static IReadOnlyList<ManshellCmd> All { get; } =
  [
    new HelpCmd(),
    new CallCmd(),
    new ClearCmd(),
    new ExitCmd(),
    new CmdCmd(),
    new WhileCmd(),

    new GetCmd(),
    new Get_AtCmd(),
    new Get_DirCmd(),
    new Get_TypeCmd(),

    new SetCmd(),
    new Set_AtCmd(),
    new Set_DirCmd(),

    new List_AssembliesCmd(),
    new List_DirCmd(),
    new List_MembersCmd(),
    new List_TypesCmd(),
    new List_VarsCmd(),

    new Load_AssemblyCmd(),

    new NewCmd(),
    new New_ArrayCmd(),

    new Read_FileCmd(),
    new Read_InCmd(),

    new Write_FileCmd(),
    new Write_ErrCmd(),
    new Write_OutCmd(),
  ];

  public static IReadOnlyList<ManshellCmd> Assembly { get; } =
  [
    new List_AssembliesCmd(),
    new Load_AssemblyCmd(),
  ];

  public static IReadOnlyList<ManshellCmd> IO { get; } =
  [
    new Get_DirCmd(),
    new Set_DirCmd(),

    new List_DirCmd(),

    new Read_FileCmd(),
    new Write_FileCmd(),
  ];
}