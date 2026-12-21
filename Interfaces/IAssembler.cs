using SicXeAssembler.Models;

namespace SicXeAssembler.Interfaces;

public interface IAssembler
{
    AssemblyResult Assemble(string sourcePath, InstructionSetType instructionSet);
}
