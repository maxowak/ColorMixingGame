using UnityEngine;

public class BrushScript : MonoBehaviour
{
    public Color brushColor;
    public float brushSize;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        brushSize = 0.01f;
        brushColor = Color.white;
        brushColor.a = 0.0f;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Clear()
    {
        brushColor = Color.white;
        brushColor.a = 0.0f;
    }
}
