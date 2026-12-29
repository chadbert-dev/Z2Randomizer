.include "z2r.inc"

.import ElevatorEntranceMaps

; Archipelago palace elevators. A palace's entrance elevator ignores up and down until the multiworld has given that
; palace's elevator item. The client keeps ApElevatorMask up to date (bit n-1 = palace n is open). ClearStackRAM
; zeroes it at reset, so every palace starts locked. ElevatorEntranceMaps (the map number of each palace's entrance
; room, palace 1-6 then the Great Palace) is added by the randomizer.

.segment "PRG7"

; the elevator object reading the held up/down bits while Link stands on it: "lda $0743"
.org $d8d3
    jsr PalaceElevatorInput

.reloc
PalaceElevatorInput:
    lda WorldNumber
    cmp #3                  ; elevators outside palaces always work
    bcc @Done
        ldy PalaceNumber    ; y is free here, the caller overwrites it
        lda MapNumber
        cmp ElevatorEntranceMaps-1,y
        bne @Done           ; only the entrance elevator is locked
            lda ApElevatorMask
            and ElevatorBits-1,y
            bne @Done
                sta $0743   ; a = 0, as if nothing were held
@Done:
    lda $0743
    rts

ElevatorBits:
    .byte $01, $02, $04, $08, $10, $20, $40
