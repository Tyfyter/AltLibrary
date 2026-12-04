using PegasusLib;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace AltLibrary.Common.AltBiomes {
	/// <summary>
	/// Handles <see cref="IsActive"/> for the provided alt biome, otherwise the same as <see cref="FishingLootPool"/>
	/// </summary>
	public class FishingLootPool<TAltBiome> : FishingLootPool where TAltBiome : AltBiome {
		public override bool IsActive(Player player, FishingAttempt attempt) {
			if (player.ZoneDungeon) return false;
			TAltBiome biome = ModContent.GetInstance<TAltBiome>();
			if (biome.BiomeSlot is not EvilBiomeSlot and not FallbackBiomeSlot) {
				if (player.ZoneDesert && Main.rand.NextBool()) return false;
				foreach (AltBiome other in AltLibrary.Biomes) {
					if (other == biome) continue;
					if (other.BiomeSlot > biome.BiomeSlot) return false;
				}
			}
			return biome.Biome.IsInBiome(player);
		}
	}
}
