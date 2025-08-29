using System.ComponentModel;
using TMPro;
using UnityEngine;

public class Item : MonoBehaviour
{
    public Vector2Int cell = new Vector2Int(0,0);
    public Vector2Int originalCell = new Vector2Int(0,0);
    public int value = 1;
    public bool isGood = false;
    public Animation animation;

    private void Start()
    {
        animation = transform.Find("Container").Find("ItemModel").GetComponentInChildren<Animation>();
        
        
    }
    public void setValue(int newValue)
    {
        value = newValue;
        setTextMesh();
    }
 
    public void setTextMesh()
    {
        TextMeshPro tmp = GetComponentInChildren<TextMeshPro>();
        tmp.text = value.ToString();
        if(value == 6 || value == 9)
        {
            tmp.fontStyle = FontStyles.Underline;
        }
    }
}
