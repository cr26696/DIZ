using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Utils;
public class test : MonoBehaviour
{
	public Transform Trans1;
	public Transform Trans2;
	public float Degree;
	void Start()
	{
		
	}
	// Update is called once per frame
	void Update()
	{
		Degree = Vec2_to_degree(Trans2.position - Trans1.position);
	}
}
