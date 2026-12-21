using SicXeAssembler.Models;

namespace SicXeAssembler.Interfaces;

public interface IPassTwo
{
    AssemblyResult Run(PassOneResult passOne, DiagnosticBag diagnostics);
}
