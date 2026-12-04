using AltLibrary.Common.AltBiomes;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;

namespace AltLibrary.Common.Systems {
	internal class RewriterSystem : ModSystem {
		public override void OnWorldLoad() {
			/*WorldBiomeManager.WorldEvil ??= WorldGen.crimson ? GetInstance<CrimsonAltBiome>() : GetInstance<CorruptionAltBiome>();
			WorldBiomeManager.WorldHallow ??= GetInstance<HallowAltBiome>();
			WorldBiomeManager.WorldHell ??= GetInstance<UnderworldAltBiome>();
			WorldBiomeManager.WorldJungle ??= GetInstance<JungleAltBiome>();
			WorldBiomeManager.drunkEvilName ??= "";
			WorldBiomeManager.DrunkEvil = null;*/
		}
		public static void ValidateBiomeSelections() {
			HashSet<AltBiome> biomes = [..WorldBiomeManager.biomes];
			HashSet<BiomeSlot> hasBiomes = [];
			foreach (AltBiome biome in biomes) {
				if (biome is null) continue;
				hasBiomes.Add(biome.BiomeSlot);
				WorldBiomeManager.GetAltBiome(biome.BiomeSlot) = biome;
			}
			foreach (BiomeSlot slot in BiomeSlotLoader.GetBiomeSlots()) {
				if (slot is not FallbackBiomeSlot) WorldBiomeManager.GetAltBiome(slot) ??= slot.DefaultBiome;
			}

			if (WorldBiomeManager.WorldEvil is not VanillaBiome && WorldGen.crimson) {
				WorldGen.crimson = false;
			}
		}
	}
}
