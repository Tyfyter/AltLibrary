using AltLibrary.Common.AltOres;
using AltLibrary.Common.Equivalency;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace AltLibrary.Common.AltBiomes;
public class BiomeSlotLoader : ILoadable {
	internal static List<BiomeSlot> biomeSlots = [];
	internal static List<AltBiome>[] BiomesByType { get; private set; }
	public static int BiomeSlotCount => biomeSlots.Count;
	internal static int[][] biomeder;
	internal static void SortBiomeSlots() {
		if ((biomeSlots?.Count ?? 0) <= 0) return;
		TopoSort<BiomeSlot> sort = new(biomeSlots,
			slot => slot.SortAfter().Except([ModContent.GetInstance<FallbackBiomeSlot>()]),
			slot => slot.SortBefore()
		);
		biomeSlots = sort.Sort();

		biomeder = new int[biomeSlots.Count][];
		BiomesByType = new List<AltBiome>[BiomeSlotCount];
		for (int i = 0; i < biomeSlots.Count; i++) {
			biomeSlots[i].Type = i;
			biomeder[i] = new int[biomeSlots.Count];
			BiomesByType[i] = [];
		}
		for (int i = 0; i < biomeSlots.Count; i++) {
			foreach (BiomeSlot item in sort.AllDependencies(biomeSlots[i])) {
				biomeder[i][item.Type] = 1;
				biomeder[item.Type][i] = -1;
			}
			foreach (BiomeSlot item in sort.AllDependendents(biomeSlots[i])) {
				biomeder[i][item.Type] = -1;
				biomeder[item.Type][i] = 1;
			}
		}
		NewWorldCreationMenu.Setup();
	}
	public static BiomeSlot GetBiomeSlot(int type) => biomeSlots[type];
	public static IEnumerable<BiomeSlot> GetBiomeSlots() => biomeSlots;
	public static IReadOnlyList<AltBiome> GetBiomes(int type) => GetBiomes(biomeSlots[type]);
	public static IReadOnlyList<AltBiome> GetBiomes<TBiomeSlot>() where TBiomeSlot : BiomeSlot => GetBiomes(ModContent.GetInstance<TBiomeSlot>());
	public static int BiomeSlotType<TBiomeSlot>() where TBiomeSlot : BiomeSlot => ModContent.GetInstance<TBiomeSlot>().Type;
	public static IReadOnlyList<AltBiome> GetBiomes(BiomeSlot slot) => BiomesByType[slot.Type];
	/*public static IEnumerable<AltBiome> GetBiomes(BiomeSlot slot) {
		for (int i = 0; i < AltLibrary.Biomes.Count; i++) {
			if (AltLibrary.Biomes[i].BiomeSlot == slot) yield return AltLibrary.Biomes[i];
		}
	}*/
	public void Load(Mod mod) { }
	public void Unload() => biomeSlots = null;
#pragma warning disable CS0618 // Type or member is obsolete
	internal static BiomeSlot GetLegacySlot(BiomeType legacyType) => legacyType switch {
		BiomeType.Evil => ModContent.GetInstance<EvilBiomeSlot>(),
		BiomeType.Hallow => ModContent.GetInstance<HallowBiomeSlot>(),
		BiomeType.Hell => ModContent.GetInstance<HellBiomeSlot>(),
		BiomeType.Jungle => ModContent.GetInstance<JungleBiomeSlot>(),
		BiomeType.New => throw new ArgumentException("Cannot set unspecified biome slot", nameof(legacyType)),
		_ => ModContent.GetInstance<FallbackBiomeSlot>()
	};
#pragma warning restore CS0618 // Type or member is obsolete
}
[ReinitializeDuringResizeArrays]
static class Biomederer {
	static Biomederer() {
		BiomeSlotLoader.SortBiomeSlots();
	}
}
public abstract class BiomeSlot : ModType, ILocalizedModType, IComparable<BiomeSlot>, IEquivalentKeySlot {
	public virtual IEnumerable<BiomeSlot> SortAfter() => [
		ModContent.GetInstance<JungleBiomeSlot>()
	];
	public virtual IEnumerable<BiomeSlot> SortBefore() => [];
	public int Type { get; internal set; }
#pragma warning disable CS0618 // Type or member is obsolete
	public abstract AltBiome DefaultBiome { get; }
	internal virtual BiomeType BiomeType => BiomeType.New;
	public virtual bool Selectable => true;
	public virtual bool NPCsHate => false;
	public virtual bool AddBiomeChest => false;
	public virtual (int chestTileType, int contain, int style2) FallbackBiomeChest => (TileID.Containers, ItemID.RemnantsofDevotion, 6);
	public virtual int MimicSpawnKey => -1;
	public abstract float FishingPriority { get; }
	internal virtual bool OldBiomeType => false;

