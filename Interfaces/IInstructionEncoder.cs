using SicXeAssembler.Models;

namespace SicXeAssembler.Interfaces;

public interface IInstructionEncoder
{
    EncodedInstruction Encode(InstructionEncodingRequest request);
}
