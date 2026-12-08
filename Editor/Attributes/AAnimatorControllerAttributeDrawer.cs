#if UNITY_EDITOR


using Praenaris.Editor.Extensions;
using System;
using UnityEditor.Animations;
using UnityEditor;
using UnityEngine;


namespace Praenaris.Editor.Attributes
{
	public abstract class AAnimatorControllerAttributeDrawer : ADropdownArrayAttributeDrawer
	{
		#region Publics

			public static AnimatorController GetController(SerializedProperty property, string animatorFieldName)
			{
				SerializedProperty animatorProperty = property.FindSiblingProperty(animatorFieldName);
				if ((animatorProperty == null) || (animatorProperty.objectReferenceValue is not Animator animator)) return null;

				return GetController(animator.runtimeAnimatorController);
			}

		#endregion


		#region Inheritables

			protected override string[] GetItems(SerializedProperty property)
			{
				AnimatorController controller = GetController(property, this.AnimatorFieldName);
				return ((controller == null) ? Array.Empty<string>() : GetItems(controller));
			}

			protected abstract string[] GetItems(AnimatorController controller);

		#endregion


		#region Privates

			private static AnimatorController GetController(RuntimeAnimatorController runtimeController) => runtimeController switch {
				AnimatorOverrideController overrideController => GetController(overrideController.runtimeAnimatorController),
				AnimatorController controller => controller,
				_ => null,
			};

		#endregion


		#region Properties

			protected abstract string AnimatorFieldName { get; }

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