using AltLibrary.Common.AltBiomes;
using AltLibrary.Common.AltOres;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using static Terraria.GameContent.Bestiary.IL_BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions;
using static Terraria.ModLoader.ModContent;

namespace AltLibrary.Common.Systems {
	public class WorldBiomeManager : ModSystem {
		public static AltBiome GetWorldEvil(bool includeVanilla = true, bool includeDrunk = false) {
			if (Main.drunkWorld && includeDrunk) {
				if (includeVanilla || DrunkEvil is not VanillaBiome) {
					return DrunkEvil;
				}
			}
			if (includeVanilla || WorldEvil is not VanillaBiome) {
				return WorldEvil;
			}
			return null;
		}
		public static AltBiome GetDrunkEvil(bool includeVanilla = true) {
			if (includeVanilla || DrunkEvil is not VanillaBiome) {
				return DrunkEvil;
			}
			return null;
		}
		public static AltBiome GetWorldHallow(bool includeVanilla = true) {
			if (includeVanilla || WorldHallow is not VanillaBiome) {
				return WorldHallow;
			}
			return null;
		}
		public static AltBiome GetWorldHell(bool includeVanilla = true) {
			if (!includeVanilla && WorldHell is VanillaBiome) return null;
			return WorldHell;
		}
		public static AltBiome GetWorldJungle(bool includeVanilla = true) {
			if (!includeVanilla && WorldJungle is VanillaBiome) return null;
			return WorldJungle;
		}

		[Obsolete]
		public static string WorldEvilName {
			get => WorldEvil.FullName;
			internal set {
				if (value == "") {
					WorldEvil = WorldGen.crimson ? GetInstance<CrimsonAltBiome>() : GetInstance<CorruptionAltBiome>();
				} else if (TryFind(value, out AltBiome altEvil)) {
					WorldEvil = altEvil;
				} else {
					WorldEvil = new UnloadedAltBiome(value, BiomeType.Evil);
				}
			}
		}
		[Obsolete("Use WorldEvil instead")]
		public static AltBiome WorldEvilBiome {
			get => WorldEvil;
			set => WorldEvil = value;
		}
		public static AltBiome WorldEvil {
			get => GetAltBiome<EvilBiomeSlot>();
			set => GetAltBiome<EvilBiomeSlot>() = value;
		}
		[Obsolete("Use WorldHallow instead")]
		public static AltBiome WorldHallowBiome {
			get => WorldHallow;
			set => WorldHallow = value;
		}

		[Obsolete]
		public static string WorldHallowName {
			get => WorldHallow.FullName;
			internal set {
				if (value == "") {
					WorldHallow = GetInstance<HallowAltBiome>();
				} else if (TryFind(value, out AltBiome altHallow)) {
					WorldHallow = altHallow;
				} else {
					WorldHallow = new UnloadedAltBiome(value, BiomeType.Hallow);
				}
			}
		}
		public static AltBiome WorldHallow {
			get => GetAltBiome<HallowBiomeSlot>();
			set => GetAltBiome<HallowBiomeSlot>() = value;
		}
		public static AltBiome WorldHell {
			get => GetAltBiome<HellBiomeSlot>();
			set => GetAltBiome<HellBiomeSlot>() = value;
		}

		[Obsolete]
		public static string WorldHellName {
			get => WorldHell.FullName;
			internal set {
				if (value == "") {
					WorldHell = GetInstance<UnderworldAltBiome>();
				} else if (TryFind(value, out AltBiome altHell)) {
					WorldHell = altHell;
				} else {
					WorldHell = new UnloadedAltBiome(value, BiomeType.Hell);
				}
			}
		}
		public static AltBiome WorldJungle {
			get => GetAltBiome<JungleBiomeSlot>();
			set => GetAltBiome<JungleBiomeSlot>() = value;
		}

