using SicXeAssembler.Models;

namespace SicXeAssembler.Interfaces;

public interface IRegisterTable
{
    bool TryGetNumber(string registerName, out int number);
}
