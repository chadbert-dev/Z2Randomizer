using Desktop.Common;
using FluentAssertions;
using Z2Randomizer.RandomizerCore;
using Z2Randomizer.RandomizerCore.Sidescroll.Palace;

namespace Z2Randomizer.Tests;

[TestClass]
public class ArchipelagoPalaceElevatorTests
{
    private static RandomizerProperties Props(PalaceStyle style = PalaceStyle.RECONSTRUCTED) => new()
    {
        AddPalaceElevators = true,
        PalaceStyles = [style, style, style, style, style, style, PalaceStyle.VANILLA],
        PalaceItemRoomCounts = [1, 0, 3, 1, 1, 1, 0],
        UsePalaceItemRoomCountIndicator = true,
    };

    [TestMethod]
    public void RoomCounts_AreTwoPerPalaceAndNoneInTheGreatPalace()
    {
        var props = Props();

        RandomizerConfiguration.ApplyPalaceElevatorRoomCounts(props);

        props.PalaceItemRoomCounts.Should().Equal(2, 2, 2, 2, 2, 2, 0);
        props.UsePalaceItemRoomCountIndicator.Should().BeFalse();
    }

    [TestMethod]
    public void RoomCounts_AreUntouchedWithoutTheOption()
    {
        var props = Props();
        props.AddPalaceElevators = false;

        RandomizerConfiguration.ApplyPalaceElevatorRoomCounts(props);

        props.PalaceItemRoomCounts.Should().Equal(1, 0, 3, 1, 1, 1, 0);
    }

    [TestMethod]
    public void VanillaPalaces_AreRejected()
    {
        var act = () => RandomizerConfiguration.ApplyPalaceElevatorRoomCounts(Props(PalaceStyle.VANILLA));

        act.Should().Throw<UserFacingException>();
    }

    [TestMethod]
    public void MarioMode_IsRejected()
    {
        var props = Props();
        props.MarioMode = true;

        var act = () => RandomizerConfiguration.ApplyPalaceElevatorRoomCounts(props);

        act.Should().Throw<UserFacingException>();
    }

    [TestMethod]
    [DataRow(false, false, 0x00)]
    [DataRow(true, false, 0x01)]
    [DataRow(false, true, 0x02)]
    [DataRow(true, true, 0x03)]
    public void Signature_SaysWhetherTheElevatorsAreLocked(bool itemTimes, bool elevators, int features)
    {
        var block = ArchipelagoSignature.Build("Tester", "1", 1, itemTimes, elevators);

        block[ArchipelagoSignature.FeaturesOffset].Should().Be((byte)features);
    }

    /// <summary>
    /// Whole seeds with the option on, across flag sets. These need the vanilla ROM, like ArchipelagoSeedTests.
    /// </summary>
    [TestMethod]
    [DataRow("RAABvvyhAsnA3hTamjSnFbDdHW+#5yqsvMVs1FHyAAnADtA", "12345")]
    [DataRow("RAABvvyhAsnA3hTamjSnFbDdHW+#5yqsvMVs1FHyAAnADtA", "777")]
    [DataRow("RAABvvyhAsjhmhWERjRSL5G7ot+#TFSVLRWWuLxhABLACX", "24680")]
    public async Task Seed_LocksEveryEntranceElevator(string flags, string seed)
    {
        var path = Environment.GetEnvironmentVariable("Z2R_VANILLA_ROM");
        if (string.IsNullOrEmpty(path) || !File.Exists(path))
        {
            Assert.Inconclusive("Set Z2R_VANILLA_ROM to the path of the vanilla Zelda II ROM to run the seed tests.");
        }
        var config = new RandomizerConfiguration(flags)
        {
            Seed = seed,
            ArchipelagoMode = true,
            ArchipelagoSlotName = "Tester",
            AddPalaceElevators = true,
        };
        var rooms = new PalaceRooms(File.ReadAllText("PalaceRooms.json"), false);
        var hyrule = new Hyrule((options, debug) => new DesktopJsEngine(options, debug), rooms);

        var result = await hyrule.Randomize(await File.ReadAllBytesAsync(path!), config, _ => Task.CompletedTask,
            CancellationToken.None);

        result.success.Should().BeTrue(result.messages);
        var rom = result.romdata!;
        // PRG bank 7 $D8D3, "lda $0743" in vanilla, now "jsr PalaceElevatorInput"
        rom[16 + 7 * 0x4000 + (0xd8d3 - 0xc000)].Should().Be(0x20);
        // no entrance leads further in any way but its elevator: nothing to the right
        foreach (var palace in hyrule.palaces)
        {
            (palace.Entrance!.Connections[3] & 0xfc).Should().BeOneOf([0, 0xfc], $"palace {palace.Number}");
        }
        var yaml = hyrule.GenerateArchipelagoYaml();
        yaml.Should().Contain("  add_palace_elevators: true\n").And.Contain("GREAT_PALACE:boss");
        foreach (var palace in Enumerable.Range(1, 6))
        {
            yaml.Should().Contain($"PALACE{palace}:item1: ").And.Contain($"PALACE{palace}:item2: ");
        }
        var exportPath = Environment.GetEnvironmentVariable("Z2R_EXPORT_DIR");
        if (!string.IsNullOrEmpty(exportPath))
        {
            await File.WriteAllTextAsync(Path.Combine(exportPath, $"{seed}.yaml"), yaml);
            await File.WriteAllBytesAsync(Path.Combine(exportPath, $"{seed}.nes"), rom);
        }
    }
}
