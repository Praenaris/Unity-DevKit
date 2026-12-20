#if (ENABLE_INPUT_SYSTEM && SCENE_REFERENCE)


using DevLocker.Utils;
using DragonResonance.Attributes;
using DragonResonance.Behaviours;
using Praenaris.Serializables;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine;


namespace Praenaris.Input
{
	public class SceneActionMapsManager : PossumBehaviour
	{
		[SerializeField] private bool _useSpecificActions = false;
		[ShowIf(nameof(_useSpecificActions))] [SerializeField] private InputActionAsset _actions = null;

		[SerializeField] private SerializableKeyValuePair<SceneReference, string>[] _bindings = { };


		#region Events

			private void Reset() => _actions = InputSystem.actions;

			private void OnEnable()
			{
				SceneManager.sceneLoaded += OnSceneLoaded;
				SceneManager.sceneUnloaded += OnSceneUnloaded;
				Refresh();
			}

			private void OnDisable()
			{
				SceneManager.sceneLoaded -= OnSceneLoaded;
				SceneManager.sceneUnloaded -= OnSceneUnloaded;
			}

			private void OnSceneLoaded(Scene scene, LoadSceneMode mode) => Refresh();
			private void OnSceneUnloaded(Scene scene) => Refresh(scene.path);

		#endregion


		#region Publics

			[ContextMenu(nameof(Refresh))] public void Refresh() => Refresh(null);
			public void Refresh(string unloadingScenePath)
			{
				InputActionAsset currentActions = this.Actions;
				if (currentActions == null) {
					Warning("No action asset assigned and no project-wide actions found");
					return;
				}

				HashSet<string> requiredMapNames = GetRequiredActionMapNames(this.LoadedScenePaths.Where(scenePath => (scenePath != unloadingScenePath)));
				foreach (string mapName in this.ListedActionMapNames) {
					InputActionMap map = currentActions.FindActionMap(mapName);
					if (map == null) {
						Warning($"Action map {mapName} not found in {currentActions.name}");
						continue;
					}

					bool required = requiredMapNames.Contains(mapName);
					if (required && !map.enabled) {
						Log($"Enabling {map.name} input map...");
						map.Enable();
					}
					else if (!required && map.enabled) {
						Log($"Disabling {map.name} input map...");
						map.Disable();
					}
					else if (required)
						Log($"Keeping {map.name} input map enabled");
				}
			}

		#endregion


		#region Privates

			private HashSet<string> GetRequiredActionMapNames(IEnumerable<string> scenePaths)
			{
				HashSet<string> scenePathSet = new(scenePaths);
				return new HashSet<string>(_bindings
					.Where(bindingPair => scenePathSet.Contains(bindingPair.Key.ScenePath))
					.Select(bindingPair => bindingPair.Value));
			}

		#endregion


		#region Properties

			public InputActionAsset Actions => ((_useSpecificActions && (_actions != null)) ? _actions : InputSystem.actions);
			public IEnumerable<string> ListedActionMapNames => _bindings.Select(bindingPair => bindingPair.Value).Distinct();
			public HashSet<string> RequiredActionMapNames => GetRequiredActionMapNames(LoadedScenePaths);
			public IEnumerable<string> LoadedScenePaths => Enumerable.Range(0, SceneManager.sceneCount).Select(sceneIndex => SceneManager.GetSceneAt(sceneIndex).path);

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