using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class Rv32Decoder
    {
        private const UInt32 opcodeMask = 0x7f;
        static private readonly HashSet<OpcodeType> definedOpcodes = [.. Enum.GetValues<OpcodeType>()];


        static public InstructionBase DecodeInstruction(UInt32 instruction)
        {
            var opcodeType = ExtractOpcodeType(instruction);
            var rd = ExtractDestinationRegister(instruction);
            var funct3 = ExtractFunct3(instruction);
            var rs1 = ExtractSourceRegisterOne(instruction);
            var rs2 = ExtractSourceRegisterTwo(instruction);
            var funct7 = ExtractFunct7(instruction);
            var formatType = GetFormatType(opcodeType);

            switch (opcodeType)
            {
                case OpcodeType.RegisterOperation:
                    return new RegisterOperationInstruction(rd, rs1, rs2, funct3, funct7);

                case OpcodeType.ImmediateOperation:
                    return new ImmediateOperationInstruction(rd, rs1, rs2, funct3, funct7);

                case OpcodeType.Store:
                    return new StoreInstruction(rd, rs1, rs2, funct3, funct7);

                case OpcodeType.Load:
                    return new LoadInstruction(rd, rs1, rs2, funct3, funct7);

                case OpcodeType.Branch:
                    return new BranchInstruction(rd, rs1, rs2, funct3, funct7);

                case OpcodeType.AddUpperImmediateToPc:
                    return new AddUpperImmediateToPcInstruction(rd, rs1, rs2, funct3, funct7);

                case OpcodeType.LoadUpperImmediate:
                    return new LoadUpperImmediateInstruction(rd, rs1, rs2, funct3, funct7);

                case OpcodeType.JumpAndLinkRegister:
                    return new JumpAndLinkRegisterInstruction(rd, rs1, rs2, funct3, funct7);

                case OpcodeType.JumpAndLink:
                    return new JumpAndLinkInstruction(rd, rs1, rs2, funct3, funct7);

                case OpcodeType.MiscellanaousMemory:
                    return new MiscellanaousMemoryInstruction(rd, rs1, rs2, funct3, funct7);

                case OpcodeType.System:
                    return new SystemInstruction(rd, rs1, rs2, funct3, funct7);

                default:
                    throw new InvalidRv32InstructonException("Unsupported OpcodeType");

            }

        }

        static internal OpcodeType ExtractOpcodeType(UInt32 instruction)
        {
            // LSB two bits should be 11
            const byte op01 = 0b11;
            if ((instruction & op01) != op01)
            {
                throw new InvalidRv32InstructonException("Invalid instruction. All instructions should have 11 in LSB");
            }

            // Bits 2, 3, 4 being 111 means it is an instruction longer than 32 bits, again invalid
            const byte op234 = 0b11100;
            if ((instruction & op234) == op234)
            {
                throw new InvalidRv32InstructonException("Invalid instruction. This seems to be an instruction wider than 32 bits");
            }

            // Finally extract the bits 0-6 (even tho 0-1 are always 1's)
            const byte op0123456 = 0b1111111;
            var opcode = (OpcodeType)(instruction & op0123456);
            if (!definedOpcodes.Contains(opcode))
            {
                throw new InvalidRv32InstructonException("Parsed opcode is not a supported opcode");
            }
            return opcode;
        }

        static internal byte ExtractDestinationRegister(UInt32 instruction)
        {
            const UInt32 rd7to11 = 0b0000111110000000;
            return (byte)((instruction & rd7to11) >> 7);
        }

        static internal byte ExtractFunct3(UInt32 instruction)
        {
            const UInt32 rd12to14 = 0b0111000000000000;
            return (byte)((instruction & rd12to14) >> 12);
        }

        static internal byte ExtractSourceRegisterOne(UInt32 instruction)
        {
            const UInt32 rs15to19 = 0b0000011111000000000000000;
            return (byte)((instruction & rs15to19) >> 15);
        }

        static internal byte ExtractSourceRegisterTwo(UInt32 instruction)
        {
            const UInt32 rs20to24 = 0b1111100000000000000000000;
            return (byte)((instruction & rs20to24) >> 20);
        }

        static internal UInt16 ExtractFunct7(UInt32 instruction)
        {
            const UInt32 rs25to31 = 0b11111110000000000000000000000000;
            return (UInt16)((instruction & rs25to31) >> 25);
        }

        static internal InstructionFormatType GetFormatType(OpcodeType opcodeType)
        {
            switch (opcodeType)
            {
                case OpcodeType.Load:
                case OpcodeType.MiscellanaousMemory:
                case OpcodeType.ImmediateOperation:
                case OpcodeType.JumpAndLinkRegister:
                case OpcodeType.System:
                    return InstructionFormatType.Immediate;

                case OpcodeType.RegisterOperation:
                    return InstructionFormatType.Register;

                case OpcodeType.Store:
                    return InstructionFormatType.Store;

                case OpcodeType.Branch:
                    return InstructionFormatType.Branch;

                case OpcodeType.LoadUpperImmediate:
                case OpcodeType.AddUpperImmediateToPc:
                    return InstructionFormatType.UpperIntermediate;

                case OpcodeType.JumpAndLink:
                    return InstructionFormatType.Jump;

                default:
                    throw new InvalidRv32InstructonException("Unable to determine format type");
            }
        }

    }
}
