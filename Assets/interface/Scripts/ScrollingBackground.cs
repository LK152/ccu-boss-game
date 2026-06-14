using UnityEngine;
using UnityEngine.UI;

public class ScrollingBackground : MonoBehaviour
{
    [SerializeField] private float scrollSpeedX = 0.05f;
    [SerializeField] private float scrollSpeedY = 0.05f;
    private RawImage _rawImage;

    private void Awake()
    {
        _rawImage = GetComponent<RawImage>();
    }

    private void Update()
    {
        float aspect = (float)Screen.width / Screen.height;
        float x = Time.time * scrollSpeedX;
        float y = Time.time * scrollSpeedY;
        _rawImage.uvRect = new Rect(x, y, aspect, 1);
    }
}