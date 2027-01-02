using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library.VirtualMachines
{
    public class SimpleTestMachine : IVirtualMachine
    {
        private readonly byte[] _memory;
        private readonly IHart[] _harts;
        private readonly bool[] _systemCall;


        public SimpleTestMachine(byte[] vmImage, int numHarts)
        {
            _memory = vmImage;
            if (numHarts != 1)
            {
                throw new InvalidOperationException("Only single hart is supported");
            }
            _harts = new IHart[numHarts];
            for (int i = 0; i < numHarts; ++i)
            {
                _harts[i] = new Hart(i);
            }
            _systemCall = new bool[numHarts];
        }

        public UInt32 MemorySize
        {
            get
            {
                return (UInt32)_memory.Length;
            }
        }

        public IHart[] Harts => _harts;

        public UInt32 ReadWord(UInt32 address)
        {
            return BinaryPrimitives.ReadUInt32LittleEndian(new Span<byte>(_memory, (int)address, 4));
        }

        public UInt32 WriteWord(UInt32 address, UInt32 word)
        {
            BinaryPrimitives.WriteUInt32LittleEndian(new Span<byte>(_memory, (int)address, 4), word);
            return word;
        }

        public UInt32 FetchInstruction(UInt32 address)
        {
            return ReadWord(address);
        }


        public void SystemCall(ref IHart hart)
        {
            _systemCall[hart.Index] = true;
        }

        public void Execute(int maxInstructions)
        {
            var hartIndex = 0;
            var firstHart = Harts[hartIndex];
            firstHart.SetProgramCounter(0);
            for (int i = 0; i < maxInstructions; ++i)
            {
                var pc = firstHart.GetProgramCounter();
                UInt32 binaryInstruction = FetchInstruction(pc);
                var instruction = Rv32Decoder.DecodeInstruction(binaryInstruction);
                bool advanceProgramCounter = instruction.Execute(this, ref firstHart);
                if (_systemCall[hartIndex])
                {
                    return;
                }
                if (advanceProgramCounter)
                {
                    firstHart.SetProgramCounter(firstHart.GetProgramCounter() + 4);
                }
            }
            throw new InvalidOperationException("Virtual machine did not reach a system call within the maximum number of instructions.");
        }

        
        public class Hart : IHart
        {
            private readonly int _index;
            private readonly UInt32[] _registers;
            private UInt32 _programCounter;

            public Hart(int index)
            {
                _index = index;
                _registers = new UInt32[IHart.RegisterCount];
            }


            public int Index => _index;

            public UInt32 GetRegisterValue(int index)
            {
                return _registers[index];
            }

            public UInt32 SetRegisterValue(int index, UInt32 value)
            {
                if (index == 0)
                {
                    return 0;
                }
                return _registers[index] = value;
            }

            public UInt32 GetProgramCounter()
            {
                return _programCounter;
            }

            public UInt32 SetProgramCounter(UInt32 value)
            {
                return _programCounter = value;
            }


        }

    }
}
