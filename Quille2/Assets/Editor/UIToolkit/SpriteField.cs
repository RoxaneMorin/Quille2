using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

[UxmlElement]
public partial class SpriteField : BaseField<Sprite>
{
    // VARIABLES
    public new static readonly string ussClassName = "sprite-field";
    public static readonly string spriteBackgroundUssClassName = ussClassName + "__background";
    public static readonly string spritePreviewUssClassName = ussClassName + "__preview";
    public static readonly string spriteObjectFieldUssClassName = ussClassName + "__object-field";

    private readonly VisualElement _spriteBackground;
    private readonly VisualElement _spritePreview;
    private readonly ObjectField _spriteObjectField;


    // UXML ATTRIBUTES
    [UxmlAttribute("label")]
    private string labelOverride
    {
        get
        {
            if (_spriteObjectField != null)
            {
                return _spriteObjectField.label;
            }
            else
            {
                return string.Empty;
            }
        }
        set
        {
            if (_spriteObjectField != null)
            {
                _spriteObjectField.label = value;
            }
        }
    }



    // CONSTRUCTORS
    public SpriteField() : this(string.Empty) { }

    public SpriteField(string label) : this(label, new VisualElement()) { }

    private SpriteField(string label, VisualElement visualInput) : base(label, visualInput)
    {
        AddToClassList(ussClassName);

        // General style
        this.style.flexDirection = FlexDirection.Column;
        this.style.alignItems = Align.Stretch;
        this.style.alignContent = Align.Center;

        // Sprite preview background
        _spriteBackground = visualInput;
        _spriteBackground.AddToClassList(spriteBackgroundUssClassName);

        _spriteBackground.style.aspectRatio = 1f;
        _spriteBackground.style.backgroundPositionX = new BackgroundPosition(BackgroundPositionKeyword.Center);
        _spriteBackground.style.backgroundPositionY = new BackgroundPosition(BackgroundPositionKeyword.Center);
        _spriteBackground.style.backgroundRepeat = new BackgroundRepeat(Repeat.NoRepeat, Repeat.NoRepeat);
        _spriteBackground.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Contain);

        // Sprite preview proper
        _spritePreview = new VisualElement();
        _spritePreview.AddToClassList(spritePreviewUssClassName);

        // Object field
        _spriteObjectField = new ObjectField(label) { objectType = typeof(Sprite), allowSceneObjects = false };
        _spriteObjectField.AddToClassList(spriteObjectFieldUssClassName);
        _spriteObjectField.RegisterValueChangedCallback(ev => { value = ev.newValue as Sprite; });

        _spriteObjectField.style.marginLeft = _spriteObjectField.style.marginRight = _spriteObjectField.style.marginBottom = 0f;
        _spriteObjectField.style.marginTop = EditorGUIUtility.standardVerticalSpacing;

        // Composition
        this.Add(_spriteBackground);
        _spriteBackground.Add(_spritePreview);
        this.Add(_spriteObjectField);
    }


    // METHODS
    public override void SetValueWithoutNotify(Sprite newValue)
    {
        base.SetValueWithoutNotify(newValue);
        _spriteObjectField.SetValueWithoutNotify(newValue);

        _spritePreview.style.backgroundImage = (newValue != null) ? Background.FromSprite(newValue) : StyleKeyword.None;
    }
}