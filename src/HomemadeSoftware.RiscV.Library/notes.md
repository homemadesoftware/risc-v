# Handover: risc-v

## Repository
- **Location:** `C:\Users\HuseyinCagla_zr\Source\repos\risc-v`
- **Remote:** `https://github.com/homemadesoftware/risc-v` (personal account `homemadesoftware`, branch `main`).
- **Authentication:** a fine-grained personal access token is embedded in the `origin` URL. Pushing works.
- **Commit identity:** set in the repo's local config only (`.git\config`) as `Huseyin Caglayan <hcaglayan@hotmail.com>`. The global Git identity is a separate work account and is not used for this repo.

## Scope and assumptions
- **Base set:** RV32I, the 40 base integer instructions with 32-bit registers.
- **Zicsr:** all six CSR instructions (CSRRW, CSRRS, CSRRC, CSRRWI, CSRRSI, CSRRCI). See "Zicsr: CSR instructions".
- **Machine mode, as far as riscv-tests needs it:** MRET, traps to `mtvec`, and the machine-mode CSRs the `p` test environment uses. See "Machine mode for riscv-tests".
- **No compressed instructions.** Every instruction is 32 bits, so opcode[0:1] must be `11`. Anything else is treated as invalid.
- **No other extensions:** M, A, F, D and Zifencei (`FENCE.I`) are out of scope. Supervisor mode, virtual memory and interrupts are also out of scope.

## Sources
- RISC-V *Unprivileged Architecture*, release v20260120.
  - Chapter 1, RV32I v2.1: https://docs.riscv.org/reference/isa/v20260120/unpriv/rv32.html
  - Zicsr, the CSR instructions: https://docs.riscv.org/reference/isa/v20260120/unpriv/zicsr.html
  - Chapter 35, the instruction listings and opcode map: https://docs.riscv.org/reference/isa/v20260120/unpriv/rv-32-64g.html
- RISC-V *Privileged Architecture*, release v20260120.
  - Machine-level ISA (traps, `mstatus`, `mtvec`, `mepc`, `mcause`, MRET): https://docs.riscv.org/reference/isa/v20260120/priv/machine.html
  - CSR address list: https://docs.riscv.org/reference/isa/v20260120/priv/priv-csrs.html
  - Privileged instruction encodings: https://docs.riscv.org/reference/isa/v20260120/priv/priv-insns.html
- riscv-tests `p` environment: `external/riscv-tests/env/p/riscv_test.h`

## Format names
| Format | Name | Meaning |
|---|---|---|
| R | Register | Every operand is a register: two sources and a destination |
| I | Immediate | One source register, a destination and a 12-bit constant |
| S | Store | Two source registers and a 12-bit constant, with no destination |
| B | Branch | Like S, but the constant is a branch offset in multiples of 2 |
| U | Upper immediate | A destination and a 20-bit constant placed in imm[12:31] |
| J | Jump | Like U, but the constant is a jump offset in multiples of 2 |

The spec uses only the letters. These expansions are the ones in common use.

## Decoding procedure: the opcode
1. **Fetch.** Read 4 bytes and combine them little-endian into one 32-bit word. The byte at the lowest address becomes bits 0–7.
2. **Take the opcode** from bits 0–6, the 7 lowest bits: `opcode = inst & 0x7F`. Bit 7 is rd[0], so don't use the whole first byte.
3. **Check the length.** opcode[0:1] must be `11`. opcode[2:4] = `111` means an instruction longer than 32 bits, which is also invalid here.
4. **Find the group.** The remaining 5 bits (opcode[2:6]), the major opcode, give the instruction group and therefore the format. See the table below.

## Opcode → group → format (RV32I)
| opcode[2:6] | Opcode | Group | Group name | What the group does | Format |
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
| 11100 | 1110011 | SYSTEM | System | Calls to the execution environment and the debugger (ECALL, EBREAK), the CSR instructions (Zicsr) and MRET | I |

Any other opcode is not RV32I.

The spec uses these group names in its opcode map but doesn't write out what OP, OP-IMM, MISC-MEM or SYSTEM stand for. The "Group name" column gives the plain meaning of each label. AUIPC, LUI, JAL and JALR are both group names and instruction names, and the expansions shown are the spec's own instruction names.

## Field positions
| Field | Bits | Present in |
|---|---|---|
| opcode | 0–6 | all formats |
| rd | 7–11 | R, I, U, J |
| funct3 | 12–14 | R, I, S, B |
| rs1 | 15–19 | R, I, S, B |
| rs2 | 20–24 | R, S, B |
| funct7 | 25–31 | R (also the shift-by-constant instructions in OP-IMM) |

Register fields never move between formats. Fields also cross byte boundaries: only the opcode fits inside a single byte.

## Register names
The hardware only has `x0`–`x31`. The calling convention in the RISC-V psABI gives each register a name for its role, and assemblers and disassemblers accept both forms. `objdump -M numeric` prints the `x` names.

