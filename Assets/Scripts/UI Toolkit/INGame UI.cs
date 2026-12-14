using UnityEngine;
using UnityEngine.UIElements;

public class INGameUI : MonoBehaviour
{
    [SerializeField] UIDocument document;
    [SerializeField] DungeonCreator dungeonCreator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        SetupButtonHandler();
        SetupSliderHandler();
    
    
    }




    private void SetupButtonHandler()
    {
        VisualElement root = document.rootVisualElement;
        //var buttons = root.Query<Button>();
        //buttons.ForEach(RegisterHandler);
        root.Q<Button>("Button1")?.RegisterCallback<ClickEvent>(MakeDungeon);

    }

    private void RegisterHandler(Button button)
    {
        button.RegisterCallback<ClickEvent>(MakeDungeon);
    }

    private void MakeDungeon(ClickEvent evt)
    {
        VisualElement root = document.rootVisualElement;
        Button button = evt.currentTarget as Button;
        if (dungeonCreator == null)
        {
            dungeonCreator = FindAnyObjectByType<DungeonCreator>();
        }
        Debug.Log(button.name);
        dungeonCreator.CreateDungeon();
        
    }

    private void SetupSliderHandler()
    {
        document.rootVisualElement.Q<SliderInt>("MaxIterationsSlider")?.RegisterValueChangedCallback(SetMaxIterations);
    }



    private void SetMaxIterations(ChangeEvent<int> evt)
    {

        if (dungeonCreator == null)
        {
            dungeonCreator = FindAnyObjectByType<DungeonCreator>();
        }


        dungeonCreator.SetIterations((int)evt.newValue);
        Debug.Log(evt.newValue);
    }
}
