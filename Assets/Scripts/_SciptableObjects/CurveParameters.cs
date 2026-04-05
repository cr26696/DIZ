using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "CurveParameters", menuName = "Hand Curve Parameters")]
public class CurveParameters : ScriptableObject
{
    [FormerlySerializedAs("positioning")]
    public AnimationCurve Positioning;
    [FormerlySerializedAs("positioningInfluence")]
    public float PositioningInfluence = .1f;
    [FormerlySerializedAs("rotation")]
    public AnimationCurve Rotation;
    [FormerlySerializedAs("rotationInfluence")]
    public float RotationInfluence = 10f;
}
