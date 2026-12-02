using Praenaris.Serializables;
using System.Collections.Generic;


namespace Praenaris.Extensions
{
	public static class SerializableKeyValuePairExtensions
	{
		public static bool ContainsKey<TKey, TValue>(this IEnumerable<SerializableKeyValuePair<TKey, TValue>> pairs,
			TKey key) => pairs.TryGetValue(key, out _);

		public static TValue GetValueOrDefault<TKey, TValue>(this IEnumerable<SerializableKeyValuePair<TKey, TValue>> pairs, TKey key, TValue fallback = default) =>
			(pairs.TryGetValue(key, out TValue value) ? value : fallback);


		public static bool TryGetValue<TKey, TValue>(this IEnumerable<SerializableKeyValuePair<TKey, TValue>> pairs, TKey key, out TValue value)
		{
			foreach ((TKey pairKey, TValue pairValue) in pairs) {
				if (!EqualityComparer<TKey>.Default.Equals(pairKey, key)) continue;
				value = pairValue;
				return true;
			}

			value = default;
			return false;
		}

		public static bool TryGetKey<TKey, TValue>(this IEnumerable<SerializableKeyValuePair<TKey, TValue>> pairs, TValue value, out TKey key)
		{
			foreach ((TKey pairKey, TValue pairValue) in pairs) {
				if (!EqualityComparer<TValue>.Default.Equals(pairValue, value)) continue;
				key = pairKey;
				return true;
			}

			key = default;
			return false;
		}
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