using AltLibrary.Common.Conditions;
using PegasusLib;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;
using VanillaConditions = Terraria.GameContent.ItemDropRules.Conditions;

namespace AltLibrary.Common; 
class GlobalDrops : GlobalNPC {
	public override void ModifyGlobalLoot(GlobalLoot globalLoot) {
		foreach (ItemDropWithConditionRule rule in globalLoot.Get().FindDropRules<ItemDropWithConditionRule>(rule => rule.condition is VanillaConditions.SoulOfNight or VanillaConditions.SoulOfLight)) {
			rule.condition = rule.condition is VanillaConditions.SoulOfNight ? new SoulOfNight() : new SoulOfLight();
		}
	}
}