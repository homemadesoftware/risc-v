using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class Rv32Decoder
    {
        private const UInt32 opcodeMask = 0x7f;
        private readonly HashSet<OpcodeTypes> definedOpcodes= [.. Enum.GetValues<OpcodeTypes>()];

        internal OpcodeTypes ExtractOpcodeType(UInt32 instruction)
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
            var opcode = (OpcodeTypes)(instruction & op0123456);
            if (!definedOpcodes.Contains(opcode))
            {
                throw new InvalidRv32InstructonException("Parsed opcode is not a supported opcode");
            }
            return opcode;
        }

        internal byte ExtractDestinationRegister(UInt32 instruction)
        {
            const UInt32 rd7to11 = 0b0000111110000000;
            return (byte)((instruction & rd7to11) >> 7);
        }

        internal byte ExtractFunct3(UInt32 instruction)
        {
            const UInt32 rd12to14 = 0b0111000000000000;
            return (byte)((instruction & rd12to14) >> 12);
        }

        internal byte ExtractSourceRegisterOne(UInt32 instruction)
        {
            const UInt32 rs15to19 = 0b0000011111000000000000000;
            return (byte)((instruction & rs15to19) >> 15);
        }

        internal byte ExtractSourceRegisterTwo(UInt32 instruction)
        {
            const UInt32 rs20to24 = 0b1111100000000000000000000;
            return (byte)((instruction & rs20to24) >> 20);
        }

        internal UInt16 ExtractFunct7(UInt32 instruction)
        {
            const UInt32 rs25to31 = 0b11111110000000000000000000000000;
            return (UInt16)((instruction & rs25to31) >> 25);
        }

        internal InstructionFormatTypes GetFormatType(OpcodeTypes opcodeType)
        {
            switch (opcodeType)
            {
                case OpcodeTypes.Load:
                case OpcodeTypes.MemoryFence:
                case OpcodeTypes.ImmediateOperation:
                case OpcodeTypes.JumpAndLinkRegister:
                case OpcodeTypes.System:
                    return InstructionFormatTypes.Immediate;

                case OpcodeTypes.RegisterOperation:
                    return InstructionFormatTypes.Register;

                case OpcodeTypes.Store:
                    return InstructionFormatTypes.Store;

                case OpcodeTypes.Branch:
                    return InstructionFormatTypes.Branch;

                case OpcodeTypes.LoadUpper:
                case OpcodeTypes.AddUpperToPc:
                    return InstructionFormatTypes.UpperItermediate;

                case OpcodeTypes.JumpAndLink:
                    return InstructionFormatTypes.Jump;

                default:
                    throw new InvalidRv32InstructonException("Unable to determine format type");
            }
        }

        internal UInt16 ExtractImmediate(UInt32 instruction, InstructionFormatTypes formatType)
        {
            /*
                I	imm[11:0] = inst[31:20]

                S	imm[11:5] = inst[31:25]; 
                    imm[4:0] = inst[11:7]

                B	imm[12] = inst[31]; 
                    imm[10:5] = inst[30:25]; 
                    imm[4:1] = inst[11:8]; 
                    imm[11] = inst[7]; 
                    imm[0] = 0

                U	imm[31:12] = inst[31:12]; 
                    imm[11:0] = 0

                J	imm[20] = inst[31]; 
                    imm[10:1] = inst[30:21]; 
                    imm[11] = inst[20]; 
                    imm[19:12] = inst[19:12]; 
                    imm[0] = 0
             */
            const UInt32 bits20to31 = 0;
            switch (formatType)
            {
                case InstructionFormatTypes.Immediate:
                    return (UInt16)((instruction & bits20to31) >> 20);

                default:
                case InstructionFormatTypes.Store:
                case InstructionFormatTypes.Branch:
                case InstructionFormatTypes.UpperItermediate:
                case InstructionFormatTypes.Jump:
                    throw new InvalidRv32InstructonException("Not handled yet");
            }
        }

    }
}
