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
    jsr IsElevatorLocked    ; y is free here, the caller overwrites it
    bcc @Done
        lda #0
        sta $0743           ; as if nothing were held
@Done:
    lda $0743
    rts

; carry set = the elevator in this room is a locked palace entrance elevator. Clobbers a and y.
.reloc
IsElevatorLocked:
    lda WorldNumber
    cmp #3                  ; elevators outside palaces always work
    bcc @Open
        ldy PalaceNumber
        lda MapNumber
        cmp ElevatorEntranceMaps-1,y
        bne @Open           ; only the entrance elevator is locked
            lda ApElevatorMask
            and ElevatorBits-1,y
            bne @Open
                sec
                rts
@Open:
    clc
    rts

; A locked elevator is drawn with a keyhole in the middle of both slabs, in another palette. The keyhole is in tiles
; $fe/$ff of CHR bank $69, a copy of the fixed $1C00 sprite page (bank $68) made by ArchipelagoElevatorLock.cs. The
; bank is mapped only while a locked elevator is on screen: SwapCHR (MMC5.s) maps $68 again on every area load, since
; towns use $fe/$ff for the hint mark and the client rewrites the item tiles in bank $68.
ITEM_SPRITE_BANK = $68
LOCKED_SPRITE_BANK = $69
LOCKED_TILE = $ff           ; odd = $1000 pattern table, top tile $fe
LOCKED_PALETTE = 2          ; vanilla elevators use sprite palette 1

; the end of the elevator's draw routine: "ldx $10", "rts". y = the elevator's first OAM offset + 20
.org $ef8e
    jmp DrawElevatorLock

.reloc
DrawElevatorLock:
    tya
    pha
    jsr IsElevatorLocked
    pla
    tay
    ldx #ITEM_SPRITE_BANK
    bcc @SetBank
        lda #LOCKED_PALETTE
        sta $0202-20,y      ; top slab: left, middle, right (the third sprite)
        sta $0206-20,y
        sta $020a-20,y
        sta $020e-20,y      ; bottom slab
        sta $0212-20,y
        sta $0216-20,y
        lda #LOCKED_TILE
        sta $0205-20,y      ; the middle sprite of each slab
        sta $0211-20,y
        ldx #LOCKED_SPRITE_BANK
@SetBank:
    stx SpChrBank7Reg
    ldx $10
    rts

ElevatorBits:
    .byte $01, $02, $04, $08, $10, $20, $40
