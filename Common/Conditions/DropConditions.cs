using AltLibrary.Common.AltBiomes;
using AltLibrary.Common.Systems;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.Localization;
using Terraria.ModLoader;
using VanillaConditions = Terraria.GameContent.ItemDropRules.Conditions;

namespace AltLibrary.Common.Conditions; 
public abstract class AltBiomeDropCondition(AltBiome biomeType) : IItemDropRuleCondition {
	public readonly AltBiome BiomeType = biomeType;
	public abstract AltBiome GetWorldBiome();
	public bool CanDrop(DropAttemptInfo info) => GetWorldBiome() == BiomeType;
	public bool CanShowItemDropInUI() => GetWorldBiome() == BiomeType;
	public string GetConditionDescription() => Language.GetTextValue("Mods.AltLibrary.DropRule.Base", BiomeType.DisplayName.Value);
}
public class EvilAltDropCondition(AltBiome biomeType, bool includeDrunk = true) : AltBiomeDropCondition(biomeType) {
	public override AltBiome GetWorldBiome() => WorldBiomeManager.GetWorldEvil(true, includeDrunk);
}
public class HallowAltDropCondition(AltBiome biomeType) : AltBiomeDropCondition(biomeType) {
	public override AltBiome GetWorldBiome() => WorldBiomeManager.WorldHallow;
}
public class HellAltDropCondition(AltBiome biomeType) : AltBiomeDropCondition(biomeType) {
	public override AltBiome GetWorldBiome() => WorldBiomeManager.WorldHell;
}
public class JungleAltDropCondition(AltBiome biomeType) : AltBiomeDropCondition(biomeType) {
	public override AltBiome GetWorldBiome() => WorldBiomeManager.WorldJungle;
}
public class NewAltDropCondition(BiomeSlot biomeSlot, AltBiome biomeType) : AltBiomeDropCondition(biomeType) {
	public override AltBiome GetWorldBiome() => WorldBiomeManager.GetAltBiome(biomeSlot);
}
public class NewAltDropCondition<TBiomeSlot>(AltBiome biomeType) : NewAltDropCondition(ModContent.GetInstance<TBiomeSlot>(), biomeType) where TBiomeSlot : BiomeSlot { }
public class SoulOfNight : IItemDropRuleCondition, IProvideItemConditionDescription {
	public bool CanDrop(DropAttemptInfo info) {
		if (VanillaConditions.SoulOfWhateverConditionCanDrop(info)) {
			if (info.player.ZoneCorrupt || info.player.ZoneCrimson) return true;
			foreach (AltBiome biome in BiomeSlotLoader.GetBiomes<EvilBiomeSlot>()) {
				if (biome.Biome is not ModBiome modBiome) continue;
				if (info.player.InModBiome(modBiome)) return true;
			}
		}
		return false;
	}
	public bool CanShowItemDropInUI() => Main.hardMode;
	public string GetConditionDescription() => Language.GetTextValue("Mods.Origins.ItemDropConditions.SoulOfNight");
}
public class SoulOfLight : IItemDropRuleCondition, IProvideItemConditionDescription {
	public bool CanDrop(DropAttemptInfo info) {
		if (VanillaConditions.SoulOfWhateverConditionCanDrop(info)) {
			if (info.player.ZoneHallow) return true;
			foreach (AltBiome biome in BiomeSlotLoader.GetBiomes<HallowBiomeSlot>()) {
				if (biome.Biome is not ModBiome modBiome) continue;
				if (info.player.InModBiome(modBiome)) return true;
			}
		}
		return false;
	}
	public bool CanShowItemDropInUI() => Main.hardMode;
	public string GetConditionDescription() => Language.GetTextValue("Mods.Origins.ItemDropConditions.SoulOfLight");
}
