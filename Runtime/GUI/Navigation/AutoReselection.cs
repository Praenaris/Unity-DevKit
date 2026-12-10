using DragonResonance.Attributes;
using DragonResonance.Behaviours;
using DragonResonance.Extensions;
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
		[SerializeField] private Selectable _preferredSelectable = null;
		[ReadOnly] [SerializeField] private Selectable _lastSelectable = null;

		private static readonly List<AutoReselection> _stack = new();
		private List<Selectable> _childSelectables = new();


		#region Events

			[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
			private static void ClearStack() => _stack.Clear();

			private void Reset()
			{
				RefreshChildSelectables();
				_preferredSelectable = _childSelectables.FirstOrDefault();
			}


			private void OnEnable()
			{
				_stack.Remove(this);
				_stack.Add(this);

				#if ENABLE_INPUT_SYSTEM
					if (EventSystemInputMode.TryGetInstance(out EventSystemInputMode inputMode))
						inputMode.OnNavigationMode.AddListener(Reselect);
				#endif
			}

			private void OnDisable()
			{
				#if ENABLE_INPUT_SYSTEM
					if (EventSystemInputMode.TryGetInstance(out EventSystemInputMode inputMode))
						inputMode.OnNavigationMode.RemoveListener(Reselect);
				#endif
			}


			private void Start()
			{
				RefreshChildSelectables();
			}

			private void LateUpdate()
			{
				if (EventSystem.current == null) return;
				if (EventSystem.current.currentSelectedGameObject == null) return;

				if (EventSystem.current.currentSelectedGameObject.TryGetComponent(out Selectable selectable) && _childSelectables.Contains(selectable))
					_lastSelectable = selectable;
			}

		#endregion


		#region Publics

			[ContextMenu(nameof(RefreshChildSelectables))]
			public void RefreshChildSelectables()
			{
				_childSelectables.Clear();
				foreach (Transform child in base.children)
					if (child.TryGetComponent(out Selectable selectable))
						_childSelectables.Add(selectable);
			}

			[ContextMenu(nameof(Reselect))]
			public void Reselect()
			{
				if (GetLatest() != this) return;
				if (EventSystem.current == null) return;
				if (IsSelectable(EventSystem.current.currentSelectedGameObject)) return;

				RefreshChildSelectables();
				Selectable target = ((IsSelectable(_lastSelectable) && _childSelectables.Contains(_lastSelectable)) ? _lastSelectable :
					IsSelectable(_preferredSelectable) ? _preferredSelectable :
					_childSelectables.FirstOrDefault(IsSelectable));
				if (target != null) {
					EventSystem.current.SetSelectedGameObject(target.gameObject);
					_lastSelectable = target;
				}
			}

		#endregion


		#region Privates

			private static bool IsValid(AutoReselection reselection) => ((reselection != null) && reselection.isActiveAndEnabled);

			private static bool IsSelectable(GameObject gameObject) =>
				((gameObject != null) && gameObject.TryGetComponent(out Selectable selectable) && IsSelectable(selectable));
			private static bool IsSelectable(Selectable selectable) =>
				((selectable != null) && selectable.IsActive() && selectable.IsInteractable());

			private static AutoReselection GetLatest()
			{
				while (!_stack.IsEmpty() && !IsValid(_stack.Last()))
					_stack.RemoveAt(_stack.LastIndex());

				return _stack.LastOrDefault();
			}

		#endregion


		#region Properties

			public Selectable PreferredSelectable => _preferredSelectable;
			public IReadOnlyList<Selectable> ChildSelectables => _childSelectables;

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