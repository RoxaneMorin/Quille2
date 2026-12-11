using Unity.Burst.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.UI.Image;

public class RadialMeshQuarter : RadialMesh
{
    protected float sliceAngle = 45f;

    protected float longestSide;

    protected float ratioYOnX;
    protected float ratioXonY;

    protected float longestSideHypothenus;

    protected Vector2 multiplierForCoords;


    protected override void UpdateMeshInternal()
    {
        longestSide = Mathf.Max(size.x, size.y);
        longestSideHypothenus = Mathf.Sqrt(longestSide * longestSide * 2f);

        if (size.x > size.y)
        {
            multiplierForCoords = new Vector2(longestSideHypothenus, longestSideHypothenus * (size.y / size.x));
        }
        else
        {
            multiplierForCoords = new Vector2(longestSideHypothenus * (size.x / size.y), longestSideHypothenus);
        }

        float dividedFillValue = fillValue / sliceAngle;
        int totalSliceCount = Mathf.CeilToInt(dividedFillValue);
        int fullSliceCount = Mathf.FloorToInt(dividedFillValue);
        float remainderAngle = fillValue % sliceAngle;

        int vertCount = fillValue <= 45 ? 3 : 4;
        int indexCount = fillValue <= 45 ? 3 : 6;

        vertices = new Vertex[vertCount];
        indices = new ushort[indexCount];

        Vector2 origin = Vector2.zero;
        Vector3 origin3D = new Vector3(0f, 0f, Vertex.nearZ);

        // Vertices
        vertices[0] = new Vertex() { position = origin3D, uv = origin, tint = colour };


        float currentAngle;
        for (int i = 0; i <= fullSliceCount; i++)
        {
            currentAngle = sliceAngle * i * Mathf.Deg2Rad;
            vertices[i + 1] = MakeVertForAngle(currentAngle);
        }
        if (remainderAngle > 0)
        {
            currentAngle = fillValue * Mathf.Deg2Rad;
            vertices[vertCount - 1] = MakeVertForAngle(currentAngle);
        }



        for (int i = 0; i < totalSliceCount; i++)
        {
            indices[0] = (ushort)0;
            indices[3 * i + 1] = (ushort)(i + 1);
            indices[3 * i + 2] = (ushort)(i + 2);
        }
    }


    protected Vertex MakeVertForAngle(float radAngle)
    {
        float x = Mathf.Cos(radAngle);
        float y = Mathf.Sin(radAngle);

        float xPos = Mathf.Min(x * multiplierForCoords.x, size.x);
        float yPos = Mathf.Min(y * multiplierForCoords.y, size.y);

        return new Vertex() { position = new Vector3(xPos, yPos, Vertex.nearZ), uv = new Vector2(x, y), tint = colour };
    }
}
