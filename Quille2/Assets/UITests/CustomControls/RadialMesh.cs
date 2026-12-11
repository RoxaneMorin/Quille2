using UnityEngine;
using UnityEngine.UIElements;

public abstract class RadialMesh
{
    // VARIABLES
    protected Vector2 size;
    protected Color colour;
    protected float fillValue;

    // Max fill value? 

    protected bool isDirty;
    public Vertex[] vertices { get; protected set; }
    public ushort[] indices { get; protected set; }


    // PROPERTIES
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
        set { CompareAndWrite(ref fillValue, Mathf.Clamp(value, 0f, 90f)); }
    }
    public bool IsDirty { get { return isDirty; } }



    // CONSTRUCTOR
    public RadialMesh()
    {
        isDirty = true;
    }



    // METHODS

    // UTILITY
    protected void CompareAndWrite(ref float field, float newValue)
    {
        if (Mathf.Abs(field - newValue) > float.Epsilon)
        {
            isDirty = true;
            field = newValue;
        }
    }
    protected void CompareAndWrite(ref Vector2 field, Vector2 newValue)
    {
        if (Mathf.Abs(field.x - newValue.x) > float.Epsilon || Mathf.Abs(field.y - newValue.y) > float.Epsilon)
        {
            isDirty = true;
            field = newValue;
        }
    }


    // MESH MANIPULATION
    public void UpdateMesh()
    {
        if (!isDirty)
        {
            return;
        }

        if (fillValue > 0)
        {
            UpdateMeshInternal();
        }
        else
        {
            vertices = new Vertex[0];
            indices = new ushort[0];
        }

        isDirty = false;
    }
    protected abstract void UpdateMeshInternal();

    protected float CalculateOpposite(float angle, float adjacent)
    {
        return Mathf.Tan(angle) * adjacent;
    }
}
