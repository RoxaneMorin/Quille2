using QuilleUI;
using Unity.Properties;
using UnityEngine;
using UnityEngine.UIElements;

[UxmlElement]
public partial class FoldingPanelElement : VisualElement
{
    // VARIABLES
    public new static readonly string ussClassName = "folding-panel-element";
    public static readonly string backgroundUssClassName = ussClassName + "__background";
    public static readonly string contentAreaUssClassName = ussClassName + "__content-area";
    public static readonly string buttonUssClassName = ussClassName + "__button";
    public static readonly string dragGripUssClassName = ussClassName + "__drag-grip";

    protected readonly VisualElement _background;
    protected readonly VisualElement _contentArea;
    protected readonly Button _button;
    protected readonly VisualElement _dragGrip;

    [SerializeField, DontCreateProperty] protected HorizontalDirection layoutDirection; 
    [SerializeField, DontCreateProperty] protected float widthPercentageWhileOpen = 30;
    [SerializeField, DontCreateProperty] protected bool isOpen = true;

    protected bool isBeingDragged;


    // UXML ATTRIBUTES
    [UxmlAttribute, CreateProperty] public HorizontalDirection LayoutDirection
    {
        get => layoutDirection;
        set
        {
            if (value != layoutDirection)
            {
                layoutDirection = value;
                UpdateLayoutDirection();
            }
        }
    }
    [UxmlAttribute, CreateProperty, Range(10f, 90f)] public float WidthPercentageWhileOpen
    {
        get => widthPercentageWhileOpen;
        set
        {
            widthPercentageWhileOpen = Mathf.Clamp(value, 10f, 100f);

            if (isOpen)
            {
                this.style.width = Length.Percent(widthPercentageWhileOpen);
            }
        }
    }
    [UxmlAttribute, CreateProperty] public bool IsOpen
    {
        get => isOpen;
        set
        {
            if (value != isOpen)
            {
                isOpen = value;
                ToggleOpen();
            }
        }
    }



    // CONSTRUCTOR
    public FoldingPanelElement() : base()
    {
        AddToClassList(ussClassName);

        this.style.flexGrow = 1;
        this.style.width = Length.Percent(widthPercentageWhileOpen);

        // Background
        _background = new VisualElement();
        _background.name = "FoldingPanel_Background";
        _background.AddToClassList(backgroundUssClassName);

        _background.style.flexGrow = 1;

        // Content area
        _contentArea = new VisualElement();
        _contentArea.name = "FoldingPanel_ContentArea";
        _contentArea.AddToClassList(contentAreaUssClassName);

        _contentArea.style.flexGrow = 1;

        // Button
        _button = new Button();
        _button.name = "FoldingPanel_Button";
        _button.AddToClassList(buttonUssClassName);

        _button.RegisterCallback<ClickEvent>(OnButtonClicked);

        // Drag arrow/area
        _dragGrip = new VisualElement();
        _dragGrip.name = "FoldingPanel_DragGrip";
        _dragGrip.AddToClassList(dragGripUssClassName);

        _dragGrip.style.width = 30f;
        _dragGrip.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Contain);
        _dragGrip.style.backgroundRepeat = new BackgroundRepeat(Repeat.NoRepeat, Repeat.NoRepeat);
        _dragGrip.style.backgroundPositionX = new BackgroundPosition(BackgroundPositionKeyword.Center);
        _dragGrip.style.backgroundPositionY = new BackgroundPosition(BackgroundPositionKeyword.Center);

        _dragGrip.RegisterCallback<PointerDownEvent>(OnDragGripped);
        _dragGrip.RegisterCallback<PointerUpEvent>(OnDragReleased);
        _dragGrip.RegisterCallback<PointerMoveEvent>(OnTryDrag);


        // Composition
        this.Add(_background);
        _background.Add(_contentArea);
        _background.Add(_button);
        this.Add(_dragGrip);

        // Visual updates;
        UpdateLayoutDirection();
        ToggleOpen();
    }



    // METHODS
    protected void UpdateLayoutDirection()
    {
        if (layoutDirection == HorizontalDirection.Right)
        {
            this.style.flexDirection = FlexDirection.RowReverse;
            this.style.alignSelf = Align.FlexEnd;
            _background.style.flexDirection = FlexDirection.RowReverse;

            _button.AddToClassList("layout-right");
            _dragGrip.AddToClassList("layout-right");
        }
        else
        {
            this.style.flexDirection = FlexDirection.Row;
            this.style.alignSelf = Align.FlexStart;
            _background.style.flexDirection = FlexDirection.Row;

            _button.RemoveFromClassList("layout-right");
            _dragGrip.RemoveFromClassList("layout-right");
        }
    }

    protected void ToggleOpen()
    {
        if (isOpen)
        {
            _button.RemoveFromClassList("layout-closed");

            this.style.width = Length.Percent(widthPercentageWhileOpen);
            this.style.alignItems = Align.Stretch;

            _contentArea.style.display = DisplayStyle.Flex;
            _dragGrip.style.display = DisplayStyle.Flex;
        }
        else
        {
            _button.AddToClassList("layout-closed");

            this.style.width = StyleKeyword.Auto;
            this.style.alignItems = Align.FlexStart;

            _contentArea.style.display = DisplayStyle.None;
            _dragGrip.style.display = DisplayStyle.None;
        }
    }

    // Event listeners
    protected void OnButtonClicked(ClickEvent evt)
    {
        isOpen = !isOpen;
        ToggleOpen();
    }

    protected void OnDragGripped(PointerDownEvent evt)
    {
        isBeingDragged = true;
    }
    protected void OnDragReleased(PointerUpEvent evt)
    {
        isBeingDragged = false;
    }
    protected void OnTryDrag(PointerMoveEvent evt)
    {
        if (isBeingDragged)
        {
            Debug.Log($"Hello being dragged: {evt.deltaPosition}");
        }
    }
}
