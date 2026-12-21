using SicXeAssembler.Interfaces;
using SicXeAssembler.Models;

namespace SicXeAssembler.Services;

/// <summary>Builds the H, D, R, T, M, E records. Owner: Bebo.</summary>
public class ObjectProgramGenerator : IObjectProgramGenerator
{
    private const int MaxTextRecordBytes = 30;

    public IReadOnlyList<ObjectProgram> Generate(AssemblyResult result) =>
        throw new NotImplementedException("Bebo: ObjectProgramGenerator.Generate");

    private ObjectProgram GenerateSection(ControlSection section, InstructionSetType instructionSet) =>
        throw new NotImplementedException("Bebo: ObjectProgramGenerator.GenerateSection");

    private HeaderRecord CreateHeader(ControlSection section) =>
        throw new NotImplementedException("Bebo: ObjectProgramGenerator.CreateHeader");

    private DefineRecord? CreateDefineRecord(ControlSection section) =>
        throw new NotImplementedException("Bebo: ObjectProgramGenerator.CreateDefineRecord");

    private ReferRecord? CreateReferRecord(ControlSection section) =>
        throw new NotImplementedException("Bebo: ObjectProgramGenerator.CreateReferRecord");

    private IReadOnlyList<TextRecord> CreateTextRecords(ControlSection section) =>
        throw new NotImplementedException("Bebo: ObjectProgramGenerator.CreateTextRecords");

    private IReadOnlyList<ModificationRecord> CreateModificationRecords(ControlSection section) =>
        throw new NotImplementedException("Bebo: ObjectProgramGenerator.CreateModificationRecords");

    private EndRecord CreateEndRecord(ControlSection section) =>
        throw new NotImplementedException("Bebo: ObjectProgramGenerator.CreateEndRecord");
}
