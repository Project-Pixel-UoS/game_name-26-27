using UnityEngine;
using UnityEngine.U2D;


/// <summary>
/// Manages and displays the background of rooms
/// </summary>
/// <remarks>
/// Maintained by: Bailey Stewart
/// </remarks>
public class DisplayRoomBackground : MonoBehaviour
{

    // Fix enemies being displayed under the stuff lowk
    private SpriteRenderer spriteRenderer; // renders background
    private Camera cam;

    /// <summary>
    /// Generate Sprite Renderer components on instantiation
    /// Access camera reference
    /// </summary>
    public void Awake()
    {
        cam = Camera.main;

        GameObject spriteRendererGO = new GameObject("Background");
        spriteRendererGO.transform.SetParent(transform, false);

        spriteRenderer = spriteRendererGO.AddComponent<SpriteRenderer>();
        spriteRenderer.sortingLayerName = "Background";
        spriteRenderer.sortingOrder = -100;
    }

    /// <summary>
    /// Called if an image is provided
    /// Updates the image of the background renderer
    /// </summary>
    /// <param name="image"></param>
    public void SetImage(Sprite image)
    {
        // Debug.Log("Setting Image");

        spriteRenderer.sprite = image;

        Fit();
    }

    /// <summary>
    /// Update the scaling of the renderer to fit the smallest axis to the screen size.
    /// E.g If the image is taller than it is wide, it will be scaled so that the horizontal
    /// width matches the width of the viewable screen.
    /// </summary>
    private void Fit()
    {
        float camHeight = cam.orthographicSize * 2f;
        float camWidth = camHeight * cam.aspect;

        // Sprite size in world units at scale 1
        Vector2 spriteSize = spriteRenderer.sprite.bounds.size;

        // Pick the larger ratio so both axes are covered; one axis may overflow
        float scale = Mathf.Max(camWidth / spriteSize.x, camHeight / spriteSize.y);

        Transform bg = spriteRenderer.transform;
        bg.localScale = new Vector3(scale, scale, 1f); // uniform, so aspect ratio is preserved

        // Centre on the camera (keep the sprite's own z)
        Vector3 camPos = cam.transform.position;
        bg.position = new Vector3(camPos.x, camPos.y, bg.position.z);
    }

    
}
