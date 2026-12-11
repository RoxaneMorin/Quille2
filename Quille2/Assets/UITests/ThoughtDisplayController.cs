using UnityEngine;
using UnityEngine.UIElements;

public class ThoughtDisplayController
{
    VisualElement myThoughtDisplay;

    public void SetVisualElement(VisualElement visualElement)
    {
        myThoughtDisplay = visualElement; // or do we need to find it?
    }

    public void SetTargetThought(Quille.Thought thought)
    {
        myThoughtDisplay.dataSource = thought;
    }
}
