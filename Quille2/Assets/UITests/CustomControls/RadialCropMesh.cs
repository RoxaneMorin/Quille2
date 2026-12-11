using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.UI.Image;

public class RadialCropMesh
{
    // VARIABLES
    protected int numSides;
    protected Vector2 size;
    protected Vector2 origin;
    protected Color colour;
    protected float fillValue;

    protected bool isDirty;
    public Vertex[] vertices { get; private set; }
    public ushort[] indices { get; private set; }


    // PROPERTIES
    public int NumSides
    {
        get { return numSides; }
        set
        {
            isDirty = value != numSides;
            numSides = value;
        }
    }
    public Vector2 Size
    {
        get { return size; }
        set { CompareAndWrite(ref size, value); }
    }
    public float Width
    {
        get { return size.x; }
        set { CompareAndWrite(ref size.x, value); }
    }
    public float Height
    {
        get { return size.y; }
        set { CompareAndWrite(ref size.y, value); }
    }
    public Vector2 Origin
    {
        get { return origin; }
        set { CompareAndWrite(ref origin, value); }
    }
    public float OriginX
    {
        get { return origin.x; }
        set { CompareAndWrite(ref origin.x, Mathf.Clamp(value, 0f, 1f)); }
    }
    public float OriginY
    {
        get { return origin.y; }
        set { CompareAndWrite(ref origin.y, Mathf.Clamp(value, 0f, 1f)); }
    }
    public Color Colour
    {
        get { return colour; }
        set
        {
            isDirty = value != colour;
            colour = value;
        }
    }
    public float FillValue
    {
        get { return fillValue; }
        set { CompareAndWrite(ref fillValue, Mathf.Clamp(value, 0f, 360f)); }
    }
    public bool IsDirty { get { return isDirty; } }



    // CONSTRUCTOR
    public RadialCropMesh(int numSides)
    {
        this.numSides = numSides;
        isDirty = true;
    }



    // METHODS

    // UTILITY
    void CompareAndWrite(ref float field, float newValue)
    {
        if (Mathf.Abs(field - newValue) > float.Epsilon)
        {
            isDirty = true;
            field = newValue;
        }
    }
    void CompareAndWrite(ref Vector2 field, Vector2 newValue)
    {
        if (Mathf.Abs(field.x - newValue.x) > float.Epsilon || Mathf.Abs(field.y - newValue.y) > float.Epsilon)
        {
            isDirty = true;
            field = newValue;
        }
    }


    Vector2 oneMinusOrigin;
    Vector2 scaledOrigin;
    Vector2 scaledOneMinusOrigin;



    // MESH MANIPULATION
    public void UpdateMesh()
    {
        if (!isDirty)
        {
            return;
        }


        if (fillValue > 0)
        {
            oneMinusOrigin = Vector2.one - origin;
            scaledOrigin = origin * size;
            scaledOneMinusOrigin = oneMinusOrigin * size;

            Vector3 scaledOrigin3D = new Vector3(scaledOrigin.x, scaledOrigin.y, Vertex.nearZ);


            int fullSlicesCount = Mathf.FloorToInt(numSides * fillValue / 360f);
            float sliceFullAngle = 360f / (float)numSides;
            float sliceRemainderAngle = fillValue % sliceFullAngle;

            //sliceFullAngle *= Mathf.Deg2Rad;
            //sliceRemainderAngle *= Mathf.Deg2Rad;

            int vertCount = fullSlicesCount + 2;
            int indexCount = fullSlicesCount * 3;
            if (sliceRemainderAngle > 0)
            {
                vertCount++;
                indexCount += 3;
            }

            vertices = new Vertex[vertCount];
            indices = new ushort[indexCount];


            // Vertices
            vertices[0] = new Vertex() { position = scaledOrigin3D, uv = origin, tint = colour };

            for (int i = 0; i <= fullSlicesCount; i++)
            {
                float angle = sliceFullAngle * i;
                vertices[i + 1] = MakeVertForAngle(angle);
            }
            if (sliceRemainderAngle > 0)
            {
                float angle = sliceFullAngle * fullSlicesCount + sliceRemainderAngle;
                vertices[vertCount - 1] = MakeVertForAngle(angle);
            }


            // Indices
            for (int i = 0; i < fullSlicesCount; i++)
            {
                indices[i * 3] = (ushort)0;
                indices[i * 3 + 1] = (ushort)(i + 1);
                indices[i * 3 + 2] = (ushort)(i + 2);
            }
            if (sliceRemainderAngle > 0)
            {
                indices[indexCount - 3] = (ushort)0;
                indices[indexCount - 2] = (ushort)(vertCount - 2);
                indices[indexCount - 1] = (ushort)(vertCount - 1);
            }

            // TODO: reverse order
        }
        else
        {
            vertices = new Vertex[0];
            indices = new ushort[0];
        }

        isDirty = false;
    }




