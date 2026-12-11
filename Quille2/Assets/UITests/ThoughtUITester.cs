using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(PanelRenderer))]
public class ThoughtUITester : MonoBehaviour
{
    // VARIABLES
    [SerializeField] VisualTreeAsset listEntryTemplate;

    [SerializeField] Quille.Person_Mindspace targetMindspace;



    // METHODS
    private void OnEnable()
    {
        GetComponent<PanelRenderer>().RegisterUIReloadCallback(OnUIReload);
    }
    void OnDisable()
    {
        GetComponent<PanelRenderer>().UnregisterUIReloadCallback(OnUIReload);
    }

    void OnUIReload(PanelRenderer renderer, VisualElement rootElement, int version)
    {
        if (targetMindspace != null)
        {
            var thoughtListController = new ThoughtListController();
            thoughtListController.Init(rootElement, listEntryTemplate, targetMindspace.MyThoughts);
        }
    }
}
