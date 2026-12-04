using AltLibrary.Common.Equivalency;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace AltLibrary.Common.AltOres; 
public abstract class VanillaOreSlot : OreSlot {
	internal override string RecipeGroupName => Name[..^nameof(OreSlot).Length];
}
public class CopperOreSlot : VanillaOreSlot {
	public override AltOre FallbackOre => ModContent.GetInstance<CopperAltOre>();
	public override void SetStaticDefaults() {
		ItemEquivalent.AddEquivalent<CopperAltOre>(ItemID.AmethystStaff, ItemID.AmethystStaff);
		ItemEquivalent.AddEquivalent<CopperAltOre>(ItemID.CopperPickaxe, ItemID.CopperPickaxe);
		ItemEquivalent.AddEquivalent<CopperAltOre>(ItemID.CopperAxe, ItemID.CopperAxe);
		ItemEquivalent.AddEquivalent<CopperAltOre>(ItemID.CopperShortsword, ItemID.CopperShortsword);
		ItemEquivalent.AddEquivalent<CopperAltOre>(ItemID.CopperBroadsword, ItemID.CopperBroadsword);
		ItemEquivalent.AddEquivalent<CopperAltOre>(ItemID.CopperHelmet, ItemID.CopperHelmet);
		ItemEquivalent.AddEquivalent<CopperAltOre>(ItemID.CopperChainmail, ItemID.CopperChainmail);
		ItemEquivalent.AddEquivalent<CopperAltOre>(ItemID.CopperGreaves, ItemID.CopperGreaves);

		ItemEquivalent.AddEquivalent<TinAltOre>(ItemID.AmethystStaff, ItemID.TopazStaff);
		ItemEquivalent.AddEquivalent<TinAltOre>(ItemID.CopperPickaxe, ItemID.TinPickaxe);
		ItemEquivalent.AddEquivalent<TinAltOre>(ItemID.CopperAxe, ItemID.TinAxe);
		ItemEquivalent.AddEquivalent<TinAltOre>(ItemID.CopperShortsword, ItemID.TinShortsword);
		ItemEquivalent.AddEquivalent<TinAltOre>(ItemID.CopperBroadsword, ItemID.TinBroadsword);
		ItemEquivalent.AddEquivalent<TinAltOre>(ItemID.CopperHelmet, ItemID.TinHelmet);
		ItemEquivalent.AddEquivalent<TinAltOre>(ItemID.CopperChainmail, ItemID.TinChainmail);
		ItemEquivalent.AddEquivalent<TinAltOre>(ItemID.CopperGreaves, ItemID.TinGreaves);
	}
}
public class IronOreSlot : VanillaOreSlot {
	public override AltOre FallbackOre => ModContent.GetInstance<IronAltOre>();
	public override IEnumerable<OreSlot> SortAfter() => [
		ModContent.GetInstance<CopperOreSlot>()
	];
	public override void SetStaticDefaults() {
		ItemEquivalent.AddEquivalent<IronAltOre>(ItemID.IronAnvil, ItemID.IronAnvil);
		ItemEquivalent.AddEquivalent<IronAltOre>(ItemID.IronPickaxe, ItemID.IronPickaxe);
		ItemEquivalent.AddEquivalent<IronAltOre>(ItemID.IronAxe, ItemID.IronAxe);
		ItemEquivalent.AddEquivalent<IronAltOre>(ItemID.IronShortsword, ItemID.IronShortsword);
		ItemEquivalent.AddEquivalent<IronAltOre>(ItemID.IronBroadsword, ItemID.IronBroadsword);
		ItemEquivalent.AddEquivalent<IronAltOre>(ItemID.IronHelmet, ItemID.IronHelmet);
		ItemEquivalent.AddEquivalent<IronAltOre>(ItemID.IronChainmail, ItemID.IronChainmail);
		ItemEquivalent.AddEquivalent<IronAltOre>(ItemID.IronGreaves, ItemID.IronGreaves);

		ItemEquivalent.AddEquivalent<LeadAltOre>(ItemID.IronAnvil, ItemID.LeadAnvil);
		ItemEquivalent.AddEquivalent<LeadAltOre>(ItemID.IronPickaxe, ItemID.LeadPickaxe);
		ItemEquivalent.AddEquivalent<LeadAltOre>(ItemID.IronAxe, ItemID.LeadAxe);
		ItemEquivalent.AddEquivalent<LeadAltOre>(ItemID.IronShortsword, ItemID.LeadShortsword);
		ItemEquivalent.AddEquivalent<LeadAltOre>(ItemID.IronBroadsword, ItemID.LeadBroadsword);
		ItemEquivalent.AddEquivalent<LeadAltOre>(ItemID.IronHelmet, ItemID.LeadHelmet);
		ItemEquivalent.AddEquivalent<LeadAltOre>(ItemID.IronChainmail, ItemID.LeadChainmail);
		ItemEquivalent.AddEquivalent<LeadAltOre>(ItemID.IronGreaves, ItemID.LeadGreaves);
	}
	internal override void SetupRecipeGroups() {
		Bars = RecipeGroup.recipeGroups[RecipeGroupID.IronBar];
		foreach (AltOre ore in OreSlotLoader.GetOres(this)) Bars.ValidItems.Add(ore.bar);
		Ores = new RecipeGroup(
			() => $"{Language.GetTextValue("LegacyMisc.37")} {Language.GetTextValue("Mods.AltLibrary.RecipeGroups.Ores", RecipeGroupDisplayName.Value)}",
			OreSlotLoader.GetOres(this).Select(o => o.oreItem).ToArray()
		);
		RecipeGroup.RegisterGroup(RecipeGroupName + "Ores", Ores);
	}
}
public class SilverOreSlot : VanillaOreSlot {
	public override AltOre FallbackOre => ModContent.GetInstance<SilverAltOre>();
	public override IEnumerable<OreSlot> SortAfter() => [
		ModContent.GetInstance<IronOreSlot>()
	];
	public override void SetStaticDefaults() {
		ItemEquivalent.AddEquivalent<SilverAltOre>(ItemID.SapphireStaff, ItemID.SapphireStaff);
		ItemEquivalent.AddEquivalent<SilverAltOre>(ItemID.SilverPickaxe, ItemID.SilverPickaxe);
		ItemEquivalent.AddEquivalent<SilverAltOre>(ItemID.SilverAxe, ItemID.SilverAxe);
		ItemEquivalent.AddEquivalent<SilverAltOre>(ItemID.SilverShortsword, ItemID.SilverShortsword);
		ItemEquivalent.AddEquivalent<SilverAltOre>(ItemID.SilverBroadsword, ItemID.SilverBroadsword);
		ItemEquivalent.AddEquivalent<SilverAltOre>(ItemID.SilverHelmet, ItemID.SilverHelmet);
		ItemEquivalent.AddEquivalent<SilverAltOre>(ItemID.SilverChainmail, ItemID.SilverChainmail);
		ItemEquivalent.AddEquivalent<SilverAltOre>(ItemID.SilverGreaves, ItemID.SilverGreaves);

		ItemEquivalent.AddEquivalent<TungstenAltOre>(ItemID.SapphireStaff, ItemID.EmeraldStaff);
		ItemEquivalent.AddEquivalent<TungstenAltOre>(ItemID.SilverPickaxe, ItemID.TungstenPickaxe);
		ItemEquivalent.AddEquivalent<TungstenAltOre>(ItemID.SilverAxe, ItemID.TungstenAxe);
		ItemEquivalent.AddEquivalent<TungstenAltOre>(ItemID.SilverShortsword, ItemID.TungstenShortsword);
		ItemEquivalent.AddEquivalent<TungstenAltOre>(ItemID.SilverBroadsword, ItemID.TungstenBroadsword);
		ItemEquivalent.AddEquivalent<TungstenAltOre>(ItemID.SilverHelmet, ItemID.TungstenHelmet);
		ItemEquivalent.AddEquivalent<TungstenAltOre>(ItemID.SilverChainmail, ItemID.TungstenChainmail);
		ItemEquivalent.AddEquivalent<TungstenAltOre>(ItemID.SilverGreaves, ItemID.TungstenGreaves);
	}
}
public class GoldOreSlot : VanillaOreSlot {
	public override AltOre FallbackOre => ModContent.GetInstance<GoldAltOre>();
	public override IEnumerable<OreSlot> SortAfter() => [
		ModContent.GetInstance<SilverOreSlot>()
	];
	public override void SetStaticDefaults() {
		ItemEquivalent.AddEquivalent<GoldAltOre>(ItemID.RubyStaff, ItemID.RubyStaff);
		ItemEquivalent.AddEquivalent<GoldAltOre>(ItemID.GoldPickaxe, ItemID.GoldPickaxe);
		ItemEquivalent.AddEquivalent<GoldAltOre>(ItemID.GoldAxe, ItemID.GoldAxe);
		ItemEquivalent.AddEquivalent<GoldAltOre>(ItemID.GoldShortsword, ItemID.GoldShortsword);
		ItemEquivalent.AddEquivalent<GoldAltOre>(ItemID.GoldBroadsword, ItemID.GoldBroadsword);
		ItemEquivalent.AddEquivalent<GoldAltOre>(ItemID.GoldHelmet, ItemID.GoldHelmet);
		ItemEquivalent.AddEquivalent<GoldAltOre>(ItemID.GoldChainmail, ItemID.GoldChainmail);
		ItemEquivalent.AddEquivalent<GoldAltOre>(ItemID.GoldGreaves, ItemID.GoldGreaves);
		ItemEquivalent.AddEquivalent<GoldAltOre>(ItemID.GoldCrown, ItemID.GoldCrown);

		ItemEquivalent.AddEquivalent<PlatinumAltOre>(ItemID.RubyStaff, ItemID.DiamondStaff);
		ItemEquivalent.AddEquivalent<PlatinumAltOre>(ItemID.GoldPickaxe, ItemID.PlatinumPickaxe);
		ItemEquivalent.AddEquivalent<PlatinumAltOre>(ItemID.GoldAxe, ItemID.PlatinumAxe);
		ItemEquivalent.AddEquivalent<PlatinumAltOre>(ItemID.GoldShortsword, ItemID.PlatinumShortsword);
		ItemEquivalent.AddEquivalent<PlatinumAltOre>(ItemID.GoldBroadsword, ItemID.PlatinumBroadsword);
		ItemEquivalent.AddEquivalent<PlatinumAltOre>(ItemID.GoldHelmet, ItemID.PlatinumHelmet);
		ItemEquivalent.AddEquivalent<PlatinumAltOre>(ItemID.GoldChainmail, ItemID.PlatinumChainmail);
		ItemEquivalent.AddEquivalent<PlatinumAltOre>(ItemID.GoldGreaves, ItemID.PlatinumGreaves);
		ItemEquivalent.AddEquivalent<PlatinumAltOre>(ItemID.GoldCrown, ItemID.PlatinumCrown);
	}
}

