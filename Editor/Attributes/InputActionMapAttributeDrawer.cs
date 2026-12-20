#if (UNITY_EDITOR && ENABLE_INPUT_SYSTEM)


using Praenaris.Attributes;
using Praenaris.Editor.Extensions;
using System.Linq;
using System;
using UnityEditor;
using UnityEngine.InputSystem;


namespace Praenaris.Editor.Attributes
{
	[CustomPropertyDrawer(typeof(InputActionMapAttribute))]
	public class InputActionMapAttributeDrawer : ADropdownArrayAttributeDrawer
	{
		#region Inheritables

			protected override string[] GetItems(SerializedProperty property)
			{
				InputActionAsset actions = GetActions(property);
				return ((actions == null) ? Array.Empty<string>() : actions.actionMaps.Select(map => map.name).Prepend(string.Empty).ToArray());
			}

		#endregion


		#region Privates

			private InputActionAsset GetActions(SerializedProperty property)
			{
				string actionsFieldName = ((InputActionMapAttribute)base.attribute).ActionsFieldName;
				if (string.IsNullOrEmpty(actionsFieldName)) return InputSystem.actions;

				SerializedProperty actionsProperty = property.FindSiblingProperty(actionsFieldName);
				return (((actionsProperty != null) && (actionsProperty.objectReferenceValue is InputActionAsset actions)) ?
					actions :
					InputSystem.actions);
			}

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