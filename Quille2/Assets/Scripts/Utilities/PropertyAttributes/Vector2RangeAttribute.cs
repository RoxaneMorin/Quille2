using UnityEngine;

public class Vector2RangeAttribute : PropertyAttribute
{
    // Recreates the effect of the Range attribute on the composants of a Vector2.

    public float MinValueX { get; }
    public float MaxValueX { get; }
    public float MinValueY { get; }
    public float MaxValueY { get; }

    public Vector2RangeAttribute(float minValueX, float maxValueX, float minValueY, float maxValueY)
    {
        MinValueX = minValueX;
        MaxValueX = maxValueX;
        MinValueY = minValueY;
        MaxValueY = maxValueY;
    }
}
