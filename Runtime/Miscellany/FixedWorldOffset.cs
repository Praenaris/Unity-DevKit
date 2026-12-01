using DragonResonance.Behaviours;
using UnityEngine;


namespace Praenaris.Miscellany
{
	[DisallowMultipleComponent]
	public class FixedWorldOffset : PossumBehaviour
	{
		[SerializeField] private Transform _reference = null;
		[SerializeField] private Vector3 _offset = Vector3.zero;


		#region Events

			private void OnValidate() => base.transform.localPosition = _offset;
			private void Reset() => _reference = GetComponentInParentIfNull(_reference);
			private void OnEnable() => Refresh();
			private void LateUpdate() => Refresh();

		#endregion


		#region Publics

			[ContextMenu(nameof(Refresh))]
			public void Refresh() => this.transform.SetPositionAndRotation((_reference.position + _offset), Quaternion.identity);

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