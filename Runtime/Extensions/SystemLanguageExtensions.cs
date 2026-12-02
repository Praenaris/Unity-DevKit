using System.Collections.Generic;
using System.Linq;
using System;
using UnityEngine;


namespace Praenaris.Extensions
{
	public static class SystemLanguageExtensions
	{
		private static readonly Dictionary<SystemLanguage, string> CultureCodes = new() {
			{ SystemLanguage.Afrikaans, "af" },
			{ SystemLanguage.Arabic, "ar" },
			{ SystemLanguage.Basque, "eu" },
			{ SystemLanguage.Belarusian, "be" },
			{ SystemLanguage.Bulgarian, "bg" },
			{ SystemLanguage.Catalan, "ca" },
			{ SystemLanguage.Chinese, "zh" },
			{ SystemLanguage.ChineseSimplified, "zh-Hans" },
			{ SystemLanguage.ChineseTraditional, "zh-Hant" },
			{ SystemLanguage.Czech, "cs" },
			{ SystemLanguage.Danish, "da" },
			{ SystemLanguage.Dutch, "nl" },
			{ SystemLanguage.English, "en" },
			{ SystemLanguage.Estonian, "et" },
			{ SystemLanguage.Faroese, "fo" },
			{ SystemLanguage.Finnish, "fi" },
			{ SystemLanguage.French, "fr" },
			{ SystemLanguage.German, "de" },
			{ SystemLanguage.Greek, "el" },
			{ SystemLanguage.Hebrew, "he" },
			{ SystemLanguage.Hindi, "hi" },
			{ SystemLanguage.Hungarian, "hu" },
			{ SystemLanguage.Icelandic, "is" },
			{ SystemLanguage.Indonesian, "id" },
			{ SystemLanguage.Italian, "it" },
			{ SystemLanguage.Japanese, "ja" },
			{ SystemLanguage.Korean, "ko" },
			{ SystemLanguage.Latvian, "lv" },
			{ SystemLanguage.Lithuanian, "lt" },
			{ SystemLanguage.Norwegian, "no" },
			{ SystemLanguage.Polish, "pl" },
			{ SystemLanguage.Portuguese, "pt" },
			{ SystemLanguage.Romanian, "ro" },
			{ SystemLanguage.Russian, "ru" },
			{ SystemLanguage.SerboCroatian, "hr" },
			{ SystemLanguage.Slovak, "sk" },
			{ SystemLanguage.Slovenian, "sl" },
			{ SystemLanguage.Spanish, "es" },
			{ SystemLanguage.Swedish, "sv" },
			{ SystemLanguage.Thai, "th" },
			{ SystemLanguage.Turkish, "tr" },
			{ SystemLanguage.Ukrainian, "uk" },
			{ SystemLanguage.Vietnamese, "vi" },
		};

		private static readonly (string code, SystemLanguage language)[] ParsingAliases = {
			("bs", SystemLanguage.SerboCroatian),
			("in", SystemLanguage.Indonesian),
			("iw", SystemLanguage.Hebrew),
			("nb", SystemLanguage.Norwegian),
			("nn", SystemLanguage.Norwegian),
			("sh", SystemLanguage.SerboCroatian),
			("sr", SystemLanguage.SerboCroatian),
			("zh-CN", SystemLanguage.ChineseSimplified),
			("zh-HK", SystemLanguage.ChineseTraditional),
			("zh-MO", SystemLanguage.ChineseTraditional),
			("zh-SG", SystemLanguage.ChineseSimplified),
			("zh-TW", SystemLanguage.ChineseTraditional),
		};

		private static readonly Dictionary<string, SystemLanguage> LanguagesByCode = CultureCodes
			.Select(pair => (code: pair.Value, language: pair.Key))
			.Concat(ParsingAliases)
			.ToDictionary(entry => entry.code, entry => entry.language, StringComparer.OrdinalIgnoreCase);


		#region Parsers

			public static string ToLanguageName(this SystemLanguage language) => language.ToString();

			public static string ToCultureCode(this SystemLanguage language) =>
				(CultureCodes.TryGetValue(language, out string code) ? code : null);

			public static SystemLanguage ToSystemLanguageAsLanguageName(this string languageName) =>
				((Enum.TryParse(languageName, out SystemLanguage language) && (language.ToLanguageName() == languageName)) ? language : SystemLanguage.Unknown);

			public static SystemLanguage ToSystemLanguageAsCulturalCode(this string cultureCode) =>
				(cultureCode.TryParseCultureCode(out SystemLanguage language) ? language : SystemLanguage.Unknown);

		#endregion


		#region Privates

			public static bool TryParseCultureCode(this string cultureCode, out SystemLanguage language)
			{
				language = SystemLanguage.Unknown;
				if (string.IsNullOrWhiteSpace(cultureCode)) return false;

				string code = cultureCode.Trim().Replace('_', '-');
				while (!LanguagesByCode.TryGetValue(code, out language)) {
					int lastSubtagIndex = code.LastIndexOf('-');
					if (lastSubtagIndex < 0) {
						language = SystemLanguage.Unknown;
						return false;
					}
					code = code.Substring(0, lastSubtagIndex);
				}
				return true;
			}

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