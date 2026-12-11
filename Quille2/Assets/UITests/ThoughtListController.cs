using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class ThoughtListController
{
    // VARIABLES
    VisualTreeAsset listEntryTemplate;

    // 
    ListView thoughtListView;

    List<Quille.Thought> targetThoughts;




    // METHODS

    public void Init(VisualElement root, VisualTreeAsset listEntryTemplate, List<Quille.Thought> targetThoughts)
    {
        this.listEntryTemplate = listEntryTemplate;
        thoughtListView = root.Q<ListView>("thought-list");

        this.targetThoughts = targetThoughts;

        PopulateThoughtList();
    }


    void PopulateThoughtList()
    {
        thoughtListView.makeItem = () =>
        {
            var newListEntry = listEntryTemplate.Instantiate();
            var newListEntryLogic = new ThoughtDisplayController();

            newListEntry.userData = newListEntryLogic;
            newListEntryLogic.SetVisualElement(newListEntry);

            return newListEntry;
        };

        thoughtListView.bindItem = (item, index) =>
        {
            (item.userData as ThoughtDisplayController)?.SetTargetThought(targetThoughts[index]);
        };

        thoughtListView.fixedItemHeight = 80;

        thoughtListView.itemsSource = targetThoughts;
    }
}
