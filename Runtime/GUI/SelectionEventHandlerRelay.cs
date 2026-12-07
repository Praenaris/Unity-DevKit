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


		#region Events

			public void OnSelect(BaseEventData eventData) => Relay(ExecuteEvents.pointerEnterHandler);
			public void OnDeselect(BaseEventData eventData) => Relay(ExecuteEvents.pointerExitHandler);

		#endregion


		#region Privates

			private void Relay<T>(ExecuteEvents.EventFunction<T> handler) where T : IEventSystemHandler
			{
				PointerEventData pointerEventData = new(EventSystem.current);
				foreach (Selectable target in _targets)
					if (target != null)
						ExecuteEvents.Execute(target.gameObject, pointerEventData, handler);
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