using DragonResonance.Extensions;
using DragonResonance.Logging;
using System.Collections.Generic;
using System.Linq;
using UnityRandom = UnityEngine.Random;


namespace Praenaris.Mathematics.Randomizers
{
	public class WeightedRandom<T>
	{
		private readonly Dictionary<T, float> _items = new();
		private float _cachedTotalWeight = 0f;
		private T _latestResult = default;
		private bool _hasLatestResult = false;


		#region Constructors

			public WeightedRandom() { }
			public WeightedRandom(T item, float weight) => Add(item, weight);
			public WeightedRandom(KeyValuePair<T, float> itemPair) => Add(itemPair);
			public WeightedRandom(IEnumerable<KeyValuePair<T, float>> itemPairs) => Add(itemPairs);

		#endregion


		#region Publics

			public WeightedRandom<T> Add(IEnumerable<KeyValuePair<T, float>> itemPairs)
			{
				foreach (KeyValuePair<T, float> itemPair in itemPairs)
					Add(itemPair);
				return this;
			}

			public WeightedRandom<T> Add(KeyValuePair<T, float> itemPair)
			{
				return Add(itemPair.Key, itemPair.Value);
			}

			public WeightedRandom<T> Add(T item, float weight)
			{
				_items.AddOrSet(item, weight.ClampLowerZero());
				RecomputeTotalWeight();
				return this;
			}


			public WeightedRandom<T> Remove(IEnumerable<T> items)
			{
				foreach (T item in items)
					Remove(item);
				return this;
			}

			public WeightedRandom<T> Remove(T item)
			{
				_items.Remove(item);
				RecomputeTotalWeight();
				return this;
			}


			public WeightedRandom<T> Clear()
			{
				_items.Clear();
				_latestResult = default;
				_hasLatestResult = false;
				RecomputeTotalWeight();
				return this;
			}


			public T Next(bool unrepeated = false)
			{
				bool isExcludingLatest = (unrepeated && _hasLatestResult && this.WeightedItems.Count().IsPositive());
				float excludedWeight = ((isExcludingLatest && _items.TryGetValue(_latestResult, out float lastWeight)) ? lastWeight : 0f);
				float roll = (UnityRandom.value * (_cachedTotalWeight - excludedWeight));
				float cumulativeWeight = 0f;
				T latestWeightedItem = default;

				if (_cachedTotalWeight > 0f) {
					foreach (KeyValuePair<T, float> itemPair in _items) {
						if (itemPair.Value <= 0f) continue;
						if (isExcludingLatest && EqualityComparer<T>.Default.Equals(itemPair.Key, _latestResult)) continue;
						cumulativeWeight += itemPair.Value;
						latestWeightedItem = itemPair.Key;
						if (roll < cumulativeWeight)
							break;
					}
					_latestResult = latestWeightedItem;
					_hasLatestResult = true;
				}
				else {
					Log.Warning($"No item has any weight, returning the default");
				}
				return latestWeightedItem;
			}

		#endregion


		#region Privates

			private void RecomputeTotalWeight() => _cachedTotalWeight = _items.Values.Sum();

		#endregion


		#region Properties

			public IEnumerable<KeyValuePair<T, float>> WeightedItems => _items.Where(itemPair => (itemPair.Value > 0f));

		#endregion
	}
}


/*                                                                                                                */
/*       `7MM"""Mq.`7MM"""Mq.       db     `7MM"""YMM  `7MN.   `7MF'     db     `7MM"""Mq. `7MMF' .M"""bgd        */
/*         MM   `MM. MM   `MM.     ;MM:      MM    `7    MMN.    M      ;MM:      MM   `MM.  MM  ,MI    "Y        */
/*         MM   ,M9  MM   ,M9     ,V^MM.     MM   d      M YMb   M     ,V^MM.     MM   ,M9   MM  `MMb.            */
/*         MMmmdM9   MMmmdM9     ,M  `MM     MMmmMM      M  `MN. M    ,M  `MM     MMmmdM9    MM    `YMMNq.        */
/*         MM        MM  YM.     AbmmmqMA    MM   Y  ,   M   `MM.M    AbmmmqMA    MM  YM.    MM  .     `MM        */
/*         MM        MM   `Mb.  A'     VML   MM     ,M   M     YMM   A'     VML   MM   `Mb.  MM  Mb     dM        */
/*       .JMML.    .JMML. .JMM.AMA.   .AMMA.JMMmmmmMMM .JML.    YM .AMA.   .AMMA.JMML. .JMM.JMML.P"Ybmmd"         */
/*                                                                                                                */
/*                 Licensed under the Apache License, Version 2.0.  See LICENSE.md for more info.                 */
/*                                     Copyright © 2026. All rights reserved.                                     */
/*                                                                                                                */