using SicXeAssembler.Interfaces;
using SicXeAssembler.Models;

namespace SicXeAssembler.Tables;

/// <summary>Instruction set loaded from JSON. Owner: Engy.</summary>
public class OpcodeTable : IOpcodeTable
{
    private readonly Dictionary<string, InstructionDefinition> _instructions =
        new(StringComparer.OrdinalIgnoreCase);

public void Load(string filePath)
{
    _instructions.Clear();

    IReadOnlyList<InstructionDto> instructions = ReadJson(filePath);

    foreach (InstructionDto dto in instructions)
    {
        InstructionDefinition definition = ToDefinition(dto);

        if (!_instructions.TryAdd(definition.Mnemonic, definition))
        {
            throw new FormatException(
                $"Duplicate instruction mnemonic: {definition.Mnemonic}");
        }
    }
}

    public bool TryGet(string mnemonic, out InstructionDefinition? definition) =>
        _instructions.TryGetValue(mnemonic, out definition);

    public IReadOnlyCollection<InstructionDefinition> GetAll() =>
        _instructions.Values.ToList();

private static IReadOnlyList<InstructionDto> ReadJson(string filePath)
{
    if (!File.Exists(filePath))
        throw new FileNotFoundException(
            $"Instruction set file was not found: {filePath}");

    string json = File.ReadAllText(filePath);

    var instructions =
        System.Text.Json.JsonSerializer.Deserialize<List<InstructionDto>>(json);

    if (instructions == null)
        throw new FormatException("Invalid instruction set JSON.");

    return instructions;
}

private static InstructionDefinition ToDefinition(InstructionDto dto)
{
    return new InstructionDefinition
    {
        Mnemonic = dto.Mnemonic,
        Opcode = ParseOpcode(dto.Opcode),
        Formats = dto.Formats
    };
}

private static byte ParseOpcode(string hex)
{
    if (string.IsNullOrWhiteSpace(hex))
        throw new FormatException("Opcode cannot be empty.");

    try
    {
        return Convert.ToByte(hex, 16);
    }
    catch (FormatException)
    {
        throw new FormatException($"Invalid hexadecimal opcode: {hex}");
    }
    catch (OverflowException)
    {
        throw new FormatException($"Opcode is out of byte range: {hex}");
    }
}

    /// <summary>Shape of the JSON, where the opcode is a hex string.</summary>
    private sealed record InstructionDto(string Mnemonic, string Opcode, List<int> Formats);
}
