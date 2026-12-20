#if ENABLE_INPUT_SYSTEM


using DragonResonance.Attributes;
using DragonResonance.Behaviours;
using DragonResonance.Extensions;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine;


namespace Praenaris.Input
{
	[DisallowMultipleComponent]
	[RequireComponent(typeof(EventSystem))]
	public class EventSystemInputMode : SingletonPossumBehaviour<EventSystemInputMode>
	{
		[SerializeField] [Min(1f)] private float _pointerMovePixelsThreshold = 2f;

		[ReadOnly] [SerializeField] private bool _navigationMode = false;
		//[ReadOnly] [SerializeField] private GameObject _lastSelected = null;
		private Mouse _currentMouse = null;
		private Touchscreen _currentTouchscreen = null;
		private Keyboard _currentKeyboard = null;
		private Gamepad _currentGamepad = null;

		public UnityEvent OnNavigationModeActivity = null;
		public UnityEvent OnNavigationModeSwitch = null;
		public UnityEvent OnPointerModeActivity = null;
		public UnityEvent OnPointerModeSwitch = null;


		#region Events

			private void Start() => _navigationMode = !this.HasPointerHardware;	// No mouse nor touchscreen -> Navigation Mode

			private void LateUpdate()
			{
				if (this.HasPointerHardware && this.IsPointerActive)
					ActivatePointerMode();
				if (this.HasNavigationHardware && this.IsNavigationActive)
					ActivateNavigationMode();
			}

			/*private void PerformNavigationCallback(InputAction.CallbackContext _)
			{
				UpdateLastSelected();
				if (!CheckIfCurrentlySelecting())
					TryFocusLastSelected();
			}*/

		#endregion


		#region Publics

			public void ActivateNavigationMode()
			{
				OnNavigationModeActivity?.Invoke();
				if (_navigationMode) return;
				_navigationMode = true;
				OnNavigationModeSwitch?.Invoke();
			}

			public void ActivatePointerMode()
			{
				OnPointerModeActivity?.Invoke();
				if (!_navigationMode) return;
				_navigationMode = false;
				OnPointerModeSwitch?.Invoke();
			}

			/*public bool CheckIfCurrentlySelecting()
			{
				return CheckSelectableGameobject(EventSystem.current.currentSelectedGameObject);
			}*/

			/*public static bool CheckSelectableGameobject(GameObject gameobject)
			{
				if (gameobject == null) return false;
				if (!gameobject.activeSelf) return false;
				if (!gameobject.activeInHierarchy) return false;
				if (!gameobject.TryGetComponent(out Selectable selectable)) return false;
				if (!selectable.isActiveAndEnabled) return false;
				return true;
			}*/


			/*[ContextMenu(nameof(UpdateLastSelected))]
			public void UpdateLastSelected()
			{
				Selectable selectable = null;
				if (CheckSelectableGameobject(EventSystem.current.currentSelectedGameObject)) {
					_lastSelected = EventSystem.current.currentSelectedGameObject;
					Log($"Set currently selected");
				}
				else if (CheckSelectableGameobject(_lastSelected)) {
					Log($"Current last kept");
					return;
				}
				else if (CheckSelectableGameobject(EventSystem.current.firstSelectedGameObject)) {
					_lastSelected = EventSystem.current.firstSelectedGameObject;
					Log($"Set first configured");
				}
				else if ((selectable = FindAnyObjectByType<Selectable>(FindObjectsInactive.Exclude)) != null) {
					_lastSelected = selectable.gameObject;
					Log($"Set found Selectable");
				}
				else {
					_lastSelected = null;
					Log($"No object could be set");
				}
			}*/


			/*[ContextMenu(nameof(TryFocusLastSelected))]
			public bool TryFocusLastSelected()
			{
				if (!CheckSelectableGameobject(_lastSelected.gameObject)) return false;
				EventSystem.current.SetSelectedGameObject(this._lastSelected.gameObject);
				return true;
			}*/

		#endregion


		#region Properties

			public bool IsNavigationMode => _navigationMode;
			public bool IsPointerMode => !_navigationMode;
			private bool HasPointerHardware => (((_currentMouse = Mouse.current) != null) | ((_currentTouchscreen = Touchscreen.current) != null));
			private bool HasNavigationHardware => (((_currentKeyboard = Keyboard.current) != null) | ((_currentGamepad = Gamepad.current) != null));

			private bool IsPointerActive
			{
				get {
					if (_currentMouse != null)
						if ((_currentMouse.delta.ReadValue().sqrMagnitude > _pointerMovePixelsThreshold.Pow2()) ||
						    _currentMouse.leftButton.wasPressedThisFrame ||
						    _currentMouse.middleButton.wasPressedThisFrame ||
						    _currentMouse.rightButton.wasPressedThisFrame)
							return true;

					if (_currentTouchscreen != null)
						if (_currentTouchscreen.primaryTouch.press.wasPressedThisFrame)
							return true;

					return false;
				}
			}

			private bool IsNavigationActive
			{
				get {
					if (_currentKeyboard != null)
						if (_currentKeyboard.anyKey.wasPressedThisFrame)
							return true;

					if (_currentGamepad != null)
						if (_currentGamepad.startButton.wasPressedThisFrame ||
						    _currentGamepad.buttonNorth.wasPressedThisFrame ||
						    _currentGamepad.buttonWest.wasPressedThisFrame ||
						    _currentGamepad.buttonSouth.wasPressedThisFrame ||
						    _currentGamepad.buttonEast.wasPressedThisFrame ||
						    _currentGamepad.dpad.up.wasPressedThisFrame ||
						    _currentGamepad.dpad.left.wasPressedThisFrame ||
						    _currentGamepad.dpad.down.wasPressedThisFrame ||
						    _currentGamepad.dpad.right.wasPressedThisFrame)
							return true;

					return false;
				}
			}

			//public GameObject LastSelected => _lastSelected;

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