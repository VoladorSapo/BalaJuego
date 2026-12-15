using UnityEngine;

public class SizeHover : ABaseHover
{
    [SerializeField] SpriteRenderer sprite;
    private MaterialPropertyBlock mpb;

    private static readonly int OutlineSizeId = Shader.PropertyToID("_OutlineSize");
    private static readonly int OutlineColorId = Shader.PropertyToID("_OutlineColor");

    [SerializeField] private Color outlineColor = Color.white;

    [SerializeField] float HoverSize;
    Vector3 regularSize = Vector3.one;
    Vector3 hoveredSize;
    

    private void Awake()
    {
        mpb = new MaterialPropertyBlock();
        SetOutline(false);
    }
    private void Start()
    {
        if (sprite.transform.parent != null)
        {
            regularSize = sprite.transform.parent.localScale;
        }
        else
        {
            regularSize = sprite.transform.localScale;
        }
        hoveredSize = new Vector3(regularSize.x * HoverSize, regularSize.y * HoverSize, regularSize.z * HoverSize);
    }
    public override void setHover(bool set)
    {
        if (sprite.transform.parent != null)
        {
            sprite.transform.parent.localScale = set ? hoveredSize : regularSize;
        }
        else
        {
            sprite.transform.localScale = set ? hoveredSize : regularSize;
        }
        SetOutline(set);
    }

    private void SetOutline(bool on)
    {
        sprite.GetPropertyBlock(mpb);               // conserva lo que ya puso el SpriteRenderer (_MainTex)
        mpb.SetColor(OutlineColorId, outlineColor);
        mpb.SetFloat(OutlineSizeId, on ? 1f : 0f);
        sprite.SetPropertyBlock(mpb);
    }
}
