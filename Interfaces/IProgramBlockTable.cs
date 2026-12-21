using SicXeAssembler.Models;

namespace SicXeAssembler.Interfaces;

public interface IProgramBlockTable
{
    ProgramBlock Current { get; }

    /// <summary>USE name. Null or empty selects the default block.</summary>
    void Use(string? blockName);

    void Advance(int byteCount);

    ProgramBlock Get(int blockNumber);

    /// <summary>Returns the total length of the control section.</summary>
    int AssignStartAddresses(int sectionStartAddress);

    IReadOnlyList<ProgramBlock> GetAll();
}
