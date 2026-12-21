using SicXeAssembler.Interfaces;
using SicXeAssembler.Models;

namespace SicXeAssembler.Tables;

/// <summary>Location counters of one control section. Owner: Evronia.</summary>
public class ProgramBlockTable : IProgramBlockTable
{
    private readonly List<ProgramBlock> _blocks = [new ProgramBlock { Name = "", Number = 0 }];
#pragma warning disable CS0169 // used once implemented
    private int _currentNumber;
#pragma warning restore CS0169

    public ProgramBlock Current =>
        throw new NotImplementedException("Evronia: ProgramBlockTable.Current");

    public void Use(string? blockName) =>
        throw new NotImplementedException("Evronia: ProgramBlockTable.Use");

    public void Advance(int byteCount) =>
        throw new NotImplementedException("Evronia: ProgramBlockTable.Advance");

    public ProgramBlock Get(int blockNumber) =>
        throw new NotImplementedException("Evronia: ProgramBlockTable.Get");

    public int AssignStartAddresses(int sectionStartAddress) =>
        throw new NotImplementedException("Evronia: ProgramBlockTable.AssignStartAddresses");

    public IReadOnlyList<ProgramBlock> GetAll() =>
        throw new NotImplementedException("Evronia: ProgramBlockTable.GetAll");

    private ProgramBlock FindOrCreate(string blockName) =>
        throw new NotImplementedException("Evronia: ProgramBlockTable.FindOrCreate");
}