public class CobaltOreSlot : VanillaOreSlot {
	public override bool Hardmode => true;
	public override AltOre FallbackOre => ModContent.GetInstance<CobaltAltOre>();
	public override IEnumerable<OreSlot> SortAfter() => [
		ModContent.GetInstance<GoldOreSlot>()
	];
	public override void SetStaticDefaults() {
		ItemEquivalent.AddEquivalentBase<CobaltAltOre>(ItemID.CobaltPickaxe);
		ItemEquivalent.AddEquivalentBase<CobaltAltOre>(ItemID.CobaltDrill);
		ItemEquivalent.AddEquivalentBase<CobaltAltOre>(ItemID.CobaltWaraxe);
		ItemEquivalent.AddEquivalentBase<CobaltAltOre>(ItemID.CobaltChainsaw);
		ItemEquivalent.AddEquivalentBase<CobaltAltOre>(ItemID.CobaltSword);
		ItemEquivalent.AddEquivalentBase<CobaltAltOre>(ItemID.CobaltNaginata);
		ItemEquivalent.AddEquivalentBase<CobaltAltOre>(ItemID.CobaltRepeater);
		ItemEquivalent.AddEquivalentBase<CobaltAltOre>(ItemID.CobaltHat);
		ItemEquivalent.AddEquivalentBase<CobaltAltOre>(ItemID.CobaltHelmet);
		ItemEquivalent.AddEquivalentBase<CobaltAltOre>(ItemID.CobaltMask);
		ItemEquivalent.AddEquivalentBase<CobaltAltOre>(ItemID.CobaltBreastplate);
		ItemEquivalent.AddEquivalentBase<CobaltAltOre>(ItemID.CobaltLeggings);

		ItemEquivalent.AddEquivalent<PalladiumAltOre>(ItemID.CobaltPickaxe, ItemID.PalladiumPickaxe);
		ItemEquivalent.AddEquivalent<PalladiumAltOre>(ItemID.CobaltDrill, ItemID.PalladiumDrill);
		ItemEquivalent.AddEquivalent<PalladiumAltOre>(ItemID.CobaltWaraxe, ItemID.PalladiumWaraxe);
		ItemEquivalent.AddEquivalent<PalladiumAltOre>(ItemID.CobaltChainsaw, ItemID.PalladiumChainsaw);
		ItemEquivalent.AddEquivalent<PalladiumAltOre>(ItemID.CobaltSword, ItemID.PalladiumSword);
		ItemEquivalent.AddEquivalent<PalladiumAltOre>(ItemID.CobaltNaginata, ItemID.PalladiumPike);
		ItemEquivalent.AddEquivalent<PalladiumAltOre>(ItemID.CobaltRepeater, ItemID.PalladiumRepeater);
		ItemEquivalent.AddEquivalent<PalladiumAltOre>(ItemID.CobaltHelmet, ItemID.PalladiumMask);
		ItemEquivalent.AddEquivalent<PalladiumAltOre>(ItemID.CobaltMask, ItemID.PalladiumHelmet);
		ItemEquivalent.AddEquivalent<PalladiumAltOre>(ItemID.CobaltHat, ItemID.PalladiumHeadgear);
		ItemEquivalent.AddEquivalent<PalladiumAltOre>(ItemID.CobaltBreastplate, ItemID.PalladiumBreastplate);
		ItemEquivalent.AddEquivalent<PalladiumAltOre>(ItemID.CobaltLeggings, ItemID.PalladiumLeggings);
	}
}
public class MythrilOreSlot : VanillaOreSlot {
	public override bool Hardmode => true;
	public override AltOre FallbackOre => ModContent.GetInstance<MythrilAltOre>();
	public override IEnumerable<OreSlot> SortAfter() => [
		ModContent.GetInstance<CobaltOreSlot>()
	];
	public override void SetStaticDefaults() {
		ItemEquivalent.AddEquivalentBase<MythrilAltOre>(ItemID.MythrilAnvil);
		ItemEquivalent.AddEquivalentBase<MythrilAltOre>(ItemID.MythrilPickaxe);
		ItemEquivalent.AddEquivalentBase<MythrilAltOre>(ItemID.MythrilDrill);
		ItemEquivalent.AddEquivalentBase<MythrilAltOre>(ItemID.MythrilWaraxe);
		ItemEquivalent.AddEquivalentBase<MythrilAltOre>(ItemID.MythrilChainsaw);
		ItemEquivalent.AddEquivalentBase<MythrilAltOre>(ItemID.MythrilSword);
		ItemEquivalent.AddEquivalentBase<MythrilAltOre>(ItemID.MythrilHalberd);
		ItemEquivalent.AddEquivalentBase<MythrilAltOre>(ItemID.MythrilRepeater);
		ItemEquivalent.AddEquivalentBase<MythrilAltOre>(ItemID.MythrilHelmet);
		ItemEquivalent.AddEquivalentBase<MythrilAltOre>(ItemID.MythrilHat);
		ItemEquivalent.AddEquivalentBase<MythrilAltOre>(ItemID.MythrilHood);
		ItemEquivalent.AddEquivalentBase<MythrilAltOre>(ItemID.MythrilChainmail);
		ItemEquivalent.AddEquivalentBase<MythrilAltOre>(ItemID.MythrilGreaves);

		ItemEquivalent.AddEquivalent<OrichalcumAltOre>(ItemID.MythrilAnvil, ItemID.OrichalcumAnvil);
		ItemEquivalent.AddEquivalent<OrichalcumAltOre>(ItemID.MythrilPickaxe, ItemID.OrichalcumPickaxe);
		ItemEquivalent.AddEquivalent<OrichalcumAltOre>(ItemID.MythrilDrill, ItemID.OrichalcumDrill);
		ItemEquivalent.AddEquivalent<OrichalcumAltOre>(ItemID.MythrilWaraxe, ItemID.OrichalcumWaraxe);
		ItemEquivalent.AddEquivalent<OrichalcumAltOre>(ItemID.MythrilChainsaw, ItemID.OrichalcumChainsaw);
		ItemEquivalent.AddEquivalent<OrichalcumAltOre>(ItemID.MythrilSword, ItemID.OrichalcumSword);
		ItemEquivalent.AddEquivalent<OrichalcumAltOre>(ItemID.MythrilHalberd, ItemID.OrichalcumHalberd);
		ItemEquivalent.AddEquivalent<OrichalcumAltOre>(ItemID.MythrilRepeater, ItemID.OrichalcumRepeater);
		ItemEquivalent.AddEquivalent<OrichalcumAltOre>(ItemID.MythrilHelmet, ItemID.OrichalcumMask);
		ItemEquivalent.AddEquivalent<OrichalcumAltOre>(ItemID.MythrilHat, ItemID.OrichalcumHelmet);
		ItemEquivalent.AddEquivalent<OrichalcumAltOre>(ItemID.MythrilHood, ItemID.OrichalcumHeadgear);
		ItemEquivalent.AddEquivalent<OrichalcumAltOre>(ItemID.MythrilChainmail, ItemID.OrichalcumBreastplate);
		ItemEquivalent.AddEquivalent<OrichalcumAltOre>(ItemID.MythrilGreaves, ItemID.OrichalcumLeggings);
	}
}
public class AdamantiteOreSlot : VanillaOreSlot {
	public override bool Hardmode => true;
	public override AltOre FallbackOre => ModContent.GetInstance<AdamantiteAltOre>();
	public override IEnumerable<OreSlot> SortAfter() => [
		ModContent.GetInstance<MythrilOreSlot>()
	];
	public override void SetStaticDefaults() {
		ItemEquivalent.AddEquivalentBase<AdamantiteAltOre>(ItemID.AdamantiteForge);
		ItemEquivalent.AddEquivalentBase<AdamantiteAltOre>(ItemID.AdamantitePickaxe);
		ItemEquivalent.AddEquivalentBase<AdamantiteAltOre>(ItemID.AdamantiteDrill);
		ItemEquivalent.AddEquivalentBase<AdamantiteAltOre>(ItemID.AdamantiteWaraxe);
		ItemEquivalent.AddEquivalentBase<AdamantiteAltOre>(ItemID.AdamantiteChainsaw);
		ItemEquivalent.AddEquivalentBase<AdamantiteAltOre>(ItemID.AdamantiteSword);
		ItemEquivalent.AddEquivalentBase<AdamantiteAltOre>(ItemID.AdamantiteGlaive);
		ItemEquivalent.AddEquivalentBase<AdamantiteAltOre>(ItemID.AdamantiteRepeater);
		ItemEquivalent.AddEquivalentBase<AdamantiteAltOre>(ItemID.AdamantiteHelmet);
		ItemEquivalent.AddEquivalentBase<AdamantiteAltOre>(ItemID.AdamantiteMask);
		ItemEquivalent.AddEquivalentBase<AdamantiteAltOre>(ItemID.AdamantiteHeadgear);
		ItemEquivalent.AddEquivalentBase<AdamantiteAltOre>(ItemID.AdamantiteBreastplate);
		ItemEquivalent.AddEquivalentBase<AdamantiteAltOre>(ItemID.AdamantiteLeggings);

		ItemEquivalent.AddEquivalent<TitaniumAltOre>(ItemID.AdamantiteForge, ItemID.TitaniumForge);
		ItemEquivalent.AddEquivalent<TitaniumAltOre>(ItemID.AdamantitePickaxe, ItemID.TitaniumPickaxe);
		ItemEquivalent.AddEquivalent<TitaniumAltOre>(ItemID.AdamantiteDrill, ItemID.TitaniumDrill);
		ItemEquivalent.AddEquivalent<TitaniumAltOre>(ItemID.AdamantiteWaraxe, ItemID.TitaniumWaraxe);
		ItemEquivalent.AddEquivalent<TitaniumAltOre>(ItemID.AdamantiteChainsaw, ItemID.TitaniumChainsaw);
		ItemEquivalent.AddEquivalent<TitaniumAltOre>(ItemID.AdamantiteSword, ItemID.TitaniumSword);
		ItemEquivalent.AddEquivalent<TitaniumAltOre>(ItemID.AdamantiteGlaive, ItemID.TitaniumTrident);
		ItemEquivalent.AddEquivalent<TitaniumAltOre>(ItemID.AdamantiteRepeater, ItemID.TitaniumRepeater);
		ItemEquivalent.AddEquivalent<TitaniumAltOre>(ItemID.AdamantiteHelmet, ItemID.TitaniumMask);
		ItemEquivalent.AddEquivalent<TitaniumAltOre>(ItemID.AdamantiteMask, ItemID.TitaniumHelmet);
		ItemEquivalent.AddEquivalent<TitaniumAltOre>(ItemID.AdamantiteHeadgear, ItemID.TitaniumHeadgear);
		ItemEquivalent.AddEquivalent<TitaniumAltOre>(ItemID.AdamantiteBreastplate, ItemID.TitaniumBreastplate);
		ItemEquivalent.AddEquivalent<TitaniumAltOre>(ItemID.AdamantiteLeggings, ItemID.TitaniumLeggings);
	}
}