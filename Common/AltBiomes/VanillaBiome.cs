using AltLibrary.Core;
using AltLibrary.Core.Baking;
using AltLibrary.Core.Generation;
using Microsoft.CodeAnalysis.FlowAnalysis;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Events;
using Terraria.GameContent.Personalities;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.UI;

namespace AltLibrary.Common.AltBiomes {
	public abstract class VanillaBiome : AltBiome {
		public override string IconSmall => "Terraria/Images/UI/WorldCreation/IconEvilRandom";
		public override string Name => name;
		public override Color NameColor => nameColor;

		private readonly string name;
		private readonly Color nameColor;
		readonly AltMaterialContext materialContext = new();
		public override AltMaterialContext MaterialContext => materialContext;

		internal static readonly EvilBiomeGenerationPass corruptPass = new CorruptionEvilBiomeGenerationPass();
		internal static readonly EvilBiomeGenerationPass crimsonPass = new CrimsonEvilBiomeGenerationPass();
		readonly IShoppingBiome biome;
		public sealed override IShoppingBiome Biome => biome;
		public override bool Selectable => BiomeSlot is not FallbackBiomeSlot;
		public override int ConversionType => base.ConversionType;
		protected override bool ManuallyDefinedConversionType => true;
#pragma warning disable CS0618 // Type or member is obsolete
		readonly BiomeType biomeType;
		protected internal VanillaBiome(string name, BiomeType biome, Color nameColor, bool? fix = null, IShoppingBiome shoppingBiome = null, int conversionID = -1) {
			ALReflection.ModType_Mod.SetValue(this, AltLibrary.Instance);
			this.name = name;
			biomeType = biome;
			this.nameColor = nameColor;
			FleshDoorTile = TileID.ClosedDoor;
			FleshChairTile = TileID.Chairs;
			FleshTableTile = TileID.Tables;
			FleshChestTile = TileID.Containers;
			this.biome = shoppingBiome;
#pragma warning disable CS0618 // Type or member is obsolete
			BiomeConversionType = conversionID;
		}
		public sealed override void SetStaticDefaults() {
			if (biomeType != BiomeType.New) BiomeType = biomeType;
			OnSetStaticDefaults();
		}
		public virtual void OnSetStaticDefaults() {

		}
	}
	public class CorruptionAltBiome : VanillaBiome {
		public override EvilBiomeGenerationPass GetEvilBiomeGenerationPass() => corruptPass;
		public override LocalizedText DryadTextDescriptor => Language.GetText("Mods.AltLibrary.DryadSpecialText.WorldStatusCorrupt");
		public override LocalizedText WorldEvilStone => Language.GetText("Misc.Ebonstone");
		public CorruptionAltBiome() : base("CorruptBiome", BiomeType.Evil, Color.MediumPurple, false, new CorruptionBiome(), BiomeConversionID.Corruption) { }
		public override string OuterTexture => "Terraria/Images/UI/WorldGen/Outer_Corrupt";
		public override string IconSmall => "Terraria/Images/UI/WorldCreation/IconEvilCorruption";
		public override string WorldIcon => "AltLibrary/Assets/WorldIcons/Corruption/";
		public override Color NameColor => Color.MediumPurple;
		public override Color OuterColor => new(95, 242, 86);
		public override void OnSetStaticDefaults() {
			BiomeOreItem = ItemID.DemoniteOre;
			BiomeOre = TileID.Demonite;
			SeedType = ItemID.CorruptSeeds;
			ArrowType = ItemID.UnholyArrow;

			BiomeChestItem = ItemID.ScourgeoftheCorruptor;
			BiomeChestTile = TileID.Containers;
			BiomeChestTileStyle = 24;

			AddMultiTileConversion(new(TileID.Pots, 48..56), new(TileID.Pots, 0..11));

			BiomeFlesh = TileID.LesionBlock;
			BiomeFleshWall = WallID.LesionBlock;

			FleshDoorTileStyle = 38;
			FleshChairTileStyle = 38;
			FleshTableTileStyle = 2;
			FleshChestTile = TileID.Containers2;
			FleshChestTileStyle = 3;
			FleshCraftingStationItem = ItemID.LesionStation;

			MimicType = NPCID.BigMimicCorruption;

			MaterialContext.SetCombinationSword(ItemID.NightsEdge);
			MaterialContext.SetEvilBar(ItemID.DemoniteBar);
			MaterialContext.SetEvilBossDrop(ItemID.ShadowScale);
			MaterialContext.SetEvilHerb(ItemID.Deathweed);
			MaterialContext.SetEvilOre(ItemID.DemoniteOre);
			MaterialContext.SetEvilSword(ItemID.LightsBane);
			MaterialContext.SetVileComponent(ItemID.CursedFlame);
			MaterialContext.SetVileInnard(ItemID.RottenChunk);
			MaterialContext.SetTrueCombinationSword(ItemID.TrueNightsEdge);
		}
		public class CorruptionFishingPool : FishingLootPool<CorruptionAltBiome> {
			public override void SetStaticDefaults() {
				AddCrates(ItemID.CorruptFishingCrate, ItemID.CorruptFishingCrateHard);
				Legendary.Add(new SequentialCatches(
					FishingCatch.Item(ItemID.ScalyTruffle, (player, attempt) => Main.hardMode && player.ZoneSnow && attempt.heightLevel == 3 && !Main.rand.NextBool(3)),
					FishingCatch.Item(ItemID.Toxikarp, (player, attempt) => Main.hardMode && Main.rand.NextBool(2))
				));
				Rare.Add(FishingCatch.Item(ItemID.PurpleClubberfish));
				AddQuestFish(ItemID.Cursedfish);
				AddQuestFish(ItemID.InfectedScabbardfish);
				AddQuestFish(ItemID.EaterofPlankton);
				Uncommon.Add(FishingCatch.Item(ItemID.Ebonkoi));
			}
		}
	}
	public class CrimsonAltBiome : VanillaBiome {
		public override EvilBiomeGenerationPass GetEvilBiomeGenerationPass() => crimsonPass;
		public override LocalizedText DryadTextDescriptor => Language.GetText("Mods.AltLibrary.DryadSpecialText.WorldStatusCrimson");
		public override LocalizedText WorldEvilStone => Language.GetText("Misc.Crimstone");
		public CrimsonAltBiome() : base("CrimsonBiome", BiomeType.Evil, Color.IndianRed, true, new CrimsonBiome(), BiomeConversionID.Crimson) { }
		public override string OuterTexture => "Terraria/Images/UI/WorldGen/Outer_Crimson";
		public override string IconSmall => "Terraria/Images/UI/WorldCreation/IconEvilCrimson";
		public override string WorldIcon => "AltLibrary/Assets/WorldIcons/Crimson/";
		public override Color NameColor => Color.IndianRed;
		public override Color OuterColor => new(255, 237, 131);
		public override void OnSetStaticDefaults() {
			BiomeOreItem = ItemID.CrimtaneOre;
			BiomeOre = TileID.Crimtane;
			SeedType = ItemID.CrimsonSeeds;

			BiomeChestItem = ItemID.VampireKnives;
			BiomeChestTile = TileID.Containers;
			BiomeChestTileStyle = 25;

			AddMultiTileConversion(new(TileID.Pots, 66..74), new(TileID.Pots, 0..11));

			BiomeFlesh = TileID.FleshBlock;
			BiomeFleshWall = WallID.Flesh;

			FleshDoorTileStyle = 5;
			FleshChairTileStyle = 8;
			FleshTableTile = TileID.Tables2;
			FleshTableTileStyle = 5;
			FleshChestTileStyle = 43;
			FleshCraftingStationItem = ItemID.FleshCloningVaat;

			MimicType = NPCID.BigMimicCrimson;

			MaterialContext.SetEvilBar(ItemID.CrimtaneBar);
			MaterialContext.SetEvilBossDrop(ItemID.TissueSample);
			MaterialContext.SetEvilOre(ItemID.CrimtaneOre);
			MaterialContext.SetEvilSword(ItemID.BloodButcherer);
			MaterialContext.SetVileComponent(ItemID.Ichor);
			MaterialContext.SetVileInnard(ItemID.Vertebrae);
		}
		public class CrimsonFishingPool : FishingLootPool<CrimsonAltBiome> {
			public override void SetStaticDefaults() {
				AddCrates(ItemID.CrimsonFishingCrate, ItemID.CrimsonFishingCrateHard);
				Legendary.Add(new SequentialCatches(
					FishingCatch.Item(ItemID.ScalyTruffle, (player, attempt) => Main.hardMode && player.ZoneSnow && attempt.heightLevel == 3 && !Main.rand.NextBool(3)),
					FishingCatch.Item(ItemID.Bladetongue, (player, attempt) => Main.hardMode && Main.rand.NextBool(2))
				));
				AddQuestFish(ItemID.BloodyManowar);
				AddQuestFish(ItemID.Ichorfish);
				Uncommon.Add(FishingCatch.Item(ItemID.Hemopiranha));
				Common.Add(FishingCatch.Item(ItemID.CrimsonTigerfish));
			}
		}
	}
	public class HallowAltBiome : VanillaBiome {
		public override LocalizedText DryadTextDescriptor => Language.GetText("Mods.AltLibrary.DryadSpecialText.WorldStatusHallow");
		public override string WorldIcon => "AltLibrary/Assets/WorldIcons/Hallow/";
		public HallowAltBiome() : base("HallowBiome", BiomeType.Hallow, Color.HotPink, shoppingBiome: new HallowBiome(), conversionID: BiomeConversionID.Hallow) { }
		public override void OnSetStaticDefaults() {
			BiomeChestItem = ItemID.RainbowGun;
			BiomeChestTile = TileID.Containers;
			BiomeChestTileStyle = 26;

			MimicType = NPCID.BigMimicHallow;

			MaterialContext.SetLightBar(ItemID.HallowedBar)
			.SetLightSword(ItemID.Excalibur)
			.SetTrueLightSword(ItemID.TrueExcalibur)
			.SetLightResidue(ItemID.PixieDust)
			.SetLightInnard(ItemID.UnicornHorn)
			.SetLightComponent(ItemID.CrystalShard);
		}
		public class HallowFishingPool : FishingLootPool<HallowAltBiome> {
			public override void SetStaticDefaults() {
				AddCrates(ItemID.CrimsonFishingCrate, ItemID.CrimsonFishingCrateHard);
				Legendary.Add(new SequentialCatches(
					FishingCatch.Item(ItemID.ScalyTruffle, (player, attempt) => Main.hardMode && player.ZoneSnow && attempt.heightLevel == 3 && !Main.rand.NextBool(3)),
					FishingCatch.Item(ItemID.CrystalSerpent, (player, attempt) => Main.hardMode && Main.rand.NextBool(2)),
					FishingCatch.Item(ItemID.LadyOfTheLake, (player, attempt) => Main.hardMode && !Main.rand.NextBool(3))
				));
				VeryRare.Add(FishingCatch.Item(ItemID.ChaosFish, (_, attempt) => attempt.heightLevel > 1));
				Rare.Add(FishingCatch.Item(ItemID.Prismite, (_, attempt) => {
					if (!attempt.uncommon) return true;
					switch (attempt.questFish) {
						case ItemID.MirageFish:
						return attempt.heightLevel <= 1;
						case ItemID.Pixiefish:
						return attempt.heightLevel >= 2;
						default:
						return true;
					}
				}));
				AddQuestFish(ItemID.UnicornFish);
				AddQuestFish(ItemID.MirageFish, (_, attempt) => attempt.heightLevel > 1);
				AddQuestFish(ItemID.Pixiefish, (_, attempt) => attempt.heightLevel < 2);
				Uncommon.Add(FishingCatch.Item(ItemID.PrincessFish));
			}
		}
	}
	public class JungleAltBiome : VanillaBiome {
		public JungleAltBiome() : base("JungleBiome", BiomeType.Jungle, new(107, 182, 0), shoppingBiome: new JungleBiome()) { }
		public override void OnSetStaticDefaults() {
			BiomeChestItem = ItemID.PiranhaGun;
			BiomeChestTile = TileID.Containers;
			BiomeChestTileStyle = 23;
		}
	}
	public class UnderworldAltBiome : VanillaBiome {
		public UnderworldAltBiome() : base("UnderworldBiome", BiomeType.Hell, Color.OrangeRed) { }
		public override Color LowerColor => new(87, 168, 194);
		public override string LowerTexture => "Terraria/Images/UI/WorldGen/Outer_Lower";
	}
	public class DeconvertAltBiome : VanillaBiome {
		public DeconvertAltBiome() : base("Deconvert", BiomeType.None, Color.Green, conversionID: BiomeConversionID.Purity) { }
	}
	public class MushroomAltBiome : VanillaBiome {
		public MushroomAltBiome() : base("Mushroom", BiomeType.None, Color.Blue, shoppingBiome: new MushroomBiome(), conversionID: BiomeConversionID.GlowingMushroom) { }
	}
	#region 1.4.4 solutions
	public class DesertAltBiome : VanillaBiome {
		public override BiomeSlot BiomeSlot => ModContent.GetInstance<DesertBiomeSlot>();
		public DesertAltBiome() : base("DesertBiome", BiomeType.New, Color.SandyBrown, shoppingBiome: new DesertBiome(), conversionID: BiomeConversionID.Sand) { }
		public override void OnSetStaticDefaults() {
			NoDeconversion = true;
			BiomeChestItem = ItemID.StormTigerStaff;
			BiomeChestTile = TileID.Containers2;
			BiomeChestTileStyle = 13;
		}
	}
	public class SnowAltBiome : VanillaBiome {
		public override BiomeSlot BiomeSlot => ModContent.GetInstance<IceBiomeSlot>();
		public SnowAltBiome() : base("SnowBiome", BiomeType.New, Color.White, shoppingBiome: new SnowBiome(), conversionID: BiomeConversionID.Snow) { }
		public override void OnSetStaticDefaults() {
			NoDeconversion = true;
			BiomeChestItem = ItemID.StaffoftheFrostHydra;
			BiomeChestTile = TileID.Containers;
			BiomeChestTileStyle = 27;
		}
	}
	public class ForestAltBiome : VanillaBiome {
		public ForestAltBiome() : base("ForestBiome", BiomeType.None, Color.Brown, shoppingBiome: new ForestBiome(), conversionID: BiomeConversionID.Dirt) { }
		public override void OnSetStaticDefaults() => NoDeconversion = true;
	}
	#endregion
	[Autoload(false)]
	public class UnloadedAltBiome : AltBiome {
		public override string IconSmall => "Terraria/Images/UI/Bestiary/Icon_Tags_Shadow";
		public override string Name => name;
		public override Color NameColor => nameColor;

