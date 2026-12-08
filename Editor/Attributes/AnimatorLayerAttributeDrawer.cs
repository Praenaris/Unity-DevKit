#if UNITY_EDITOR


using DragonResonance.Extensions;
using Praenaris.Attributes;
using System.Linq;
using UnityEditor.Animations;
using UnityEditor;
using UnityEngine;


namespace Praenaris.Editor.Attributes
{
	[CustomPropertyDrawer(typeof(AnimatorLayerAttribute))]
	public class AnimatorLayerAttributeDrawer : PropertyDrawer
	{
		#region Events

			public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
			{
				if (property.propertyType != SerializedPropertyType.Integer) {
					EditorGUI.HelpBox(position, $"{nameof(AnimatorLayerAttribute)} works just on ints.", MessageType.Error);
					return;
				}

				AnimatorController controller = AAnimatorControllerAttributeDrawer.GetController(property, ((AnimatorLayerAttribute)base.attribute).AnimatorFieldName);
				label = new GUIContent(EditorGUI.BeginProperty(position, label, property));	// Better copy it as the given label is shared with other fields
				{
					if (controller == null)
						property.intValue = EditorGUI.IntField(position, label, property.intValue);
					else {
						AnimatorControllerLayer[] layers = controller.layers;
						int currentIndex = property.intValue;
						bool isValid = (currentIndex.IsPositiveOrZero() && (currentIndex < layers.Length));
						GUIContent[] options = layers.Select((layer, layerIndex) => new GUIContent($"{layerIndex}: {layer.name}")).ToArray();
						if (!isValid) {
							label.image = EditorGUIUtility.IconContent("console.warnicon.sml").image;
							label.tooltip = "Not one of the layers.";
							options = options.Prepend(new GUIContent($"{currentIndex}")).ToArray();
						}

						EditorGUI.BeginChangeCheck();
						int selectedIndex = EditorGUI.Popup(position, label, (isValid ? currentIndex : 0), options);
						if (EditorGUI.EndChangeCheck())
							property.intValue = (isValid ? selectedIndex : (selectedIndex - 1)).LowerClamp(0);
					}
				}
				EditorGUI.EndProperty();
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