| Register | ABI name | Role |
|---|---|---|
| `x0` | `zero` | Always 0 |
| `x1` | `ra` | Return address |
| `x2` | `sp` | Stack pointer |
| `x3` | `gp` | Global pointer |
| `x4` | `tp` | Thread pointer |
| `x5`–`x7` | `t0`–`t2` | Temporaries |
| `x8` | `s0` / `fp` | Saved register, or frame pointer |
| `x9` | `s1` | Saved register |
| `x10`–`x11` | `a0`–`a1` | Function arguments and return values |
| `x12`–`x17` | `a2`–`a7` | Function arguments |
| `x18`–`x27` | `s2`–`s11` | Saved registers |
| `x28`–`x31` | `t3`–`t6` | Temporaries |

"Saved" registers must keep their values across a function call, and temporaries don't have to.

For ECALL, the system call number goes in `a7` (x17), the arguments in `a0`–`a5` (x10–x15), and the result comes back in `a0`. riscv-tests uses `gp` (x3) as `TESTNUM`, the number of the current test.

## Selecting the instruction within a group
| Group | funct3 → instruction | Extra rule |
|---|---|---|
| OP | 000 ADD/SUB<br>001 SLL<br>010 SLT<br>011 SLTU<br>100 XOR<br>101 SRL/SRA<br>110 OR<br>111 AND | funct7 `0100000` means SUB or SRA, `0000000` means the others |
| OP-IMM | 000 ADDI<br>010 SLTI<br>011 SLTIU<br>100 XORI<br>110 ORI<br>111 ANDI<br>001 SLLI<br>101 SRLI/SRAI | For shifts, funct7 `0100000` means SRAI. The shift amount is shamt |
| LOAD | 000 LB<br>001 LH<br>010 LW<br>100 LBU<br>101 LHU | |
| STORE | 000 SB<br>001 SH<br>010 SW | |
| BRANCH | 000 BEQ<br>001 BNE<br>100 BLT<br>101 BGE<br>110 BLTU<br>111 BGEU | |
| JALR | 000 | |
| MISC-MEM | 000 FENCE | succ = imm[0:3], pred = imm[4:7], fm = imm[8:11] |
| SYSTEM | 000 ECALL/EBREAK/MRET<br>001 CSRRW<br>010 CSRRS<br>011 CSRRC<br>101 CSRRWI<br>110 CSRRSI<br>111 CSRRCI | With funct3 000, funct12 selects the instruction: `0x000` ECALL, `0x001` EBREAK, `0x302` MRET. rd and rs1 must be 0. funct3 100 is reserved |

funct7[5] is the only bit that separates ADD from SUB, SRL from SRA, and SRLI from SRAI.

Two more names cover groups of fields:

```
shamt[0:4] = rs2[0:4]           (OP-IMM shifts: the shift amount)

funct12[0:4] = rs2[0:4];        (SYSTEM with funct3 000)
funct12[5:11] = funct7[0:6]
```

## Building the immediate
The pieces are named by the fields in "Field positions". In formats that don't have a given field, the name refers to the same bit positions.

`x[a:b]` means bits a up to b of `x`, low bit first. Sign-extend from funct7[6] (instruction bit 31) in every format except U.

```
I   imm[0:4] = rs2[0:4];
    imm[5:11] = funct7[0:6]

S   imm[0:4] = rd[0:4];
    imm[5:11] = funct7[0:6]

B   imm[0] = 0;
    imm[1:4] = rd[1:4];
    imm[5:10] = funct7[0:5];
    imm[11] = rd[0];
    imm[12] = funct7[6]

U   imm[0:11] = 0;
    imm[12:14] = funct3[0:2];
    imm[15:19] = rs1[0:4];
    imm[20:24] = rs2[0:4];
    imm[25:31] = funct7[0:6]

J   imm[0] = 0;
    imm[1:4] = rs2[1:4];
    imm[5:10] = funct7[0:5];
    imm[11] = rs2[0];
    imm[12:14] = funct3[0:2];
    imm[15:19] = rs1[0:4];
    imm[20] = funct7[6]
```

## Zicsr: CSR instructions
Control and status registers (CSRs) are a separate set of up to 4,096 registers, numbered by a 12-bit address. They are not x0–x31. The CSR instructions read and write them atomically.

All six use the I format with the SYSTEM opcode. The fields have these meanings:

```
csr[0:4] = rs2[0:4];
csr[5:11] = funct7[0:6]     (not sign-extended)

uimm[0:4] = rs1[0:4]        (the *I variants use the rs1 field as a 5-bit constant, zero-extended)
```

| funct3 | Instruction | Effect | Skips |
|---|---|---|---|
| 001 | CSRRW | rd = CSR; CSR = rs1 | the read when rd = x0 |
| 010 | CSRRS | rd = CSR; CSR = CSR \| rs1 (set bits) | the write when rs1 = x0 |
| 011 | CSRRC | rd = CSR; CSR = CSR & ~rs1 (clear bits) | the write when rs1 = x0 |
| 101 | CSRRWI | rd = CSR; CSR = uimm | the read when rd = x0 |
| 110 | CSRRSI | rd = CSR; CSR = CSR \| uimm | the write when uimm = 0 |
| 111 | CSRRCI | rd = CSR; CSR = CSR & ~uimm | the write when uimm = 0 |