    public void UpdateQuarterMesh()
    {
        if (!isDirty)
        {
            return;
        }

        if (fillValue > 0)
        {
            int vertCount = fillValue <= 45 ? 3 : 4;
            int indexCount = fillValue <= 45 ? 3 : 6;

            vertices = new Vertex[vertCount];
            indices = new ushort[indexCount];


            Vector3 origin3D = new Vector3(0f, 0f, Vertex.nearZ);

            // Vertices
            vertices[0] = new Vertex() { position = origin3D, uv = origin, tint = colour };


            vertices[1] = new Vertex() { position = origin3D + new Vector3(size.x, 0f, 0f), uv = new Vector2(1f, 0f), tint = colour };





            float angle = Mathf.Atan(size.y/size.x) * Mathf.Rad2Deg;

            Debug.Log($"Size: {size}; Angle: {angle}");




            if (fillValue >= angle)
            {
                vertices[2] = new Vertex() { position = origin3D + new Vector3(size.x, size.y, 0f), uv = new Vector2(1f, 1f), tint = Color.darkRed };
            }
            else
            {
                float y = CalculateOpposite(fillValue * Mathf.Deg2Rad, size.x);
                vertices[2] = new Vertex() { position = origin3D + new Vector3(size.x, y, 0f), uv = new Vector2(1f, 1f), tint = Color.darkRed };
            }

            indices[0] = (ushort)0;
            indices[1] = (ushort)1;
            indices[2] = (ushort)2;

            if (fillValue > 45)
            {
                float x = size.x - CalculateOpposite((fillValue - 45) * Mathf.Deg2Rad, size.y);
                vertices[3] = new Vertex() { position = origin3D + new Vector3(x, size.y, 0f), uv = new Vector2(1f, 1f), tint = Color.blue };

                indices[3] = (ushort)0;
                indices[4] = (ushort)2;
                indices[5] = (ushort)3;
            }
            

            //for (int i = 0; i <= fullSlicesCount; i++)
            //{
            //    float angle = sliceFullAngle * i;
            //    vertices[i + 1] = MakeVertForAngle(angle);
            //}
            //if (sliceRemainderAngle > 0)
            //{
            //    float angle = sliceFullAngle * fullSlicesCount + sliceRemainderAngle;
            //    vertices[vertCount - 1] = MakeVertForAngle(angle);
            //}


            //// Indices
            //for (int i = 0; i < fullSlicesCount; i++)
            //{
            //    indices[i * 3] = (ushort)0;
            //    indices[i * 3 + 1] = (ushort)(i + 1);
            //    indices[i * 3 + 2] = (ushort)(i + 2);
            //}
            //if (sliceRemainderAngle > 0)
            //{
            //    indices[indexCount - 3] = (ushort)0;
            //    indices[indexCount - 2] = (ushort)(vertCount - 2);
            //    indices[indexCount - 1] = (ushort)(vertCount - 1);
            //}










        }
        else
        {
            vertices = new Vertex[0];
            indices = new ushort[0];
        }
        
        isDirty = false;
    }

    protected Vertex MakeVertForAngle(float angle)
    {
        float shiftedAngle = angle - 45f;
        float shiftedRadAngle = shiftedAngle * Mathf.Deg2Rad;

        float x, y;

        float xPos;
        float yPos;

        
        Debug.Log($"origin: {origin}; scaledOrigin: {scaledOrigin}. Angle: {angle}");

        x = Mathf.Cos(shiftedRadAngle);
        y = Mathf.Sin(shiftedRadAngle);




        xPos = scaledOrigin.x + x * size.x;
        yPos = scaledOrigin.y + y * size.y;



        return new Vertex() { position = new Vector3(xPos, yPos, 0), uv = new Vector2(x, y), tint = colour };
    }





    protected float CalculateOpposite(float angle, float adjacent)
    {
        return Mathf.Tan(angle) * adjacent;

    }




    // TODO?
    // From squares:
    // 90*
    // 180*
    // 360*

    // Independent UV adjustments, take into account margins and the like?


}
