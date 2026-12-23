using SicXeAssembler.Interfaces;
using SicXeAssembler.Models;

namespace SicXeAssembler.Tables;

/// <summary>Location counters of one control section. Owner: Evronia.</summary>
public class ProgramBlockTable : IProgramBlockTable
{
    private readonly List<ProgramBlock> _blocks = [new ProgramBlock { Name = "", Number = 0 }];
    private int _currentNumber;

    public ProgramBlock Current => _blocks[_currentNumber];

    public void Use(string? blockName) =>
        _currentNumber = FindOrCreate(blockName?.Trim() ?? "").Number;

    public void Advance(int byteCount) => Current.LocationCounter += byteCount;

    public ProgramBlock Get(int blockNumber) => _blocks[blockNumber];

    public int AssignStartAddresses(int sectionStartAddress)
    {
        int address = sectionStartAddress;

        foreach (ProgramBlock block in _blocks)
        {
            block.StartAddress = address;
            block.Length = block.LocationCounter;
            address += block.Length;
        }

        return address - sectionStartAddress;
    }

    public IReadOnlyList<ProgramBlock> GetAll() => _blocks;

    private ProgramBlock FindOrCreate(string blockName)
    {
        ProgramBlock? block = _blocks.Find(b => b.Name.Equals(blockName, StringComparison.OrdinalIgnoreCase));

        if (block is null)
        {
            block = new ProgramBlock { Name = blockName, Number = _blocks.Count };
            _blocks.Add(block);
        }

        return block;
    }
}