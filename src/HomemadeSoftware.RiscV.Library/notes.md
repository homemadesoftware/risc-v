# Handover: risc-v

## Repository
- **Location:** `C:\Users\HuseyinCagla_zr\Source\repos\risc-v`
- **Remote:** `https://github.com/homemadesoftware/risc-v` (personal account `homemadesoftware`, branch `main`).
- **Authentication:** a fine-grained personal access token is embedded in the `origin` URL. Pushing works.
- **Commit identity:** set in the repo's local config only (`.git\config`) as `Huseyin Caglayan <hcaglayan@hotmail.com>`. The global Git identity is a separate work account and is not used for this repo.

## Scope and assumptions
- **Base set only:** RV32I, the 40 base integer instructions with 32-bit registers.
- **No compressed instructions.** Every instruction is 32 bits, so bits 1–0 must be `11`. Anything else is treated as invalid.
- **No extensions:** M, A, F, D, Zicsr (the CSR instructions) and Zifencei (`FENCE.I`) are out of scope.

## Sources
- RISC-V *Unprivileged Architecture*, release v20260120.
  - Chapter 1, RV32I v2.1: https://docs.riscv.org/reference/isa/v20260120/unpriv/rv32.html
  - Chapter 35, the instruction listings and opcode map: https://docs.riscv.org/reference/isa/v20260120/unpriv/rv-32-64g.html

## Format names
| Format | Name | Meaning |
|---|---|---|
| R | Register | Every operand is a register: two sources and a destination |
| I | Immediate | One source register, a destination and a 12-bit constant |
| S | Store | Two source registers and a 12-bit constant, with no destination |
| B | Branch | Like S, but the constant is a branch offset in multiples of 2 |
| U | Upper immediate | A destination and a 20-bit constant placed in bits 31–12 |
| J | Jump | Like U, but the constant is a jump offset in multiples of 2 |

The spec uses only the letters. These expansions are the ones in common use.

## Decoding procedure: the opcode
1. **Fetch.** Read 4 bytes and combine them little-endian into one 32-bit word. The byte at the lowest address becomes bits 7–0.
2. **Take the opcode** from bits 6–0, the 7 lowest bits: `opcode = inst & 0x7F`. Bit 7 is rd[0], so don't use the whole first byte.
3. **Check the length.** Bits 1–0 must be `11`. Bits 4–2 = `111` means an instruction longer than 32 bits, which is also invalid here.
4. **Find the group.** The remaining 5 bits (bits 6–2), the major opcode, give the instruction group and therefore the format. See the table below.

## Opcode → group → format (RV32I)
| Bits 6–2 | Opcode | Group | Group name | What the group does | Format |
|---|---|---|---|---|---|
| 00000 | 0000011 | LOAD | Load | Copy a value from memory into a register | I |
| 00011 | 0001111 | MISC-MEM | Miscellaneous memory | Memory-ordering instructions (FENCE) | I |
| 00100 | 0010011 | OP-IMM | Operation, immediate | Arithmetic and logic on a register and a constant | I |
| 00101 | 0010111 | AUIPC | Add Upper Immediate to PC | rd = pc + (constant << 12) | U |
| 01000 | 0100011 | STORE | Store | Copy a register to memory | S |
| 01100 | 0110011 | OP | Operation | Arithmetic and logic on two registers | R |
| 01101 | 0110111 | LUI | Load Upper Immediate | rd = constant << 12 | U |
| 11000 | 1100011 | BRANCH | Branch | Compare two registers and branch if the condition holds | B |
| 11001 | 1100111 | JALR | Jump And Link Register | Jump to rs1 + constant, save the return address in rd | I |
| 11011 | 1101111 | JAL | Jump And Link | Jump to pc + constant, save the return address in rd | J |
| 11100 | 1110011 | SYSTEM | System | Calls to the execution environment and the debugger (ECALL, EBREAK) | I |

Any other opcode is not RV32I.

The spec uses these group names in its opcode map but doesn't write out what OP, OP-IMM, MISC-MEM or SYSTEM stand for. The "Group name" column gives the plain meaning of each label. AUIPC, LUI, JAL and JALR are both group names and instruction names, and the expansions shown are the spec's own instruction names.

## Field positions
| Field | Bits | Present in |
|---|---|---|
| opcode | 6–0 | all formats |
| rd | 11–7 | R, I, U, J |
| funct3 | 14–12 | R, I, S, B |
| rs1 | 19–15 | R, I, S, B |
| rs2 | 24–20 | R, S, B |
| funct7 | 31–25 | R (also the shift-by-constant instructions in OP-IMM) |

Register fields never move between formats. Fields also cross byte boundaries: only the opcode fits inside a single byte.

## Selecting the instruction within a group
| Group | funct3 → instruction | Extra rule |
|---|---|---|
| OP | 000 ADD/SUB, 001 SLL, 010 SLT, 011 SLTU, 100 XOR, 101 SRL/SRA, 110 OR, 111 AND | funct7 `0100000` means SUB or SRA, `0000000` means the others |
| OP-IMM | 000 ADDI, 010 SLTI, 011 SLTIU, 100 XORI, 110 ORI, 111 ANDI, 001 SLLI, 101 SRLI/SRAI | For shifts, bits 31–25 `0100000` means SRAI. The shift amount is bits 24–20 |
| LOAD | 000 LB, 001 LH, 010 LW, 100 LBU, 101 LHU | |
| STORE | 000 SB, 001 SH, 010 SW | |
| BRANCH | 000 BEQ, 001 BNE, 100 BLT, 101 BGE, 110 BLTU, 111 BGEU | |
| JALR | 000 | |
| MISC-MEM | 000 FENCE | Bits 31–20 hold fm, pred and succ (4 bits each) |
| SYSTEM | 000 | Bits 31–20 = 0 means ECALL, 1 means EBREAK |

Bit 30 is the only bit that separates ADD from SUB, SRL from SRA, and SRLI from SRAI.

## Building the immediate
`inst[a:b]` means bits a down to b of the instruction. Sign-extend from inst[31] in every format except U.

| Format | Immediate |
|---|---|
| I | imm[11:0] = inst[31:20] |
| S | imm[11:5] = inst[31:25]; imm[4:0] = inst[11:7] |
| B | imm[12] = inst[31]; imm[10:5] = inst[30:25]; imm[4:1] = inst[11:8]; imm[11] = inst[7]; imm[0] = 0 |
| U | imm[31:12] = inst[31:12]; imm[11:0] = 0 |
| J | imm[20] = inst[31]; imm[10:1] = inst[30:21]; imm[11] = inst[20]; imm[19:12] = inst[19:12]; imm[0] = 0 |

## Worked example
`0x00830233`:
- opcode = `0110011` → OP (R-type)
- rd = 4, funct3 = `000`, rs1 = 6, rs2 = 8, funct7 = `0000000`
- So this is `ADD x4, x6, x8`.

Setting bit 30, giving `0x40830233`, turns it into `SUB x4, x6, x8`.