		[Obsolete]
		public static string WorldJungleName {
			get => WorldJungle.FullName;
			internal set {
				if (value == "") {
					WorldJungle = GetInstance<JungleAltBiome>();
				} else if (TryFind(value, out AltBiome altJungle)) {
					WorldJungle = altJungle;
				} else {
					WorldJungle = new UnloadedAltBiome(value, BiomeType.Jungle);
				}
			}
		}
		internal static string drunkEvilName = "";
		private static AltBiome drunkEvil;
		public static AltBiome DrunkEvil {
			get {
				if (drunkEvil is not null) return drunkEvil;
				if (!TryFind(drunkEvilName, out drunkEvil)) {
					switch (drunkEvilName) {
						case "Terraria/Crimson":
						drunkEvil = GetInstance<CrimsonAltBiome>();
						break;

						default:
						drunkEvil = GetInstance<CorruptionAltBiome>();
						break;
					}
				}
				return drunkEvil;
			}
			set {
				if (value is null) {
					_ = DrunkEvil;
				} else {
					drunkEvil = value;
					if (value is VanillaBiome) {
						drunkEvilName = "Terraria/" + (value is CrimsonAltBiome ? "Crimson" : "Corruption");
					} else {
						drunkEvilName = value.FullName;
					}
				}
			}
		}
		internal static AltBiome[] UnsetBiomes => new AltBiome[BiomeSlotLoader.BiomeSlotCount - 1];
		internal static AltBiome[] biomes;
		static List<(string slot, string Biome)> unloadedBiomes;
		public static ref AltBiome GetAltBiome<TBiomeSlot>() where TBiomeSlot : BiomeSlot => ref GetAltBiome(GetInstance<TBiomeSlot>());
		public static ref AltBiome GetAltBiome(BiomeSlot slot) => ref biomes[slot.Type];

		internal static AltOre[] ores;
		static List<(string slot, string ore)> unloadedOres;
		public static ref AltOre GetAltOre<TOreSlot>() where TOreSlot : OreSlot => ref GetAltOre(GetInstance<TOreSlot>());
		public static ref AltOre GetAltOre(OreSlot slot) => ref ores[slot.Type];
		internal static int hmOreIndex = 0;

		public static bool IsCorruption => WorldEvil is CorruptionAltBiome;
		public static bool IsCrimson => WorldEvil is CrimsonAltBiome;
		public static bool IsAnyModdedEvil => WorldEvil is not VanillaBiome;

		//do not need to sync, world seed should be constant between players
		internal static AltOre[] drunkCobaltCycle;
		internal static AltOre[] drunkMythrilCycle;
		internal static AltOre[] drunkAdamantiteCycle;
		public override void Load() {
			drunkCobaltCycle = null;
			drunkMythrilCycle = null;
			drunkAdamantiteCycle = null;
		}

		static int[] biomeCountsWorking = [];
		static int[] biomeCountsFinished = [];
		static byte[] biomePercents = [];

		static ref T[] ValidateSet<T>(ref T[] set, int length) {
			if (set.Length != length) Array.Resize(ref set, length);
			return ref set;
		}
		public static ref int[] BiomeCountsWorking => ref ValidateSet(ref biomeCountsWorking, AltLibrary.Biomes.Count);
		public static ref int[] BiomeCountsFinished => ref ValidateSet(ref biomeCountsFinished, AltLibrary.Biomes.Count);
		public static ref byte[] BiomePercents => ref ValidateSet(ref biomePercents, AltLibrary.Biomes.Count);
		public override void OnWorldLoad() {
			Array.Clear(biomePercents);
		}

		public override void OnWorldUnload() {
			Array.Clear(biomePercents);
			Array.Clear(ores);
		}
		public override void ClearWorld() {
			ores ??= new AltOre[OreSlotLoader.OreSlotCount];
		}
		public override void Unload() {
			WorldEvil = null;
			WorldHallow = null;
			WorldHell = null;
			WorldJungle = null;
			drunkEvilName = null;
			drunkEvil = null;
			hmOreIndex = 0;
			drunkCobaltCycle = null;
			drunkMythrilCycle = null;
			drunkAdamantiteCycle = null;
		}

