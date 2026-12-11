using Quille;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class UIToolkit_NeedsUI_Tester : MonoBehaviour
{
    // VARIABLES
    [SerializeField] protected Gradient colourGradient;
    [SerializeField] protected Person_NeedController targetNeedController;

    protected VisualElement needBar;



    // METHODS
    void OnEnable() => GetComponent<PanelRenderer>().RegisterUIReloadCallback(OnUIReload);
    void OnDisable() => GetComponent<PanelRenderer>().UnregisterUIReloadCallback(OnUIReload);

    void OnUIReload(PanelRenderer pr, VisualElement root)
    {
        needBar = root.Q<VisualElement>("basic-need-bar");
        Debug.Log(needBar);

        if (targetNeedController != null && targetNeedController.MyBasicNeeds.Length > 0)
        {
            BasicNeed targetNeed = targetNeedController.MyBasicNeeds[0];
            Debug.Log(targetNeed);

            needBar.dataSource = targetNeed;
        }

        foreach (BindingInfo binding in needBar.GetBindingInfos())
        {
            Debug.Log(binding);
        }
    }
}
