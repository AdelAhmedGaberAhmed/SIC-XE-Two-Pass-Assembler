using SicXeAssembler.Interfaces;

namespace SicXeAssembler.Tables;

/// <summary>Owner: Engy. Used by Seif for format 2.</summary>
public class RegisterTable : IRegisterTable
{
    private static readonly Dictionary<string, int> Registers = new(StringComparer.OrdinalIgnoreCase)
    {
        ["A"] = 0, ["X"] = 1, ["L"] = 2, ["B"] = 3, ["S"] = 4,
        ["T"] = 5, ["F"] = 6, ["PC"] = 8, ["SW"] = 9
    };

    public bool TryGetNumber(string registerName, out int number) =>
        throw new NotImplementedException("Engy: RegisterTable.TryGetNumber");
}
