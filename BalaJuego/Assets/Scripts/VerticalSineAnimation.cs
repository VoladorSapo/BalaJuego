using UnityEngine;

public class VerticalSineAnimation : MonoBehaviour
{
   
    [SerializeField] private Transform spriteTransform;
    [SerializeField] private float upwardAmplitude = .2f;
    [SerializeField] private float downwardAmplitude = .05f;
    [SerializeField] private float frequency = 2f;
    public bool animated = true;
    private Vector3 initialPos;

    void Start()
    {
        initialPos = spriteTransform.localPosition;
    }
    void Update()
    {
        if (animated) AnimateSine();
    }

    void AnimateSine()
    {
        float totalAmplitude = (upwardAmplitude + downwardAmplitude) / 2f;
        float centerOffset = (upwardAmplitude - downwardAmplitude) / 2f;

        float rawSine = Mathf.Sin(Time.time * frequency);
        float newY = initialPos.y + centerOffset + (rawSine * totalAmplitude);

        spriteTransform.localPosition = new Vector3(initialPos.x, newY, initialPos.z);
    }

    public void Play()
    {
        animated = true;
    }

    public void Stop()
    {
        animated = false;
    }
}
