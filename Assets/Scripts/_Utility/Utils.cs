using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Utils : MonoBehaviour
{
	public static Vector2 Degree_to_vec2(float degree)
	{
		float radian = degree * Mathf.Deg2Rad;
		Vector2 vec = new Vector2(Mathf.Cos(radian), Mathf.Sin(radian));
		return vec;
	}
	public static float Vec2_to_degree(Vector2 vec)
	{
		float degree = Mathf.Atan2(vec.y, vec.x) * Mathf.Rad2Deg;
		return degree;
	}
}