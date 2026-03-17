using UnityEngine;
using TMPro;

public class ColorPickerScript : MonoBehaviour
{
    public BrushScript bs;
    public Color myColor;
    public SpriteRenderer currentColorSpriteRenderer;
    public TMP_Text colorText;
    public WorkspaceScript ws;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ws = GameObject.Find("Workspace").GetComponent<WorkspaceScript>();
        myColor = GetComponent<SpriteRenderer>().color;
        myColor.a = 0.0f;
        currentColorSpriteRenderer = GameObject.Find("CurrentColor").GetComponent<SpriteRenderer>();
        colorText.text = "#" + ColorUtility.ToHtmlStringRGB(myColor);
    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnMouseDown()
    {
        ws.activeColorPicker = this;
        bs.brushColor = myColor;
        Debug.Log("Current brush color:" + myColor);
        myColor.a = 1.0f;
        currentColorSpriteRenderer.color = myColor;
        myColor.a = 0.0f;
    }

    public void Reset()
    {
        currentColorSpriteRenderer.color = Color.white;
    }
}
