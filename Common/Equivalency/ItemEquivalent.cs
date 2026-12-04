using AltLibrary.Common.AltBiomes;
using AltLibrary.Common.AltOres;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace AltLibrary.Common.Equivalency; 
public class ItemEquivalent {
	static readonly Dictionary<int, Dictionary<IEquivalentKeySlot, EquivalentCollection>> equivalents = [];
	public static int GetEquivalent(int baseType, IEquivalentKey equivalentProvider) {
		if (!equivalents.TryGetValue(baseType, out Dictionary<IEquivalentKeySlot, EquivalentCollection> sets)) return baseType;
		if (!sets.TryGetValue(equivalentProvider.Slot, out EquivalentCollection collection)) return baseType;
		return collection.TryGetValue(equivalentProvider, out int equivalent) ? equivalent : baseType;
	}
	public static void AddEquivalent(int baseType, IEquivalentKey equivalentKey, int equivalentType, bool overrideExisting = false) {
		if (baseType == -1 || equivalentType == -1) return;
		if (equivalents.TryGetValue(equivalentType, out Dictionary<IEquivalentKeySlot, EquivalentCollection> sets)
			&& sets.ContainsKey(equivalentKey.Slot)
		) throw new ArgumentException($"{nameof(equivalentType)} cannot have equivalents of its own", nameof(equivalentType));
		if (!equivalents.TryGetValue(baseType, out sets)) equivalents[baseType] = sets = [];
		equivalents[equivalentType] = sets;
		if (!sets.TryGetValue(equivalentKey.Slot, out EquivalentCollection collection)) sets[equivalentKey.Slot] = collection = new();
		if (!overrideExisting && collection.TryGetValue(equivalentKey, out _)) throw new ArgumentException($"{ItemID.Search.GetName(baseType)}[{equivalentKey}] is already assigned", nameof(equivalentKey));
		collection[equivalentKey] = equivalentType;
	}
	public static void AddEquivalent<TEquivalentKey>(int baseType, int equivalentType, bool overrideExisting = false) where TEquivalentKey : class, IEquivalentKey =>
		AddEquivalent(baseType, ModContent.GetInstance<TEquivalentKey>(), equivalentType, overrideExisting);
	public static void AddEquivalentBase<TEquivalentKey>(int baseType) where TEquivalentKey : class, IEquivalentKey =>
		AddEquivalent(baseType, ModContent.GetInstance<TEquivalentKey>(), baseType);
#if DEBUG
	public static void AddDebugDrops(Item item, ItemLoot itemLoot) {
		if (equivalents.TryGetValue(item.type, out Dictionary<IEquivalentKeySlot, EquivalentCollection> sets)) {
			foreach ((IEquivalentKeySlot slot, EquivalentCollection collection) in sets) {
				DisplayDropCondition condition = new($"For {slot}");
				foreach ((IEquivalentKey key, int equivalent) in collection.backingDictionary) {
					itemLoot.Add(
						new LeadingConditionRule(condition)
						.WithOnSuccess(ItemDropRule.ByCondition(new DisplayDropCondition($"With {key}"), equivalent))
					);
				}
			}
		}
	}
	public class DisplayDropCondition(string text) : IItemDropRuleCondition {
		public bool CanDrop(DropAttemptInfo info) => false;
		public bool CanShowItemDropInUI() => true;
		public string GetConditionDescription() => $"{text}";
	}
#endif
}
public class EquivalentCollection {
	internal EquivalentCollection() { }
	internal readonly Dictionary<IEquivalentKey, int> backingDictionary = [];
	internal int this[IEquivalentKey key] {
		get => backingDictionary[key];
		set => backingDictionary[key] = value;
	}
	internal void Add(IEquivalentKey key, int value) => backingDictionary.Add(key, value);
	public bool TryGetValue(IEquivalentKey key, [MaybeNullWhen(false)] out int value) => backingDictionary.TryGetValue(key, out value);
}
public interface IEquivalentKey {
	public IEquivalentKeySlot Slot { get; }
}
public interface IEquivalentKeySlot;