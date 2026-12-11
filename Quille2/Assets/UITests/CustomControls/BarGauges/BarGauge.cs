using Unity.Properties;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

[UxmlElement]
public partial class BarGauge : BindableElement
{
    // VARIABLES
    public new static readonly string ussClassName = "bar-gauge";
    public static readonly string backgroundUssClassName = ussClassName + "__background";
    public static readonly string overlayUssClassName = ussClassName + "__overlay";
    public static readonly string fillUssClassName = ussClassName + "__fill";

    protected readonly VisualElement _background;
    protected readonly VisualElement _overlay;
    protected readonly GradientElement _fill;

    [SerializeField, DontCreateProperty] protected Scrollbar.Direction fillDirection;
    [SerializeField, DontCreateProperty] protected Gradient colourByFill;
    [SerializeField, DontCreateProperty] protected float maxValue = 100f;
    [SerializeField, DontCreateProperty] protected float minValue = 0f;
    [SerializeField, DontCreateProperty] protected float currentValue = 50f;


    
    // UXML ATTRIBUTES
    [UxmlAttribute, CreateProperty]
    public Scrollbar.Direction FillDirection
    {
        get => fillDirection;
        set
        {
            fillDirection = value;

            UpdateFillDirection();
            NotifyPropertyChanged(nameof(FillDirection));
        }
    }
    [UxmlAttribute, CreateProperty]
    public Gradient ColourByFill
    {
        get => _fill.ColourGradient;
        set
        {
            colourByFill = value;
            _fill.ColourGradient = colourByFill;

            NotifyPropertyChanged(nameof(ColourByFill));
        }
    }
    [UxmlAttribute, CreateProperty]
    public float MaxValue 
    { 
        get => maxValue;
        set
        {
            maxValue = value;

            UpdateFill(_fill.Value * 100f);
            NotifyPropertyChanged(nameof(MaxValue));
        }
    }

    [UxmlAttribute, CreateProperty]
    public float MinValue
    {
        get => minValue;
        set
        {
            minValue = value;

            UpdateFill(_fill.Value * 100f);
            NotifyPropertyChanged(nameof(MinValue));
        }
    }

    [UxmlAttribute, CreateProperty, Range(0, 100)]
    public float Value
    {
        get => currentValue;
        set
        {
            currentValue = Mathf.Clamp(value, minValue, maxValue);
            _fill.Value = Mathf.InverseLerp(minValue, maxValue, value);

            UpdateFill(_fill.Value * 100f);
            NotifyPropertyChanged(nameof(Value));
        }
    }



    // CONSTRUCTORS
    public BarGauge() : base()
    {
        AddToClassList(ussClassName);

        // TODO: use the element itself as the background?

        // Background
        _background = new VisualElement();
        _background.name = "BarGauge_Background";
        _background.AddToClassList(backgroundUssClassName);

        // Overlay
        _overlay = new VisualElement();
        _overlay.name = "BarGauge_Overlay";
        _overlay.AddToClassList(overlayUssClassName);

        // Fill
        _fill = new GradientElement();
        _fill.name = "BarGauge_Fill";
        _fill.AddToClassList(fillUssClassName);

        _fill.style.position = Position.Relative;

        // Composition
        this.Add(_background);
        _background.Add(_fill);
        _background.Add(_overlay);
    }


    // METHODS
    protected void UpdateFillDirection()
    {
        if (fillDirection == Scrollbar.Direction.BottomToTop)
        {
            _fill.style.backgroundPositionX = new BackgroundPosition(BackgroundPositionKeyword.Left);
            _fill.style.backgroundPositionY = new BackgroundPosition(BackgroundPositionKeyword.Bottom);
        }
        else if (fillDirection == Scrollbar.Direction.TopToBottom)
        {
            _fill.style.backgroundPositionX = new BackgroundPosition(BackgroundPositionKeyword.Left);
            _fill.style.backgroundPositionY = new BackgroundPosition(BackgroundPositionKeyword.Top);
        }
        else if (fillDirection == Scrollbar.Direction.RightToLeft)
        {
            _fill.style.backgroundPositionX = new BackgroundPosition(BackgroundPositionKeyword.Right);
            _fill.style.backgroundPositionY = new BackgroundPosition(BackgroundPositionKeyword.Bottom);
        }
        else
        {
            _fill.style.backgroundPositionX = new BackgroundPosition(BackgroundPositionKeyword.Left);
            _fill.style.backgroundPositionY = new BackgroundPosition(BackgroundPositionKeyword.Bottom);
        }
    }

    protected void UpdateFill(float valueAsPercentage)
    {
        if (fillDirection == Scrollbar.Direction.BottomToTop || fillDirection == Scrollbar.Direction.TopToBottom)
        {
            _fill.style.backgroundSize = new BackgroundSize(Length.Percent(100), Length.Percent(valueAsPercentage));
        }
        else
        {
            _fill.style.backgroundSize = new BackgroundSize(Length.Percent(valueAsPercentage), Length.Percent(100));
        }
    }
}
