using DragonResonance.Attributes;
using DragonResonance.Behaviours;
using DragonResonance.Extensions;
using Praenaris.Input;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine;


namespace Praenaris.GUI
{
	[DisallowMultipleComponent]
	public class AutoReselection : PossumBehaviour
	{
		[SerializeField] private GameObject _preferredSelection = null;
		[ReadOnly] [SerializeField] private GameObject _lastSelection = null;

		private static readonly List<AutoReselection> _reselectionStack = new();
		private readonly List<GameObject> _childSelectables = new();


		#region Events

			[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
			private static void ClearStack() => _reselectionStack.Clear();

			private void Reset()
			{
				RefreshChildSelectables();
				_preferredSelection = _childSelectables.FirstOrDefault();
			}


			private void OnEnable()
			{
				_reselectionStack.Remove(this);	// In case of leftovers
				_reselectionStack.Add(this);

				#if ENABLE_INPUT_SYSTEM
					ListenToInputMode();
					EventSystemInputMode.OnInstanced += ListenToInputMode;
				#endif
			}

			private void OnDisable()
			{
				_reselectionStack.Remove(this);

				#if ENABLE_INPUT_SYSTEM
					EventSystemInputMode.OnInstanced -= ListenToInputMode;
					UnlistenToInputMode();
				#endif
			}


			private void Start()
			{
				RefreshChildSelectables();

				#if ENABLE_INPUT_SYSTEM
					if (EventSystemInputMode.TryGetInstance(out EventSystemInputMode inputMode) && inputMode.IsNavigationMode)
						Reselect();
				#endif
			}

			private void LateUpdate()
			{
				if (this.CurrentSelectedGameObject == null) return;
				if (_childSelectables.Contains(this.CurrentSelectedGameObject))
					_lastSelection = this.CurrentSelectedGameObject;
			}

		#endregion


		#region Publics

			[ContextMenu(nameof(RefreshChildSelectables))]
			public void RefreshChildSelectables()
			{
				void CollectSelectables(Transform parent)
				{
					foreach (Transform child in parent.GetChildren()) {
						if (child.TryGetComponent(out AutoReselection _)) continue;
						if (child.TryGetComponent(out Selectable _))
							_childSelectables.Add(child.gameObject);
						CollectSelectables(child);
					}
				}

				_childSelectables.Clear();
				CollectSelectables(base.transform);
			}

			[ContextMenu(nameof(Reselect))]
			public void Reselect()
			{
				if (GetLastReselection(true) != this) return;
				if (IsSelectable(this.CurrentSelectedGameObject)) return;

				RefreshChildSelectables();
				GameObject target = ((IsSelectable(_lastSelection) && _childSelectables.Contains(_lastSelection)) ? _lastSelection :
					IsSelectable(_preferredSelection) ? _preferredSelection :
					_childSelectables.FirstOrDefault(IsSelectable));
				if (target != null) {
					EventSystem.current.SetSelectedGameObject(target);
					_lastSelection = target;
				}
			}

		#endregion


		#region Privates

			#if ENABLE_INPUT_SYSTEM
			private void ListenToInputMode()
			{
				if (EventSystemInputMode.TryGetInstance(out EventSystemInputMode inputMode))
					inputMode.OnNavigationModeActivity.AddListener(Reselect);
			}
			#endif

			#if ENABLE_INPUT_SYSTEM
			private void UnlistenToInputMode()
			{
				if (EventSystemInputMode.TryGetInstance(out EventSystemInputMode inputMode))
					inputMode.OnNavigationModeActivity.RemoveListener(Reselect);
			}
			#endif


			private static bool IsValid(AutoReselection reselection) =>
				((reselection != null) && reselection.isActiveAndEnabled && reselection.ChildSelectables.Any(IsSelectable));

			private static bool IsSelectable(GameObject gameObject) =>
				((gameObject != null) && gameObject.TryGetComponent(out Selectable selectable) && IsSelectable(selectable));
			private static bool IsSelectable(Selectable selectable) =>
				(selectable.IsActive() && selectable.IsInteractable());

			private static AutoReselection GetLastReselection(bool purgeNulls)
			{
				if (purgeNulls)
					while (!_reselectionStack.IsEmpty() && (_reselectionStack.Last() == null))
						_reselectionStack.RemoveAt(_reselectionStack.LastIndex());

				for (int reselectionIndex = _reselectionStack.LastIndex(); reselectionIndex >= 0; reselectionIndex--)
					if (IsValid(_reselectionStack[reselectionIndex]))
						return _reselectionStack[reselectionIndex];

				return null;
			}

		#endregion


		#region Properties

			public GameObject CurrentSelectedGameObject => EventSystem.current.currentSelectedGameObject;
			public GameObject PreferredSelection => _preferredSelection;
			public IReadOnlyList<GameObject> ChildSelectables => _childSelectables;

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