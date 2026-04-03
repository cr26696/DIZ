using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Utils;
public class test : MonoBehaviour
{
	public Transform trans1;
	public Transform trans2;
	public float degree;
	void Start()
	{
		
	}
	// Update is called once per frame
	void Update()
	{
        degree =Vec2_to_degree(trans2.position - trans1.position);
	}
}
