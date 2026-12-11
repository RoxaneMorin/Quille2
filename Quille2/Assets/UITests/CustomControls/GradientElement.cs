using Unity.Properties;
using UnityEngine;
using UnityEngine.UIElements;

[UxmlElement]
public partial class GradientElement : VisualElement
{
    // VARIABLES
    public new static readonly string ussClassName = "gradient-element";

    [SerializeField, DontCreateProperty] protected Gradient colourGradient;
    [SerializeField, DontCreateProperty] protected float currentValue;


    // UXML ATTRIBUTES
    [UxmlAttribute, CreateProperty] public Gradient ColourGradient 
    {
        get => colourGradient;
        set
        {
            colourGradient = value;

            UpdateColour();
            NotifyPropertyChanged(nameof(ColourGradient));
        }
    }
    [UxmlAttribute, CreateProperty, Range(0f, 1f)] public float Value 
    {
        get => currentValue;
        set
        {
            currentValue = value;

            UpdateColour();
            NotifyPropertyChanged(nameof(Value)); ;
        }
    }



    // CONSTRUCTOR
    public GradientElement() : base()
    {
        AddToClassList(ussClassName);

        RegisterCallback<CustomStyleResolvedEvent>(OnStylesResolved);
    }


    // METHODS
    void OnStylesResolved(CustomStyleResolvedEvent e)
    {
        UpdateColour();
    }


    protected void UpdateColour()
    {
        if (colourGradient != null)
        {
            if (currentValue < 0 || currentValue > 1)
            {
                Mathf.Clamp(currentValue, 0, 1);
            }

            Color currentColour = colourGradient.Evaluate(currentValue);
            if (this.resolvedStyle.backgroundImage != null)
            {
                this.style.unityBackgroundImageTintColor = currentColour;
                this.style.backgroundColor = StyleKeyword.Initial;
            }
            else
            {
                this.style.backgroundColor = currentColour;
                this.style.unityBackgroundImageTintColor = StyleKeyword.Initial;
            }
        }
    }
}