	/// <summary>
	/// The name of this biome that will display on the biome selection screen.
	/// </summary>
	public virtual LocalizedText DisplayName => this.GetLocalization("DisplayName", PrettyPrintName);
	public string LocalizationCategory => "AltBiomeSlot";
	protected sealed override void Register() {
		this.ThrowIfUnsynced("biome slot");
		if (AddBiomeChest && FallbackBiomeChest == (TileID.Containers, ItemID.RemnantsofDevotion, 6)) {
			PegasusLib.PegasusLib.LogLoadingWarning(Language.GetOrRegister("Mods.AltLibrary.Warnings.MissingDefaultBiomeChest").WithFormatArgs(DisplayName));
		}
		ModTypeLookup<BiomeSlot>.Register(this);
		BiomeSlotLoader.biomeSlots.Add(this);
		_ = DisplayName;
	}
	public sealed override void SetupContent() {
		SetStaticDefaults();
	}
	public override void SetStaticDefaults() { }
	public int CompareTo(BiomeSlot other) => BiomeSlotLoader.biomeder[Type][other.Type];
	public static bool operator <(BiomeSlot left, BiomeSlot right) => left.CompareTo(right) < 0;
	public static bool operator <=(BiomeSlot left, BiomeSlot right) => left.CompareTo(right) <= 0;
	public static bool operator >(BiomeSlot left, BiomeSlot right) => left.CompareTo(right) > 0;
	public static bool operator >=(BiomeSlot left, BiomeSlot right) => left.CompareTo(right) >= 0;
}
public sealed class EvilBiomeSlot : BiomeSlot {
	public override AltBiome DefaultBiome => WorldGen.crimson ? ModContent.GetInstance<CrimsonAltBiome>() : ModContent.GetInstance<CorruptionAltBiome>();
	internal override BiomeType BiomeType => BiomeType.Evil;
	public override bool NPCsHate => true;
	public override int MimicSpawnKey => ItemID.NightKey;
	public override float FishingPriority => 0;
	internal override bool OldBiomeType => true;
	public override IEnumerable<BiomeSlot> SortAfter() => [];
}
public sealed class HallowBiomeSlot : BiomeSlot {
	public override AltBiome DefaultBiome => ModContent.GetInstance<HallowAltBiome>();
	internal override BiomeType BiomeType => BiomeType.Hallow;
	public override int MimicSpawnKey => ItemID.LightKey;
	public override float FishingPriority => 1;
	internal override bool OldBiomeType => true;
	public override IEnumerable<BiomeSlot> SortAfter() => [
		ModContent.GetInstance<EvilBiomeSlot>()
	];
}
public sealed class HellBiomeSlot : BiomeSlot {
	public override AltBiome DefaultBiome => ModContent.GetInstance<UnderworldAltBiome>();
	internal override BiomeType BiomeType => BiomeType.Hell;
	public override float FishingPriority => 2;
	internal override bool OldBiomeType => true;
	public override IEnumerable<BiomeSlot> SortAfter() => [
		ModContent.GetInstance<HallowBiomeSlot>()
	];
}
public sealed class JungleBiomeSlot : BiomeSlot {
	public override AltBiome DefaultBiome => ModContent.GetInstance<JungleAltBiome>();
	internal override BiomeType BiomeType => BiomeType.Jungle;
	public override float FishingPriority => 3;
	internal override bool OldBiomeType => true;
	public override IEnumerable<BiomeSlot> SortAfter() => [
		ModContent.GetInstance<HellBiomeSlot>()
	];
}
public sealed class IceBiomeSlot : BiomeSlot {
	public override AltBiome DefaultBiome => ModContent.GetInstance<SnowAltBiome>();
	public override float FishingPriority => 2;
	public override bool AddBiomeChest => true;
	public override (int chestTileType, int contain, int style2) FallbackBiomeChest => (TileID.Containers, ItemID.StaffoftheFrostHydra, 27);
	public override IEnumerable<BiomeSlot> SortAfter() => [
		ModContent.GetInstance<JungleBiomeSlot>()
	];
}
public sealed class DesertBiomeSlot : BiomeSlot {
	public override AltBiome DefaultBiome => ModContent.GetInstance<DesertAltBiome>();
	public override float FishingPriority => 1;
	public override bool AddBiomeChest => true;
	public override (int chestTileType, int contain, int style2) FallbackBiomeChest => (TileID.Containers2, ItemID.StormTigerStaff, 13);
	public override IEnumerable<BiomeSlot> SortAfter() => [
		ModContent.GetInstance<IceBiomeSlot>()
	];
}
public sealed class FallbackBiomeSlot : BiomeSlot {
	public override AltBiome DefaultBiome => null;
	internal override BiomeType BiomeType => BiomeType.None;
	public override float FishingPriority => -1;
	public override IEnumerable<BiomeSlot> SortAfter() => ModContent.GetContent<BiomeSlot>();
}