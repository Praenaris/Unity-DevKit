using UnityEngine;


namespace Praenaris.Extensions
{
	public static class Rigidbody2DExtensions
	{
		#region State

			public static void Translate(this Rigidbody2D source, Vector2 translation) =>
				source.MovePosition(source.position + translation);

			public static void TeleportPhysically(this Rigidbody2D source, Vector2 position)
			{
				source.position = position;
				source.transform.position = position;
			}

			public static void RedirectPhysically(this Rigidbody2D source, Quaternion rotation)
			{
				source.rotation = rotation.eulerAngles.z;	// No Quaternion2D, so only Z is used
				source.transform.rotation = rotation;
			}

		#endregion


		#region Movement

			public static void SetRelativeVelocityX(this Rigidbody2D source, float targetSpeed) =>
				source.SetRelativeVelocity(source.GetRelativeVector(Vector2.right), targetSpeed);

			public static void SetRelativeVelocityY(this Rigidbody2D source, float targetSpeed) =>
				source.SetRelativeVelocity(source.GetRelativeVector(Vector2.up), targetSpeed);

			public static void SetRelativeVelocity(this Rigidbody2D source, Vector2 direction, float targetSpeed)
			{
				Vector2 axis = direction.normalized;
				float currentSpeedAlongAxis = Vector2.Dot(source.linearVelocity, axis);
				/*float deltaSpeed = targetSpeed - currentSpeedAlongAxis;
				source.AddForce(axis * deltaSpeed * source.mass, ForceMode2D.Impulse);*/
				source.linearVelocity += axis * (targetSpeed - currentSpeedAlongAxis);	// Better performance!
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