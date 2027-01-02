# Project status

Keep this file current. Update it when a design decision changes or a next step is done.

## Layout

- Solution `HomemadeSoftware.RiscV.sln`:
  - `src/HomemadeSoftware.RiscV.Library` (decoder, instruction classes, `BitCopier`, virtual machines) with `tests/HomemadeSoftware.RiscV.Library.Tests`.
  - `src/HomemadeSoftware.RiscV.Elf.Loader` (RV32 ELF reader and `ElfVisitor`) with `tests/HomemadeSoftware.RiscV.Elf.Loader.Tests`. glibc's `elf.h` is in `BinaryStructs/Reference` for reference only.
- `src/HomemadeSoftware.RiscV.Library/notes.md` is the ISA reference: scope, formats, field names, immediates, register names, Zicsr and machine mode.
- `external/riscv-tests` is a git submodule pinned to `7cd98fb`, with its `env` submodule at `6de71ed`. Clone with `git submodule update --init --recursive`.

## Tools

- GCC 15.2.0, xPack build, installed natively: `%LOCALAPPDATA%\xPacks\riscv-none-elf-gcc\xpack-riscv-none-elf-gcc-15.2.0-1\bin` (`riscv-none-elf-gcc`, `-objdump`, `-readelf`).
- LLVM 22.1.8 in `C:\Program Files\LLVM` (`llvm-readobj --elf-output-style=JSON`).
- A Docker image `riscv-gcc:local` (Ubuntu 24.04, `gcc-riscv64-unknown-elf`) also exists. Its Dockerfile is only in `%TEMP%\riscv-gcc-image`, not in the repo.
- GCC sources for the test instruction words are in `%TEMP%\rv32-test-words` (not in the repo). Test words and expected text are generated with `riscv-none-elf-objdump -d -M numeric,no-aliases`.

## Design decisions

### Instruction classes
- One class per opcode group, all deriving from `InstructionBase`. `RegisterOperationInstruction` and `ImmediateOperationInstruction` derive from `OperationBase`.
- Same shape in every class: constants, static `definedTypes` sets, private `readonly` `_fields`, constructor `(rd, rs1, rs2, funct3, funct7)` that assigns everything and calls a private `Validate` last, `bool Execute`, `ToString()`, nested enums with the mnemonic as a trailing comment.
- Only the fields each format really has are kept. The type is a private `_instructionType` field; `OperationBase.InstructionType` is `protected`.
- Nothing is public except the constructor, `bool Execute(IVirtualMachine vm, ref IHart hart)` and `ToString()`.
- `ToString()` matches `objdump -M numeric,no-aliases` with a space after the mnemonic. Branch and jump targets are offsets, not absolute addresses.
- Validation throws `InvalidRv32InstructonException` with a formal, self-contained message ending in a period.

### Virtual machine
- `IVirtualMachine`: `MemorySize`, `FetchInstruction`, `ReadWord`, `WriteWord`, `Harts`, `SystemCall(ref IHart)`. Memory is only reached through methods, so protection and memory-mapped I/O can be added later.
- `IHart`: registers and PC through methods (`GetRegisterValue`, `SetRegister`, `GetProgramCounter`, `SetProgramCounter`), so accesses can be trapped later.
- `VirtualMachines/SimpleTestMachine`: one hart, starts at PC 0, adds 4 after each instruction whose `Execute` returns `true`, stops at the first ECALL. `Execute(maxInstructions)` throws if no ECALL is reached within that many instructions.

### ELF loader
- Accepts only ELF32, RISC-V, `ET_EXEC`. Keeps every program header and every section header.
- Only `PT_LOAD` segments are loaded. `ProgramHeaderInfo.EnsureProgramHeaderRead` returns the memory image: `SizeInFile` bytes from the file, zero-filled to `SizeInMemory`.
- Section names come from the section-name table at `e_shstrndx`; `sh_name` is a byte offset into it.

## Working preferences (beyond preferences.md)

- "Push" means commit and push. "Push as broken" is allowed.
- Don't fix Huseyin's code or tests unless asked. When asked for a failing test, write it and leave it failing.
- When asked to "discuss", discuss first and don't change anything.
- Tests: one per condition; failure tests copy a known-good file and break one thing; assert exception messages.
- `_` prefix for private fields. Prefer `switch` over chains of `if`.
- Notes use field names (funct7[5], imm[0:11]) and low-to-high bit ranges.
- No CKO packages or feeds in project files.

## Next steps

1. `Execute` for the remaining instructions, each with a small `SimpleTestMachineTests` program. This is the baseline. Done so far: all OP and OP-IMM operations (through `OperationBase.Compute`), LUI, AUIPC, SW, LW, BNE, JAL, JALR, FENCE, ECALL. Every instruction class now has at least one machine test. Still to do: BEQ, BLT, BGE, BLTU, BGEU, LB, LH, LBU, LHU, SB, SH, EBREAK (it currently runs SystemCall like ECALL).
2. Byte and halfword memory accessors.
3. PC (decided): `Execute` returns `true` when the machine loop should add 4 to the PC. Taken branches, JAL and JALR set the real target and return `false`; ECALL also returns `false`, so the PC stays on it.
4. x0 (decided): the hart's `SetRegisterValue` drops writes to register 0.
5. Zicsr (six CSR instructions) and MRET in `SystemInstruction`, with a CSR store. ECALL as exit: `a7` = 93, result in `a0` (0 = pass, otherwise `(test << 1) | 1`).
6. Load an ELF's `LOAD` segments into VM memory at their addresses and start at `e_entry`. riscv-tests needs memory at `0x80000000`.
7. Build rv32ui with `-march=rv32i_zicsr -mabi=ilp32` against the `p` environment and run it. Skip `fence_i` and `ma_data`.

## Known loose ends

- `Rv32DecoderTests` expects `csrrw`, `csrrsi` and `mret` to be rejected, and `InstructionConstructorTests` expects CSRRW to throw. These become valid with step 5.
- The ELF loader deliberately rejects executables without a section header table (`e_shoff` = 0) and extended section numbering (`e_shnum` = 0 with a table). The section header checks have no tests yet.
