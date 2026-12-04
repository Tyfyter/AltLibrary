using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terraria.ID;

namespace AltLibrary.Common.Equivalency; 
public class ItemEquivalent {
	static readonly Dictionary<int, Dictionary<IEquivalentKeySlot, EquivalentCollection>> equivalents = [];
	public static int GetEquivalent(int baseType, IEquivalentKey equivalentProvider) {
		if (!equivalents.TryGetValue(baseType, out Dictionary<IEquivalentKeySlot, EquivalentCollection> sets)) return baseType;
		if (!sets.TryGetValue(equivalentProvider.Slot, out EquivalentCollection collection)) return baseType;
		return collection.TryGetValue(equivalentProvider, out int equivalent) ? equivalent : baseType;
	}
	public static void AddEquivalent(int baseType, IEquivalentKey equivalentKey, int equivalentType, bool overrideExisting = false) {
		if (equivalents.TryGetValue(equivalentType, out Dictionary<IEquivalentKeySlot, EquivalentCollection> sets)
			&& sets.ContainsKey(equivalentKey.Slot)
		) throw new ArgumentException($"{nameof(equivalentType)} cannot have equivalents of its own", nameof(equivalentType));
		if (!equivalents.TryGetValue(baseType, out sets)) equivalents[baseType] = sets = [];
		if (!sets.TryGetValue(equivalentKey.Slot, out EquivalentCollection collection)) sets[equivalentKey.Slot] = collection = new();
		if (!overrideExisting && collection.TryGetValue(equivalentKey, out _)) throw new ArgumentException($"{ItemID.Search.GetName(baseType)}[{equivalentKey}] is already assigned", nameof(equivalentKey));
		collection[equivalentKey] = equivalentType;
	}
}
public class EquivalentCollection {
	internal EquivalentCollection() { }
	readonly Dictionary<IEquivalentKey, int> backingDictionary = [];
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