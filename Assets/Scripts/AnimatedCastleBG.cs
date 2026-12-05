using UnityEngine;

public class AnimatedCastleBG : MonoBehaviour
{
    public Sprite[] frames;
    public float fps = 22f;
    [Range(1f, 1.4f)] public float extraWidth = 1.12f;
    public float verticalOffset = 0f;
    public float levelStartX = 0f;
    public float levelEndX = 45f;
    public float horizonY = -0.4f;
    public int sortingOrder = -10;

    private Camera cam;
    private SpriteRenderer sr;
    private float timer;

    void Start()
    {
        cam = Camera.main;
        var go = new GameObject("CastleBackdrop");
        go.transform.SetParent(transform, false);
        sr = go.AddComponent<SpriteRenderer>();
        sr.sortingOrder = sortingOrder;
    }

    void LateUpdate()
    {
        if (cam == null || sr == null || frames == null || frames.Length == 0) return;

        timer += Time.deltaTime * fps;
        Sprite current = frames[Mathf.FloorToInt(timer) % frames.Length];
        if (current == null) return;

        float camH = cam.orthographicSize * 2f;
        float camW = camH * cam.aspect;
        float camTop = cam.transform.position.y + cam.orthographicSize;
        float skyH = Mathf.Max(0.5f, camTop - horizonY + 0.15f);

        float spriteW = current.bounds.size.x;
        float spriteH = current.bounds.size.y;
        if (spriteW <= 0.001f || spriteH <= 0.001f) return;

        float scale = Mathf.Max((camW * extraWidth) / spriteW, skyH / spriteH);
        float tileW = spriteW * scale;
        float panRange = Mathf.Max(0f, (tileW - camW) * 0.5f);

        float t = Mathf.InverseLerp(levelStartX, levelEndX, cam.transform.position.x);
        float posX = cam.transform.position.x + Mathf.Lerp(panRange, -panRange, t);
        float posY = horizonY + skyH * 0.5f + verticalOffset;

        sr.sprite = current;
        sr.transform.localScale = new Vector3(scale, scale, 1f);
        sr.transform.position = new Vector3(posX, posY, 0f);
    }
}
