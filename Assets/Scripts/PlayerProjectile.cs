using UnityEngine;

public class PlayerProjectile : MonoBehaviour
{
    private float direction = 1f;
    private float speed = 12f;
    private int damage = 5;
    private float life = 2f;

    private static Sprite defaultSprite;

    public void Init(float dir, float spd, int dmg, Sprite customSprite = null)
    {
        direction = dir >= 0f ? 1f : -1f;
        speed = spd;
        damage = dmg;

        var sr = gameObject.AddComponent<SpriteRenderer>();
        sr.sprite = customSprite != null ? customSprite : GetDefaultSprite();
        sr.sortingOrder = 15;

        var col = gameObject.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.25f;

        var rb = gameObject.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
    }

    void Update()
    {
        transform.position += Vector3.right * (direction * speed * Time.deltaTime);
        transform.Rotate(0f, 0f, -direction * 540f * Time.deltaTime);
        life -= Time.deltaTime;
        if (life <= 0f) Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController2D>() != null) return;
        var target = other.GetComponentInParent<IDamageable>();
        if (target != null)
        {
            target.TakeDamage(damage);
            Destroy(gameObject);
        }
    }

    static Sprite GetDefaultSprite()
    {
        if (defaultSprite != null) return defaultSprite;
        const int size = 32;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float r = size * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r));
                if (d < r - 3f) tex.SetPixel(x, y, new Color(1f, 0.85f, 0.2f, 1f));
                else if (d < r - 1f) tex.SetPixel(x, y, new Color(0.85f, 0.45f, 0.05f, 1f));
                else tex.SetPixel(x, y, Color.clear);
            }
        }
        tex.Apply();
        defaultSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 64f);
        return defaultSprite;
    }
}
