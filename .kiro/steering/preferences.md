# Working preferences

## Communication

- Don't make suggestions unless asked.
- When asked to check for errors, answer only what's asked (Y/N, or the method name). Explain the error only when asked.
- Keep answers short and limited to the question. The project is at an early stage.

## Scope

- RV32I base integer instructions, plus the Zicsr extension and the machine-mode features the riscv-tests `p` environment needs (MRET, traps to `mtvec`, the machine-mode CSRs), as described in the handover (`src/HomemadeSoftware.RiscV.Library/notes.md`).
- Compressed instructions, M, A, F, D, Zifencei, supervisor mode, virtual memory and interrupts are out of scope.

## Tooling

- GCC is the reference assembler: the native xPack `riscv-none-elf-gcc` 15.2.0 (see `status.md` for the path). The `riscv-gcc:local` Docker image is an alternative. Assemble with `-march=rv32i_zicsr -mabi=ilp32`.
- Write branch and jump targets with labels, as riscv-tests does, not absolute addresses or numeric offsets.
