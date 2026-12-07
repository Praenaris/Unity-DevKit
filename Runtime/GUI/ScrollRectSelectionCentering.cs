using DragonResonance.Behaviours;
using DragonResonance.Extensions;
using Praenaris.Attributes;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine;


namespace Praenaris.GUI
{
	[DisallowMultipleComponent]
	[RequireComponent(typeof(ScrollRect))]
	public class ScrollRectSelectionCentering : PossumBehaviour, IPointerEnterHandler, IPointerExitHandler
	{
		private const float SettledSqrDistance = 0.00000001f;

		[AutoReference] [SerializeField] private ScrollRect _scrollRect = null;
		[SerializeField] [Min(0f)] private float _smoothTime = 0.1f;
		[SerializeField] private bool _unscaledTime = false;

		private GameObject _selected = null;
		private Vector2 _velocity = Vector2.zero;
		private bool _scrolling = false;
		private bool _pointerOver = false;


		#region Events

			private void OnDisable()
			{
				_selected = null;
				_scrolling = false;
				_pointerOver = false;
			}

			private void LateUpdate()
			{
				if (this.CurrentSelectedGameobject != _selected) {
					_selected = this.CurrentSelectedGameobject;
					_velocity = Vector2.zero;
					_scrolling = IsInsideContent(this.CurrentSelectedGameobject);
				}

				if (_scrolling) {
					if (this.IsPointerOver)
						_scrolling = false;
					else
						ScrollTowards(this.NormalizedCenteringPosition);
				}
			}

			public void OnPointerEnter(PointerEventData eventData) => _pointerOver = true;
			public void OnPointerExit(PointerEventData eventData) => _pointerOver = !eventData.fullyExited;	// Not fully exited when in a child

		#endregion


		#region Privates

			private bool IsInsideContent(GameObject target) =>
				((target != null) && (_scrollRect.content != null) && (target.transform != _scrollRect.content) && target.transform.IsChildOf(_scrollRect.content));

			private static float CenteringAxis(float itemCenter, float contentMin, float contentSize, float viewportSize, float fallback) =>
				(((contentSize - viewportSize) > 0f) ? Mathf.Clamp01((itemCenter - (viewportSize / 2f) - contentMin) / (contentSize - viewportSize)) : fallback);


			private void ScrollTowards(Vector2 target)
			{
				_scrollRect.velocity = Vector2.zero;
				Vector2 current = _scrollRect.normalizedPosition;
				if (!_smoothTime.IsPositive() || ((target - current).sqrMagnitude < SettledSqrDistance)) {
					_scrollRect.normalizedPosition = target;
					_scrolling = false;
				}
				else
					_scrollRect.normalizedPosition = Vector2.SmoothDamp(current, target, ref _velocity, _smoothTime, Mathf.Infinity, this.DeltaTime);
			}

		#endregion


		#region Properties

			public float DeltaTime => (_unscaledTime ? Time.unscaledDeltaTime : Time.deltaTime);
			public bool IsPointerOver => (_pointerOver && Cursor.visible);
			public GameObject CurrentSelectedGameobject => EventSystem.current.currentSelectedGameObject;

			public RectTransform Viewport => ((_scrollRect.viewport != null) ? _scrollRect.viewport : (RectTransform)_scrollRect.transform);
			public Vector2 NormalizedCenteringPosition
			{
				get {
					RectTransform content = _scrollRect.content;
					Rect contentRect = content.rect;
					Vector2 itemCenter = RectTransformUtility.CalculateRelativeRectTransformBounds(content, _selected.transform).center;
					Vector3 viewportSize = content.InverseTransformVector(this.Viewport.TransformVector(this.Viewport.rect.size));
					Vector2 position = _scrollRect.normalizedPosition;
					if (_scrollRect.horizontal)
						position.x = CenteringAxis(
							itemCenter.x, contentRect.xMin,
							contentRect.width,
							Mathf.Abs(viewportSize.x), position.x);
					if (_scrollRect.vertical)
						position.y = CenteringAxis(
							itemCenter.y, contentRect.yMin,
							contentRect.height,
							Mathf.Abs(viewportSize.y), position.y);
					return position;
				}
			}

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