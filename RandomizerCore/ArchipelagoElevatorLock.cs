using System;

namespace Z2Randomizer.RandomizerCore;

/// <summary>
/// Archipelago palace elevators: the keyhole tile that a locked entrance elevator shows in the middle of its two slabs
/// (Asm/PalaceElevators.s). Every slot of the fixed $1C00 sprite page (CHR bank $68) has a user, so the keyhole is in a
/// copy of that page in the unused bank $69. It replaces tiles $fe/$ff there, which are only drawn in towns and on the
/// "Register your name" screen.
/// </summary>
public static class ArchipelagoElevatorLock
{
    private const int PageSize = 0x400;

    /// <summary>CHR offset of the fixed item page, bank $68.</summary>
    public const int ItemPageChrOffset = 0x1A000;

    /// <summary>CHR offset of the copy, bank $69.</summary>
    public const int LockedPageChrOffset = 0x1A400;

    /// <summary>CHR offset of tile $fe in the copy.</summary>
    public const int KeyholeChrOffset = LockedPageChrOffset + 0x3E0;

    /// <summary>The keyhole in the top tile ($fe). The bottom tile ($ff) is blank, as a slab is only 8 pixels tall.</summary>
    public static readonly byte[] Keyhole = Convert.FromHexString(
        "FFE7C3C3E7EFE7FF007E7E7E7E7E7E00" + "00000000000000000000000000000000");

    /// <summary>
    /// Copies the item page and adds the keyhole. Call after everything else that writes bank $68.
    /// </summary>
    public static void Apply(byte[] rom)
    {
        int start = rom.Length > 16 ? 16 + rom[4] * 0x4000 : 16;
        if (start + LockedPageChrOffset + PageSize > rom.Length)
        {
            throw new InvalidOperationException("ROM CHR is too small for the Archipelago elevator lock");
        }
        Array.Copy(rom, start + ItemPageChrOffset, rom, start + LockedPageChrOffset, PageSize);
        Keyhole.CopyTo(rom, start + KeyholeChrOffset);
    }
}
