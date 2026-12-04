using AltLibrary.Core;
using Microsoft.Xna.Framework;
using Terraria.Localization;
using Terraria.ModLoader;

namespace AltLibrary.Common.AltBiomes {
	internal sealed class RandomOptionBiome : AltBiome {
		public override string Name => name;
		public override Color NameColor => Color.White;
		private readonly string name;
		public override BiomeSlot BiomeSlot => _biomeSlot;
		readonly BiomeSlot _biomeSlot;
		public override LocalizedText DisplayName => Language.GetOrRegister($"Mods.AltLibrary.AltBiomes.RandomOptionBiome.DisplayName").WithFormatArgs(_biomeSlot.DisplayName);
		public override LocalizedText Description => Language.GetOrRegister($"Mods.AltLibrary.AltBiomes.RandomOptionBiome.Description").WithFormatArgs(_biomeSlot.DisplayName);
		public RandomOptionBiome(string name, BiomeSlot biomeSlot) : base() {
			ALReflection.ModType_Mod.SetValue(this, AltLibrary.Instance);
			this.name = name;
			_biomeSlot = biomeSlot;
		}
		public override string IconSmall => "Terraria/Images/UI/WorldCreation/IconEvilRandom";
		public override bool IsLoadingEnabled(Mod mod) => false;
		public override string ToString() => $"Random {BiomeSlot}";
	}
}
