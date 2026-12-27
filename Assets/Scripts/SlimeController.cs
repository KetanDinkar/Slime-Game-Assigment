using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(SlimePlayer), typeof(SpriteRenderer))]
public class SlimeController : MonoBehaviour
{
    public float speed = 4f;
    public float jumpHeight = 2f;
    public float groundY = -2.75f;
    public float minX = -7.845195f;
    public float maxX = 7.845195f;
    public float leanOffset = -0.25f;
    public float leanTime = 0.25f;   // bigger = smoother, slower

    SlimePlayer player;
    SpriteRenderer sr;
    bool jumping;
    float jumpTime;
    float lean;   // 0 = standing, 1 = fully down

    void Start()
    {
        player = GetComponent<SlimePlayer>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        var k = Keyboard.current;
        if (k == null) return;

        float x = 0;
        if (k.leftArrowKey.isPressed) x -= 1;
        if (k.rightArrowKey.isPressed) x += 1;

        bool down = k.downArrowKey.isPressed && !jumping;
        SlimeAnim jump = player.forms.jump;

        if (!jumping && k.upArrowKey.wasPressedThisFrame)
        {
            jumping = true;
            jumpTime = 0;
            lean = 0;
            down = false;
            player.enabled = true;
            player.Play(jump);
        }

        lean = Mathf.MoveTowards(lean, down ? 1f : 0f, Time.deltaTime / leanTime);
        float y = groundY + leanOffset * Mathf.SmoothStep(0f, 1f, lean);

        if (jumping)
        {
            jumpTime += Time.deltaTime;
            float p = Mathf.Clamp01((jumpTime * jump.fps - 2f) / 4f);
            y += 4f * jumpHeight * p * (1f - p);
            if (jumpTime >= jump.frames.Length / jump.fps) jumping = false;
        }
        else if (lean > 0f)
        {
            x = 0; // no walking while leaning
            player.enabled = false;   // we pick the lean picture here
            Sprite[] f = player.forms.lean.frames;
            sr.sprite = f[Mathf.RoundToInt(lean * (f.Length - 1))];
        }
        else
        {
            player.enabled = true;
            player.Play(x != 0 ? player.forms.move : player.forms.idle);
        }

        if (x != 0) sr.flipX = x < 0;

        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x + x * speed * Time.deltaTime, minX, maxX);
        pos.y = y;
        transform.position = pos;
    }
}