#if UNITY_EDITOR


using Praenaris.Attributes;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.Animations;
using UnityEditor;


namespace Praenaris.Editor.Attributes
{
	[CustomPropertyDrawer(typeof(AnimatorStateAttribute))]
	public class AnimatorStateAttributeDrawer : AAnimatorControllerAttributeDrawer
	{
		#region Inheritables

			protected override string[] GetItems(AnimatorController controller) => controller.layers
				.SelectMany(layer => GetStates(layer.stateMachine))
				.Select(state => state.name)
				.Distinct()
				.Prepend(string.Empty)
				.ToArray();

		#endregion


		#region Privates

			private static IEnumerable<AnimatorState> GetStates(AnimatorStateMachine stateMachine) => stateMachine.states
				.Select(childState => childState.state)
				.Concat(stateMachine.stateMachines.SelectMany(childStateMachine => GetStates(childStateMachine.stateMachine)));

		#endregion


		#region Properties

			protected override string AnimatorFieldName => ((AnimatorStateAttribute)base.attribute).AnimatorFieldName;

		#endregion
	}
}


#endif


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