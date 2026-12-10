using DragonResonance.Behaviours;
using UnityEngine;


namespace Praenaris.Miscellany
{
	public class FloatingShake : PossumBehaviour
	{
		private const float SeedRange = 1000f;

		[SerializeField] private Transform _transform = null;
		[SerializeField] private Vector3 _axisAmplitudes = Vector3.one;
		[SerializeField] [Min(0f)] private float _frequency = 10f;
		[SerializeField] [Min(0f)] private float _amplitude = 0.05f;

		private Vector3 _axisSeeds = Vector3.zero;
		private Vector3 _axisOffsets = Vector3.zero;


		#region Events

		#if UNITY_EDITOR
			private void Reset() => _transform = base.transform;
		#endif

			private void Awake() => _axisSeeds = new Vector3(RandomSeed(), RandomSeed(), RandomSeed());
			private void OnDisable() => ApplyOffset(Vector3.zero);

			private void Update()
			{
				float time = (Time.time * _frequency);
				Vector3 noise = new(Noise(time, _axisSeeds.x), Noise(time, _axisSeeds.y), Noise(time, _axisSeeds.z));
				ApplyOffset(_amplitude * Vector3.Scale(noise, _axisAmplitudes));
			}

		#endregion


		#region Privates

			private static float RandomSeed() => (Random.value * SeedRange);
			private static float Noise(float time, float seed) => ((Mathf.PerlinNoise(time, seed) * 2f) - 1f);	// Noise [0, 1], doubled to [0, 2], centered to [-1, 1]

			private void ApplyOffset(Vector3 offset)
			{
				_transform.localPosition += (offset - _axisOffsets);
				_axisOffsets = offset;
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