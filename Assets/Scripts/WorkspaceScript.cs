using UnityEngine;
using TMPro;

public class WorkspaceScript : MonoBehaviour
{
    private Color myColor, brushColor, changeColor;
    private float brushSize;
    private bool LMBPressed = false, RMBPressed = false;
    public BrushScript bs;
    public SpriteRenderer spriteRenderer;
    public GameScript gs;
    public ColorPickerScript activeColorPicker;
    public TMP_Text workspaceColorText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        activeColorPicker = GameObject.Find("ColorPicker4").GetComponent<ColorPickerScript>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        workspaceColorText.text = "#" + ColorUtility.ToHtmlStringRGB(myColor);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnMouseOver()
    {
        LMBPressed = Input.GetMouseButton(0);
        RMBPressed = Input.GetMouseButton(1);
        if (LMBPressed || RMBPressed)
        {
            if (Input.GetAxis("Mouse X") != 0 || Input.GetAxis("Mouse Y") != 0)
            {
                brushColor = bs.brushColor;
                brushSize = bs.brushSize / 20.0f;
                changeColor = brushColor * brushSize;
                if (LMBPressed)
                {
                    myColor += changeColor;
                    Debug.Log("Color added: " + changeColor);
                }
                if (RMBPressed)
                {
                    myColor -= changeColor;
                    Debug.Log("Color substracted: " + changeColor);
                }
                myColor.r = Mathf.Clamp(myColor.r, 0.0f, 1.0f);
                myColor.g = Mathf.Clamp(myColor.g, 0.0f, 1.0f);
                myColor.b = Mathf.Clamp(myColor.b, 0.0f, 1.0f);
                Debug.Log("Current workspace color:" + myColor);
                spriteRenderer.color = myColor;
                workspaceColorText.text = "#" + ColorUtility.ToHtmlStringRGB(myColor);
            }
        }
    }
    public void Clear()
    {
        if (gs.round % 2 == 1)
            myColor = Color.black;
        else
            myColor = Color.white;
        spriteRenderer.color = myColor;
        activeColorPicker = GameObject.Find("ColorPicker4").GetComponent<ColorPickerScript>();
    }
}
