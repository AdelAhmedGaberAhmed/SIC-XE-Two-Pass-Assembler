using SicXeAssembler.Models;

namespace SicXeAssembler.Interfaces;

public interface IDirectiveTable
{
    bool IsDirective(string name);
}
