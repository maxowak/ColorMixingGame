using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BrushSizeButtonScript : MonoBehaviour
{
    public BrushScript bs;

    [SerializeField]
    public float mySize = 0.0f;

    private int counter;
    public TMP_Text sizeText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        counter = 2;
        Button btn = GetComponent<Button>();
        btn.onClick.AddListener(TaskOnClick);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void TaskOnClick()
    {
        counter++;
        counter %= 4;
        if (counter == 0)
        {
            bs.brushSize = 0.001f;
            sizeText.text = "x1";
            Debug.Log("Brush size changed to: " + 0.001f);
        }
        if (counter == 1)
        {
            bs.brushSize = 0.005f;
            sizeText.text = "x5";
            Debug.Log("Brush size changed to: " + 0.005f);
        }
        if (counter == 2)
        {
            bs.brushSize = 0.01f;
            sizeText.text = "x10";
            Debug.Log("Brush size changed to: " + 0.01f);
        }
        if (counter == 3)
        {
            bs.brushSize = 0.1f;
            sizeText.text = "x100";
            Debug.Log("Brush size changed to: " + 0.1f);
        }
    }
}
