using SicXeAssembler.Models;

namespace SicXeAssembler.Interfaces;

public interface IOpcodeTable
{
    void Load(string filePath);

    bool TryGet(string mnemonic, out InstructionDefinition? definition);

    IReadOnlyCollection<InstructionDefinition> GetAll();
}
