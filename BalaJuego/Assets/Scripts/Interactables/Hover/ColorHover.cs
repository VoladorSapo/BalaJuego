using UnityEngine;

public class ColorHover : ABaseHover
{
    [SerializeField] SpriteRenderer sprite;

    [SerializeField] Color[] colors;
   Color ogColor;

    private void Awake()
    {
        ogColor = sprite.color;
    }
    public override void setHover(bool set)
    {
        sprite.color = set ? colors[0] : ogColor;
    }
    public void resetColor() 
    {
        sprite.color = ogColor;
    }
    public void setColor(int colorIndex) 
    {
        if (colors != null && colors.Length > colorIndex) 
        {
            sprite.color = colors[colorIndex];
        }
    }
         
}