rd gets the CSR's old value in every case. The "Skips" column matters for CSRs whose read or write has side effects, and for read-only CSRs: `csrr rd, mhartid` is CSRRS with rs1 = x0, so it must not count as a write.

Assembler shorthands used by riscv-tests:

| Written as | Instruction |
|---|---|
| `csrr rd, csr` | `csrrs rd, csr, x0` |
| `csrw csr, rs` | `csrrw x0, csr, rs` |
| `csrs csr, rs` | `csrrs x0, csr, rs` |
| `csrc csr, rs` | `csrrc x0, csr, rs` |
| `csrwi csr, imm` | `csrrwi x0, csr, imm` |
| `csrsi csr, imm` | `csrrsi x0, csr, imm` |
| `csrci csr, imm` | `csrrci x0, csr, imm` |

### CSR address convention
The address itself says who may use the CSR:

| Bits | Meaning |
|---|---|
| csr[8:9] | Lowest privilege level that may access it: `00` user, `01` supervisor, `10` hypervisor, `11` machine |
| csr[10:11] | `11` means read-only. Any other value means read/write |

Writing a read-only CSR, accessing a CSR from too low a privilege level, or accessing a CSR that doesn't exist raises an illegal-instruction exception.

## Machine mode for riscv-tests
### CSRs
| Address | Name | Used for |
|---|---|---|
| `0x300` | `mstatus` | Machine status: MIE (bit 3), MPIE (bit 7), MPP (bits 11–12) |
| `0x302` | `medeleg` | Exception delegation. Written with 0, so nothing is delegated |
| `0x303` | `mideleg` | Interrupt delegation. Written with 0 |
| `0x304` | `mie` | Interrupt enables. Written with 0 |
| `0x305` | `mtvec` | Trap vector: BASE in bits 2–31, MODE in bits 0–1 (0 = every trap goes to BASE) |
| `0x341` | `mepc` | Address of the instruction that trapped, and where MRET returns to |
| `0x342` | `mcause` | Why the trap happened (see exception codes) |
| `0x343` | `mtval` | Extra trap information, for example the faulting address. 0 is allowed |
| `0xF14` | `mhartid` | Hart (core) number. Read-only, 0 for a single-core VM |

The `p` environment also writes `satp` (`0x180`), `pmpcfg0` (`0x3A0`), `pmpaddr0` (`0x3B0`) and `mnstatus` (`0x744`, Smrnmi). It sets `mtvec` to the next instruction before each of these writes, so a VM without them can raise an illegal-instruction exception and the test continues.

### Exception codes (`mcause`, bit 31 = 0)
| Code | Exception |
|---|---|
| 0 | Instruction address misaligned |
| 2 | Illegal instruction |
| 3 | Breakpoint (EBREAK) |
| 4 | Load address misaligned |
| 6 | Store address misaligned |
| 8 | ECALL from user mode |
| 11 | ECALL from machine mode |

### Taking a trap
1. `mepc` = address of the instruction that caused it. For ECALL this is the ECALL itself, not the next instruction.
2. `mcause` = exception code. `mtval` = extra information, or 0.
3. `mstatus`: MPIE = MIE, MIE = 0, MPP = the privilege level the hart was in.
4. Privilege level = machine.
5. PC = `mtvec` BASE.

### MRET (`0x30200073`)
1. PC = `mepc`.
2. Privilege level = MPP.
3. `mstatus`: MIE = MPIE, MPIE = 1, MPP = user.

### What the `p` environment does with them
1. `reset_vector` clears x1–x31, checks `mhartid`, writes the optional CSRs, and sets `mtvec` to `trap_vector`.
2. It clears `mstatus`, so MPP = user, puts the first test's address in `mepc`, and runs MRET. The tests run in user mode.
3. `RVTEST_PASS` and `RVTEST_FAIL` put 93 in `a7` and run ECALL. The trap arrives at `trap_vector` with `mcause` = 8.
4. `trap_vector` writes TESTNUM (`gp`) to the `tohost` symbol: 1 means pass, and otherwise the value is `(test number << 1) | 1`. The VM stops when `tohost` is written.

`RVTEST_CODE_END` is `unimp`, which is `csrrw x0, cycle, x0` (`0xC0001073`). `cycle` is read-only, so it always raises an illegal-instruction exception. It is only reached if a test falls through.

## Worked example
`0x00830233`:
- opcode = `0110011` → OP (R-type)
- rd = 4, funct3 = `000`, rs1 = 6, rs2 = 8, funct7 = `0000000`
- So this is `ADD x4, x6, x8`.

Setting funct7[5], giving `0x40830233`, turns it into `SUB x4, x6, x8`.
