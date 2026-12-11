using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.UI.Image;

[UxmlElement]
public partial class RadialElement : VisualElement
{
    // VARIABLES
    public new static readonly string ussClassName = "radial-element";

    protected Texture image;
    protected Vector2 origin = new Vector2(0.5f, 0.5f);
    protected float fillValue;


    [SerializeReference] RadialMesh radialMesh;


    // UXML ATTRIBUTES
    [UxmlAttribute]
    public Texture Image
    {
        get => image;
        set => image = value;
    }

    [UxmlAttribute, Range(1, 20)]
    public int TrisCount { get; set; }

    [UxmlAttribute, Vector2Range(0f, 1f, 0f, 1f)]
    public Vector2 Origin
    {
        get => origin;
        set
        {
            this.origin = new Vector2(Mathf.Clamp(value.x, 0f, 1f), Mathf.Clamp(value.y, 0f, 1f));

            //radialMesh.Origin = origin;

            //
            MarkDirtyRepaint();
        }
    }


    [UxmlAttribute, Range(0f, 360f)]
    public float Value
    {
        get => fillValue;
        set
        {
            this.fillValue = Mathf.Clamp(value, 0f, 360f);
            //
            MarkDirtyRepaint();
        }
    }

    // TODO: notify the mesh if the triscount or origin have changed.

    // TODO: notify the mesh when our size has changed.



    // CONSTRUCTOR
    public RadialElement() : base()
    {
        AddToClassList(ussClassName);



        radialMesh = new RadialMeshQuarter();



        RegisterCallback<CustomStyleResolvedEvent>(e => CustomStylesResolved(e));
        generateVisualContent += context => GenerateVisualContent(context);
    }



    // METHODS


    static void CustomStylesResolved(CustomStyleResolvedEvent e)
    {
        RadialElement element = (RadialElement)e.currentTarget;
        element.UpdateCustomStyles();
    }

    void UpdateCustomStyles()
    {
        //radialMesh.NumSides = TrisCount;
        //radialMesh.Origin = origin;

        Debug.Log("In UpdateCustomStyles");
        

        if (radialMesh.IsDirty)
        {
            MarkDirtyRepaint();
        }
        
    }


    protected void SetNextVertexForAngle(MeshWriteData meshWriteData, Vector2 rectDims, Vector3 posOrigin, Vector2 uvOrigin, float theta, Color tint)
    {
        float x = Mathf.Cos(theta);
        float y = Mathf.Sin(theta);

        float xPos = rectDims.x * x;
        float yPos = rectDims.y * y;

        float xUV = origin.x + x;
        float yUV = origin.y - y;

        meshWriteData.SetNextVertex(new Vertex()
        {
            position = posOrigin + new Vector3(xPos, yPos, 0),
            uv = new Vector2(xUV, yUV),
            tint = tint
        });
    }

    protected void GenerateVisualContent(MeshGenerationContext context)
    {
        if (fillValue > 0)
        {
            // Mesh
            //radialMesh.NumSides = TrisCount;
            radialMesh.Size = contentRect.size;
            //radialMesh.Origin = origin;
            radialMesh.Colour = Color.white;
            radialMesh.FillValue = fillValue;

            radialMesh.UpdateMesh();

            MeshWriteData meshWriteData = context.Allocate(radialMesh.vertices.Length, radialMesh.indices.Length, image);
            meshWriteData.SetAllVertices(radialMesh.vertices);
            meshWriteData.SetAllIndices(radialMesh.indices);
        }


        //// Prev the origin
        //var painter = context.painter2D;
        //painter.lineWidth = 10.0f;
        //painter.lineCap = LineCap.Butt;

        //painter.strokeColor = Color.black;
        //painter.BeginPath();
        //painter.Arc(new Vector2(origin.x * contentRect.width, origin.y * contentRect.height), 5f, 0f, 360f);
        //painter.Stroke();
    }
}