		public override void SaveWorldData(TagCompound tag) {
#pragma warning disable CS0612 // Type or member is obsolete
			tag.Add("AltLibrary:WorldEvil", WorldEvilName);
			tag.Add("AltLibrary:WorldHallow", WorldHallowName);
#pragma warning restore CS0612 // Type or member is obsolete
			tag.Add("AltLibrary:WorldHell", WorldHell?.FullName ?? "AltLibrary/UnderworldAltBiome");
			tag.Add("AltLibrary:WorldJungle", WorldJungle?.FullName ?? "AltLibrary/JungleAltBiome");
			tag.Add("AltLibrary:DrunkEvil", drunkEvilName);
			tag.Add("Biomes", (biomes ?? []).Where(b => !b.BiomeSlot.OldBiomeType).Select(biome => new TagCompound {
				["Slot"] = biome.BiomeSlot.FullName,
				["Biome"] = biome.FullName
			}).Concat((unloadedBiomes ?? []).Select(unloadedBiome => new TagCompound {
				["Slot"] = unloadedBiome.slot,
				["Biome"] = unloadedBiome.Biome
			})).ToList());
			tag.Add("AltLibrary:Ores", (ores ?? []).Select(ore => new TagCompound {
				["Slot"] = ore.OreSlot.FullName,
				["Ore"] = ore.FullName
			}).Concat((unloadedOres ?? []).Select(unloadedOre => new TagCompound {
				["Slot"] = unloadedOre.slot,
				["Ore"] = unloadedOre.ore
			})).ToList());
			tag.Add("AltLibrary:HardmodeOreIndex", hmOreIndex);

		}
		public override void SaveWorldHeader(TagCompound tag) {
#pragma warning disable CS0612 // Type or member is obsolete
			tag.Add("WorldEvil", WorldEvilName);
			tag.Add("WorldHallow", WorldHallowName);
			tag.Add("WorldHell", WorldHellName);
			tag.Add("WorldJungle", WorldJungleName);
#pragma warning restore CS0612 // Type or member is obsolete
			tag.Add("DrunkEvil", drunkEvilName);
			tag.Add("Biomes", (biomes ?? []).Where(b => !b.BiomeSlot.OldBiomeType).Select(biome => new TagCompound {
				["Slot"] = biome.BiomeSlot.FullName,
				["Biome"] = biome.FullName
			}).Concat((unloadedBiomes ?? []).Select(unloadedBiome => new TagCompound {
				["Slot"] = unloadedBiome.slot,
				["Biome"] = unloadedBiome.Biome
			})).ToList());
			Mod.Logger.Info($"Saved as {tag}");
		}
		public override void LoadWorldData(TagCompound tag) {
			biomes = UnsetBiomes;
			unloadedBiomes = [];
#pragma warning disable CS0612 // Type or member is obsolete
			WorldEvilName = tag.GetString("AltLibrary:WorldEvil");
			WorldHallowName = tag.GetString("AltLibrary:WorldHallow");
			WorldHellName = tag.GetString("AltLibrary:WorldHell");
			WorldJungleName = tag.GetString("AltLibrary:WorldJungle");
#pragma warning restore CS0612 // Type or member is obsolete
			drunkEvilName = tag.GetString("AltLibrary:DrunkEvil");
			if (tag.TryGet("Biomes", out List<TagCompound> selectedBiome)) {
				for (int i = 0; i < selectedBiome.Count; i++) {
					if (!selectedBiome[i].TryGet("Slot", out string slot) || !selectedBiome[i].TryGet("Biome", out string biome)) continue;
					if (TryFind(slot, out BiomeSlot biomeSlot)) {
						if (biomeSlot.OldBiomeType) continue;
						if (!TryFind(biome, out biomes[biomeSlot.Type])) {
							Mod.Logger.Info($"Failed to load unloaded {slot} biome \"{biome}\"");
							biomes[biomeSlot.Type] = new UnloadedNewAltBiome(biomeSlot, biome);
						}
					} else {
						Mod.Logger.Info($"Failed to load unloaded {slot} biome \"{biome}\", slot unloaded");
						unloadedBiomes.Add((slot, biome));
					}
				}
			}
			RewriterSystem.ValidateBiomeSelections();
			Mod.Logger.Info($"Loaded biomes [{string.Join<AltBiome>(", ", biomes)}]");
			ores = new AltOre[OreSlotLoader.OreSlotCount];
			unloadedOres = [];
			if (tag.TryGet("AltLibrary:Ores", out List<TagCompound> selectedOres)) {
				for (int i = 0; i < selectedOres.Count; i++) {
					if (!selectedOres[i].TryGet("Slot", out string slot) || !selectedOres[i].TryGet("Ore", out string ore)) continue;
					if (TryFind(slot, out OreSlot oreSlot)) {
						if (!TryFind(ore, out ores[oreSlot.Type])) {
							Mod.Logger.Info($"Failed to load unloaded {slot} ore \"{ore}\"");
							ores[oreSlot.Type] = new UnloadedOre(oreSlot, ore);
						}
					} else {
						Mod.Logger.Info($"Failed to load unloaded {slot} ore \"{ore}\", slot unloaded");
						unloadedOres.Add((slot, ore));
					}
				}
			}
			for (int i = 0; i < ores.Length; i++) {
				if (ores[i] is null) {
					OreSlot slot = OreSlotLoader.GetOreSlot(i);
					if (slot is CopperOreSlot) {
						ores[i] = AltLibrary.Ores.FirstOrDefault(ore => ore.ore == WorldGen.SavedOreTiers.Copper) ?? GetInstance<CopperAltOre>();
					} else if (slot is IronOreSlot) {
						ores[i] = AltLibrary.Ores.FirstOrDefault(ore => ore.ore == WorldGen.SavedOreTiers.Iron) ?? GetInstance<IronAltOre>();
					} else if (slot is SilverOreSlot) {
						ores[i] = AltLibrary.Ores.FirstOrDefault(ore => ore.ore == WorldGen.SavedOreTiers.Silver) ?? GetInstance<SilverAltOre>();
					} else if (slot is GoldOreSlot) {
						ores[i] = AltLibrary.Ores.FirstOrDefault(ore => ore.ore == WorldGen.SavedOreTiers.Gold) ?? GetInstance<GoldAltOre>();
					} else if (slot is CobaltOreSlot) {
						ores[i] = AltLibrary.Ores.FirstOrDefault(ore => ore.ore == WorldGen.SavedOreTiers.Cobalt) ?? GetInstance<CobaltAltOre>();
					} else if (slot is MythrilOreSlot) {
						ores[i] = AltLibrary.Ores.FirstOrDefault(ore => ore.ore == WorldGen.SavedOreTiers.Mythril) ?? GetInstance<MythrilAltOre>();
					} else if (slot is AdamantiteOreSlot) {
						ores[i] = AltLibrary.Ores.FirstOrDefault(ore => ore.ore == WorldGen.SavedOreTiers.Adamantite) ?? GetInstance<AdamantiteAltOre>();
					}
					ores[i] ??= slot.FallbackOre;
				}
			}
			Mod.Logger.Info($"Loaded ores [{string.Join<AltOre>(", ", ores)}]");
			hmOreIndex = tag.GetInt("AltLibrary:HardmodeOreIndex");
			DrunkEvil = null;

			//reset every unload
			drunkCobaltCycle = null;
			drunkMythrilCycle = null;
			drunkAdamantiteCycle = null;
			UpdateSavedOreTiers();
		}
		internal static void UpdateSavedOreTiers() {
			for (int i = 0; i < ores.Length; i++) {
				if (ores[i] is null) {
					OreSlot slot = OreSlotLoader.GetOreSlot(i);
					if (slot is CopperOreSlot) {
						ores[i] = AltLibrary.Ores.FirstOrDefault(ore => ore.ore == WorldGen.SavedOreTiers.Copper) ?? GetInstance<CopperAltOre>();
					} else if (slot is IronOreSlot) {
						ores[i] = AltLibrary.Ores.FirstOrDefault(ore => ore.ore == WorldGen.SavedOreTiers.Iron) ?? GetInstance<IronAltOre>();
					} else if (slot is SilverOreSlot) {
						ores[i] = AltLibrary.Ores.FirstOrDefault(ore => ore.ore == WorldGen.SavedOreTiers.Silver) ?? GetInstance<SilverAltOre>();
					} else if (slot is GoldOreSlot) {
						ores[i] = AltLibrary.Ores.FirstOrDefault(ore => ore.ore == WorldGen.SavedOreTiers.Gold) ?? GetInstance<GoldAltOre>();
					} else if (slot is CobaltOreSlot) {
						ores[i] = AltLibrary.Ores.FirstOrDefault(ore => ore.ore == WorldGen.SavedOreTiers.Cobalt) ?? GetInstance<CobaltAltOre>();
					} else if (slot is MythrilOreSlot) {
						ores[i] = AltLibrary.Ores.FirstOrDefault(ore => ore.ore == WorldGen.SavedOreTiers.Mythril) ?? GetInstance<MythrilAltOre>();
					} else if (slot is AdamantiteOreSlot) {
						ores[i] = AltLibrary.Ores.FirstOrDefault(ore => ore.ore == WorldGen.SavedOreTiers.Adamantite) ?? GetInstance<AdamantiteAltOre>();
					}
					ores[i] ??= slot.FallbackOre;
				}
			}
			WorldGen.SavedOreTiers.Copper = GetAltOre<CopperOreSlot>().ore;
			WorldGen.SavedOreTiers.Iron = GetAltOre<IronOreSlot>().ore;
			WorldGen.SavedOreTiers.Silver = GetAltOre<SilverOreSlot>().ore;
			WorldGen.SavedOreTiers.Gold = GetAltOre<GoldOreSlot>().ore;
			WorldGen.SavedOreTiers.Cobalt = GetAltOre<CobaltOreSlot>().ore;
			WorldGen.SavedOreTiers.Mythril = GetAltOre<MythrilOreSlot>().ore;
			WorldGen.SavedOreTiers.Adamantite = GetAltOre<AdamantiteOreSlot>().ore;
		}
		public override void PostUpdateTime() => UpdateSavedOreTiers();

