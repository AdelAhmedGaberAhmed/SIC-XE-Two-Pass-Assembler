using SicXeAssembler.Models;

namespace SicXeAssembler.Interfaces;

public interface IObjectProgramGenerator
{
    IReadOnlyList<ObjectProgram> Generate(AssemblyResult result);
}
