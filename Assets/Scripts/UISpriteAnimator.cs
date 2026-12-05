using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class UISpriteAnimator : MonoBehaviour
{
    [SerializeField] private Sprite[] frames;
    [SerializeField] private float fps = 5f;
    [SerializeField] private bool useUnscaledTime = true;

    private Image _image;
    private float _timer;
    private int _index;

    private void Awake()
    {
        _image = GetComponent<Image>();
    }

    private void OnEnable()
    {
        _timer = 0f;
        _index = 0;
        if (_image != null && frames != null && frames.Length > 0)
            _image.sprite = frames[0];
    }

    public void SetFrames(Sprite[] newFrames, float newFps = 5f)
    {
        frames = newFrames;
        fps = Mathf.Max(0.1f, newFps);
        _index = 0;
        _timer = 0f;
        if (_image == null) _image = GetComponent<Image>();
        if (_image != null && frames != null && frames.Length > 0)
            _image.sprite = frames[0];
    }

    private void Update()
    {
        if (frames == null || frames.Length <= 1 || _image == null) return;

        float dt = useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
        _timer += dt;
        float frameDuration = 1f / Mathf.Max(0.1f, fps);

        if (_timer >= frameDuration)
        {
            _timer -= frameDuration;
            _index = (_index + 1) % frames.Length;
            _image.sprite = frames[_index];
        }
    }
}
