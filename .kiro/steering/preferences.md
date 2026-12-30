# Working preferences

## Communication

- Don't make suggestions unless asked.
- When asked to check for errors, answer only what's asked (Y/N, or the method name). Explain the error only when asked.
- Keep answers short and limited to the question. The project is at an early stage.

## Scope

- RV32I base integer instructions only, as described in the handover (`src/HomemadeSoftware.RiscV.Library/notes.md`).

## Tooling

- GCC is the reference assembler, run from the `riscv-gcc:local` Docker image (Ubuntu 24.04, `gcc-riscv64-unknown-elf`, binutils, `make`). Assemble with `-march=rv32i -mabi=ilp32`.
- Write branch and jump targets with labels, as riscv-tests does, not absolute addresses or numeric offsets.
