using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    [Header("Parallax Settings")]
    [Tooltip("0 = moves with camera (static sky), 1 = moves with world (foreground), 0.2 - 0.8 = distant background")]
    [Range(0f, 1f)]
    public float parallaxEffect = 0.5f;

    [Tooltip("Enable if this layer has left/right clones to loop infinitely across long maps")]
    public bool infiniteLoop = true;

    [Tooltip("Exact width of ONE single tile/segment of this layer in Unity units")]
    public float textureUnitSizeX = 20f;

    private Transform cameraTransform;
    private float startPosX;

    void Start()
    {
        cameraTransform = Camera.main.transform;
        startPosX = transform.position.x;

        // Auto-detect width if a SpriteRenderer is directly on this object
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null && sr.sprite != null)
        {
            textureUnitSizeX = sr.bounds.size.x;
        }
    }

    void LateUpdate()
    {
        if (cameraTransform == null) return;

        float temp = cameraTransform.position.x * (1f - parallaxEffect);
        float distance = cameraTransform.position.x * parallaxEffect;

        transform.position = new Vector3(startPosX + distance, transform.position.y, transform.position.z);

        if (infiniteLoop && textureUnitSizeX > 0f)
        {
            if (temp > startPosX + textureUnitSizeX)
            {
                startPosX += textureUnitSizeX;
            }
            else if (temp < startPosX - textureUnitSizeX)
            {
                startPosX -= textureUnitSizeX;
            }
        }
    }
}