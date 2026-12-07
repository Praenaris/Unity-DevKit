#if UNITY_EDITOR


using DragonResonance.Behaviours;
using DragonResonance.Logging;
using System.Linq;
using System.Reflection;
using System;
using UnityEditor.UIElements;
using UnityEditor;
using UnityEngine.UIElements;
using UnityEngine;


namespace Praenaris.Editor.Behaviours
{
	#if UNITY_NGO
	[CanEditMultipleObjects]
	[CustomEditor(typeof(OpossumBehaviour), true)]
	public class OpossumBehaviourEditor : PossumBehaviourEditor { }	// Replaces Netcode's NetworkBehaviourEditor for these
	#endif

	/// <summary>Draws the Script field and the log mask on a single line over a subtle separator, then every other field as usual. Derived editors overriding <see cref="OnInspectorGUI"/> get the same header through <c>base.OnInspectorGUI()</c>.</summary>
	[CanEditMultipleObjects]
	[CustomEditor(typeof(PossumBehaviour), true)]
	public class PossumBehaviourEditor : UnityEditor.Editor
	{
		private const string ScriptPropertyName = "m_Script";
		private const string LogMaskPropertyName = "_logMask";
		private const float LogMaskWidth = 110f;
		private const float HeaderSpacing = 4f;
		private const float SeparatorThickness = 1f;
		private const float SeparatorMargin = 3f;

		private static readonly GUIContent LogMaskContent = new(string.Empty);
		private static readonly Color SeparatorColor = new(0.5f, 0.5f, 0.5f, 0.25f);
		private static readonly int AllLogLevels = Enum.GetValues(typeof(ELogLevel)).Cast<int>().Aggregate(0, (mask, level) => (mask | level));	// Stored instead of Everything's -1
		private static readonly string[] HeaderPropertyNames = { ScriptPropertyName, LogMaskPropertyName };


		#region Events

			public override VisualElement CreateInspectorGUI()
			{
				if (this.IsInspectorGUIOverridden) return null;	// A derived IMGUI editor, which draws the header through base.OnInspectorGUI()

				VisualElement root = new();
				VisualElement header = new() { style = { flexDirection = FlexDirection.Row } };
				PropertyField scriptField = new(base.serializedObject.FindProperty(ScriptPropertyName)) { style = { flexGrow = 1f } };
				scriptField.SetEnabled(false);
				header.Add(scriptField);

				SerializedProperty logMaskProperty = base.serializedObject.FindProperty(LogMaskPropertyName);
				if (logMaskProperty != null)
					header.Add(CreateLogMaskField(logMaskProperty));
				root.Add(header);
				root.Add(new VisualElement() { style = { height = SeparatorThickness, marginTop = SeparatorMargin, marginBottom = SeparatorMargin, backgroundColor = SeparatorColor } });

				SerializedProperty iterator = base.serializedObject.GetIterator();
				for (bool enterChildren = true; iterator.NextVisible(enterChildren); enterChildren = false)
					if (!HeaderPropertyNames.Contains(iterator.propertyPath))
						root.Add(new PropertyField(iterator.Copy()));
				return root;
			}

			public override void OnInspectorGUI()
			{
				base.serializedObject.Update();
				DrawHeaderGUI();
				DrawPropertiesExcluding(base.serializedObject, HeaderPropertyNames);
				base.serializedObject.ApplyModifiedProperties();
			}

		#endregion


		#region Privates - UI Toolkit

			private static EnumFlagsField CreateLogMaskField(SerializedProperty logMaskProperty)
			{
				EnumFlagsField field = new(default(ELogLevel)) {
					tooltip = LogMaskContent.tooltip,
					style = { width = LogMaskWidth, flexShrink = 0f, marginLeft = HeaderSpacing },
				};
				field.BindProperty(logMaskProperty);
				field.TrackPropertyValue(logMaskProperty, ClampLogMask);
				return field;
			}

			private static void ClampLogMask(SerializedProperty logMaskProperty)
			{
				if (logMaskProperty.hasMultipleDifferentValues || ((logMaskProperty.intValue & ~AllLogLevels) == 0)) return;

				logMaskProperty.intValue &= AllLogLevels;
				logMaskProperty.serializedObject.ApplyModifiedPropertiesWithoutUndo();	// Same meaning, undoing the change itself is enough
			}

		#endregion


		#region Privates - IMGUI

			private void DrawHeaderGUI()
			{
				SerializedProperty logMaskProperty = base.serializedObject.FindProperty(LogMaskPropertyName);
				Rect lineRect = EditorGUILayout.GetControlRect();
				Rect scriptRect = new(lineRect);
				if (logMaskProperty != null) {
					scriptRect.xMax -= (LogMaskWidth + HeaderSpacing);
					DrawLogMaskGUI(new Rect(lineRect) { xMin = (scriptRect.xMax + HeaderSpacing) }, logMaskProperty);
				}
				using (new EditorGUI.DisabledScope(true))
					EditorGUI.PropertyField(scriptRect, base.serializedObject.FindProperty(ScriptPropertyName));

				Rect separatorRect = GUILayoutUtility.GetRect(0f, (SeparatorThickness + (SeparatorMargin * 2f)), GUILayout.ExpandWidth(true));
				EditorGUI.DrawRect(new Rect(lineRect.x, (separatorRect.y + SeparatorMargin), lineRect.width, SeparatorThickness), SeparatorColor);
			}

			private static void DrawLogMaskGUI(Rect rect, SerializedProperty logMaskProperty)
			{
				EditorGUI.BeginProperty(rect, LogMaskContent, logMaskProperty);	// Prefab overrides and mixed values
				{
					UnityEngine.GUI.Label(rect, LogMaskContent);	// Its tooltip

					EditorGUI.BeginChangeCheck();
					Enum logMask = EditorGUI.EnumFlagsField(rect, (ELogLevel)logMaskProperty.intValue);
					if (EditorGUI.EndChangeCheck())
						logMaskProperty.intValue = (Convert.ToInt32(logMask) & AllLogLevels);
				}
				EditorGUI.EndProperty();
			}

		#endregion


		#region Properties

			private bool IsInspectorGUIOverridden => (base.GetType().GetMethod(nameof(OnInspectorGUI), BindingFlags.Instance | BindingFlags.Public)?.DeclaringType != typeof(PossumBehaviourEditor));	// Not found counts as overridden, falling back to IMGUI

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