#if UNITY_EDITOR


using System.IO;
using System.Text;
using System;
using UnityEditor;
using UnityEngine;


namespace Praenaris.Editor.Tools
{
	public class TextEditorWindow : EditorWindow
	{
		private const string Title = "Text Editor";
		private const string CrLf = "\r\n";
		private const string Lf = "\n";
		private const float AssetFieldWidth = 320f;
		private const float ButtonWidth = 60f;
		private const string MonospaceEditorFont = "Fonts/RobotoMono/RobotoMono-Regular.ttf";
		private const int MonospaceFontSize = 12;
		private static readonly string[] MonospaceOSFonts = { "Consolas", "Menlo", "DejaVu Sans Mono", "Courier New" };

		[SerializeField] private TextAsset _textAsset = null;
		[SerializeField] private string _text = string.Empty;
		[SerializeField] private string _savedText = string.Empty;
		[SerializeField] private bool _usesCrLf = false;
		[SerializeField] private bool _hasByteOrderMark = false;
		[SerializeField] private Vector2 _scrollPosition = Vector2.zero;


		[NonSerialized] private GUIStyle _textStyle_internal = null;	// Caching only, use the property instead


		#region Events

			private void OnEnable() => base.saveChangesMessage = "This text has unsaved changes. Save them before closing?";

			private void OnGUI()
			{
				DrawToolbar();
				DrawText();

				base.hasUnsavedChanges = this.IsModified;
			}

		#endregion


		#region Publics

			[MenuItem("Window/Praenaris/Text Editor")]
			public static void CreateWindow() => GetWindow<TextEditorWindow>(Title);


			public override void SaveChanges()
			{
				Save();
				base.SaveChanges();
			}

		#endregion


		#region Privates - Layout

			private void DrawToolbar()
			{
				using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar)) {
					EditorGUI.BeginChangeCheck();
					TextAsset textAsset = (TextAsset)EditorGUILayout.ObjectField(_textAsset, typeof(TextAsset), false, GUILayout.Width(AssetFieldWidth));
					if (EditorGUI.EndChangeCheck())
						SelectTextAsset(textAsset);

					using (new EditorGUI.DisabledScope(!this.HasTextAsset)) {
						if (GUILayout.Button("Reload", EditorStyles.toolbarButton, GUILayout.Width(ButtonWidth)))
							Reload();

						using (new EditorGUI.DisabledScope(!this.IsModified)) {
							if (GUILayout.Button("Save", EditorStyles.toolbarButton, GUILayout.Width(ButtonWidth)))
								Save();
						}
					}

					GUILayout.FlexibleSpace();
				}
			}

			private void DrawText()
			{
				if (!this.HasTextAsset) return;

				using (EditorGUILayout.ScrollViewScope scrollView = new(_scrollPosition)) {
					_scrollPosition = scrollView.scrollPosition;
					_text = EditorGUILayout.TextArea(_text, this.TextStyle, GUILayout.ExpandHeight(true));
				}
			}


			private static GUIStyle CreateTextStyle() =>
				new(EditorStyles.textArea) { font = LoadMonospaceFont(), fontSize = MonospaceFontSize };

			private static Font LoadMonospaceFont()
			{
				Font font = EditorGUIUtility.Load(MonospaceEditorFont) as Font;
				return ((font != null) ? font : Font.CreateDynamicFontFromOSFont(MonospaceOSFonts, MonospaceFontSize));
			}

		#endregion


		#region Privates - Files

			private void SelectTextAsset(TextAsset textAsset)
			{
				if ((textAsset == _textAsset) || !ConfirmLeavingChanges()) return;

				_textAsset = textAsset;
				if (this.HasTextAsset)
					Load();
				else
					Clear();
			}

			private void Reload()
			{
				if (this.IsModified && !EditorUtility.DisplayDialog(Title, $"Discard the unsaved changes to {_textAsset.name}?", "Discard", "Cancel")) return;

				Load();
			}

			private void Load()
			{
				string path = this.PhysicalPath;

				try {
					byte[] bytes = File.ReadAllBytes(path);
					string text = new UTF8Encoding(false).GetString(bytes);

					_hasByteOrderMark = (text.Length > 0) && (text[0] == '\uFEFF');
					if (_hasByteOrderMark)
						text = text.Substring(1);

					_usesCrLf = text.Contains(CrLf);
					_text = _savedText = text.Replace(CrLf, Lf);	// The text area edits with bare line feeds
				}
				catch (Exception exception) {
					EditorUtility.DisplayDialog(Title, $"Could not read '{path}':\n{exception.Message}", "OK");
					Clear();
				}

				_scrollPosition = Vector2.zero;
				GUIUtility.keyboardControl = 0;	// A focused text area keeps drawing what was typed not what was just loaded
			}

			private void Save()
			{
				if (!this.HasTextAsset) return;

				string path = this.PhysicalPath;
				string text = (_usesCrLf ? _text.Replace(Lf, CrLf) : _text);

				try {
					File.WriteAllText(path, text, new UTF8Encoding(_hasByteOrderMark));
				}
				catch (Exception exception) {
					EditorUtility.DisplayDialog(Title, $"Could not write '{path}':\n{exception.Message}", "OK");
					return;
				}

				_savedText = _text;
				AssetDatabase.ImportAsset(AssetDatabase.GetAssetPath(_textAsset));
			}

			private void Clear()
			{
				_text = _savedText = string.Empty;
				_usesCrLf = false;
				_hasByteOrderMark = false;
			}


			private bool ConfirmLeavingChanges()
			{
				if (!this.IsModified) return true;

				switch (EditorUtility.DisplayDialogComplex(Title, $"Save the changes to {_textAsset.name} first?", "Save", "Cancel", "Discard")) {
					case 0:
						Save();
						return !this.IsModified;
					case 2:
						return true;
					default:
						return false;
				}
			}

		#endregion


		#region Properties

			private GUIStyle TextStyle => (_textStyle_internal ??= CreateTextStyle());
			private bool HasTextAsset => (_textAsset != null);
			private bool IsModified => (this.HasTextAsset && (_text != _savedText));
			private string PhysicalPath => FileUtil.GetPhysicalPath(AssetDatabase.GetAssetPath(_textAsset));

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