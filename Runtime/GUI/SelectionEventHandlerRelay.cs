using DragonResonance.Behaviours;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine;


namespace Praenaris.GUI
{
	[RequireComponent(typeof(Selectable))]
	public class SelectionEventHandlerRelay : PossumBehaviour, ISelectHandler, IDeselectHandler
	{
		[SerializeField] private Selectable[] _targets = { };

		private ColorBlock[] _originalColors = null;


		#region Events

			private void OnDisable() => RestoreTargets();

			public void OnSelect(BaseEventData eventData) => HighlightTargets();
			public void OnDeselect(BaseEventData eventData) => RestoreTargets();

		#endregion


		#region Privates

			private void HighlightTargets()
			{
				if (_originalColors != null) return;	// Already highlighted

				_originalColors = new ColorBlock[_targets.Length];
				for (int targetIndex = 0; targetIndex < _targets.Length; targetIndex++) {
					Selectable target = _targets[targetIndex];
					if (target != null) {
						ColorBlock colors = target.colors;
						_originalColors[targetIndex] = colors;
						colors.normalColor = colors.highlightedColor;
						target.colors = colors;
					}
				}
			}

			private void RestoreTargets()
			{
				if (_originalColors == null) return;	// Nothing to restore

				for (int targetIndex = 0; targetIndex < Mathf.Min(_targets.Length, _originalColors.Length); targetIndex++)
					if (_targets[targetIndex] != null)
						_targets[targetIndex].colors = _originalColors[targetIndex];
				_originalColors = null;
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