		private readonly string name;
		private readonly Color nameColor;
		readonly AltMaterialContext materialContext = new();
		public override AltMaterialContext MaterialContext => materialContext;
		public UnloadedAltBiome(string name, BiomeType biome) {
			ALReflection.ModType_Mod.SetValue(this, AltLibrary.Instance);
			FullNameOverride = name;
			this.name = name.Split('/')[^1];
			BiomeType = biome;
			Type = -1;
			nameColor = Color.Magenta;
		}
	}
	[Autoload(false)]
	public class UnloadedNewAltBiome : AltBiome {
		public override string IconSmall => "Terraria/Images/UI/Bestiary/Icon_Tags_Shadow";
		public override string Name => name;
		public override Color NameColor => nameColor;

		private readonly string name;
		private readonly Color nameColor;
		readonly AltMaterialContext materialContext = new();
		public override AltMaterialContext MaterialContext => materialContext;
		public override BiomeSlot BiomeSlot => biomeSlot;
		readonly BiomeSlot biomeSlot;
		public UnloadedNewAltBiome(BiomeSlot biomeSlot, string name) {
			ALReflection.ModType_Mod.SetValue(this, AltLibrary.Instance);
			FullNameOverride = name;
			this.name = name.Split('/')[^1];
			this.biomeSlot = biomeSlot;
			Type = -1;
			nameColor = Color.Magenta;
		}
	}
#if DEBUG
	public class DebugHallowAltBiome : AltBiome {
		public override void SetStaticDefaults() {
			BiomeType = BiomeType.Hallow;
			MechDropItemType = ItemID.Beenade;
			HammerType = ItemID.BeeGreaves;

			AddTileConversion(TileID.Hive, TileID.Stone, false, true, false);
			AddTileConversion(TileID.Hive, TileID.Grass, false, true, false);
			AddTileConversion(TileID.Hive, TileID.Dirt, false, true, false);
			AddTileConversion(TileID.Hive, TileID.Sand, false, true, false);
			AddTileConversion(TileID.Hive, TileID.Sandstone, false, true, false);
			AddTileConversion(TileID.Hive, TileID.HardenedSand, false, true, false);
		}
	}
	public class DebugJungleAltBiome : AltBiome {
		public override void SetStaticDefaults() {
			BiomeType = BiomeType.Jungle;
		}
	}
	public class DebugHellAltBiome : AltBiome {
		public override void SetStaticDefaults() {
			BiomeType = BiomeType.Hell;
		}
	}
	public class DebugDesertAltBiome : AltBiome {
		public override BiomeSlot BiomeSlot => ModContent.GetInstance<DesertBiomeSlot>();
		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			BiomeChestItem = ItemID.PiranhaGun;
			BiomeChestTile = TileID.Containers;
			BiomeChestTileStyle = 3;
		}
	}
	public class DebugIceAltBiome : AltBiome {
		public override BiomeSlot BiomeSlot => ModContent.GetInstance<IceBiomeSlot>();
		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			BiomeChestItem = ItemID.PiranhaGun;
			BiomeChestTile = TileID.Containers;
			BiomeChestTileStyle = 11;
		}
	}
#endif
}
