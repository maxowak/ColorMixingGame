using UnityEngine;

public class GoalScript : MonoBehaviour
{
    private Color newColor;
    public SpriteRenderer spriteRenderer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void RandomiseColor()
    {
        Color newColor = new Color(Random.Range(0.0f, 1.0f), Random.Range(0.0f, 1.0f), Random.Range(0.0f, 1.0f), 1.0f);
        //Color newColor = new Color(1.0f, 1.0f, 1.0f, 1.0f);
        spriteRenderer.color = newColor;
        Debug.Log("Goal color randomised to: " + newColor);
    }
}
