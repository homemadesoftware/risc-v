    .globl  _start

    .text
_start:
    lui     a0, %hi(message)        # address of the message
    addi    a0, a0, %lo(message)
    addi    a7, zero, 93            # exit system call
    ecall

    .data
message:
    .asciz  "Hello from the ELF visitor test"
