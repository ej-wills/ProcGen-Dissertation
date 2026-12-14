using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class SimpleCustomEditor : EditorWindow
{
    [SerializeField]
    private VisualTreeAsset m_VisualTreeAsset = default;

    [SerializeField] DungeonCreator m_DungeonCreator;

    [MenuItem("Window/UI Toolkit/SimpleCustomEditor")]

   
    public static void ShowExample()
    {
        SimpleCustomEditor wnd = GetWindow<SimpleCustomEditor>();
        wnd.titleContent = new GUIContent("SimpleCustomEditor");
    }

    public void CreateGUI()
    {
        // Each editor window contains a root VisualElement object
        VisualElement root = rootVisualElement;

        // VisualElements objects can contain other VisualElement following a tree hierarchy.
        //VisualElement label = new Label("Generator Tools");
        //root.Add(label);

        //Button createDungeon = new Button();
        //createDungeon.name = "Create Dungeon";
        //createDungeon.text = "Re-generate Dungeon Layout";
        //root.Add(createDungeon);

        root.Add(m_VisualTreeAsset.Instantiate());


        //// Instantiate UXML
        //var visualTree = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/Scripts/UIToolkit/SimpleCustomEditor_uxml.uxml");
        //VisualElement labelFromUXML = m_VisualTreeAsset.Instantiate();
        //root.Add(labelFromUXML);

        SetupButtonHandler();
        SetupSliderHandler(); 
    }

    private void SetupButtonHandler()
    {
        VisualElement root = rootVisualElement;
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
        VisualElement root = rootVisualElement;
        Button button = evt.currentTarget as Button;
        if(m_DungeonCreator == null)
        {
            m_DungeonCreator = FindAnyObjectByType<DungeonCreator>();
        }
        Debug.Log(button.name);
        m_DungeonCreator.CreateDungeon();
    }

    private void SetupSliderHandler()
    {
        rootVisualElement.Q<SliderInt>("MaxIterationsSlider")?.RegisterValueChangedCallback(SetMaxIterations);
    }

   

    private void SetMaxIterations(ChangeEvent<int> evt)
    {
       
        if (m_DungeonCreator == null)
        {
            m_DungeonCreator = FindAnyObjectByType<DungeonCreator>();
        }

       
        m_DungeonCreator.SetIterations((int)evt.newValue);
        Debug.Log(evt.newValue);
    }
}