		public override void NetSend(BinaryWriter writer) {
			writer.Write(drunkEvil.Type);
			for (int i = 0; i < biomes.Length; i++) {
				writer.Write(biomes[i].Type);
			}
			for (int i = 0; i < ores.Length; i++) {
				writer.Write(ores[i].Type);
			}
			writer.Write(hmOreIndex);
		}

		public override void NetReceive(BinaryReader reader) {
			biomes ??= UnsetBiomes;
			for (int i = 0; i < ores.Length; i++) {
				biomes[i] = ReadBiome(i);
			}
			drunkEvil = ReadBiome(BiomeSlotLoader.BiomeSlotType<EvilBiomeSlot>());
			ores ??= new AltOre[OreSlotLoader.OreSlotCount];
			for (int i = 0; i < ores.Length; i++) {
				ores[i] = AltLibrary.Ores[reader.ReadInt32()];
			}
			hmOreIndex = reader.ReadInt32();
			AltBiome ReadBiome(int slot) {
				int type = reader.ReadInt32();
#pragma warning disable CS0618 // Type or member is obsolete
				if (type == -1) return new UnloadedNewAltBiome(BiomeSlotLoader.biomeSlots[slot], "UnloadedBiome");
#pragma warning restore CS0618 // Type or member is obsolete
				return AltLibrary.GetAltBiome(type);
			}
		}
	}
}
