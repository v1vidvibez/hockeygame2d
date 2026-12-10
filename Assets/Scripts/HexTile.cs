using UnityEngine;

public class HexTile : MonoBehaviour
{
    public int column;
    public int row;
    public bool isSelected = false;
    public Color normalColor = new Color(1f, 1f, 1f, 0.35f);
    public Color selectedColor = new Color(0f, 0.9f, 1f, 1f);

    public void SetSelected(bool selected)
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            return;
        }

        Color activeNormal = normalColor;
        if (activeNormal.a <= 0.05f)
        {
            activeNormal = new Color(1f, 1f, 1f, 0.35f);
        }

        Color activeSelected = selectedColor;
        if (activeSelected.a <= 0.05f)
        {
            activeSelected = new Color(0f, 0.9f, 1f, 1f);
        }

        if (selected == true)
        {
            spriteRenderer.color = activeSelected;
            spriteRenderer.sortingOrder = 6;
            isSelected = true;
        }
        else if (selected == false)
        {
            spriteRenderer.color = activeNormal;
            spriteRenderer.sortingOrder = 5;
            isSelected = false;
        }
    }
}
