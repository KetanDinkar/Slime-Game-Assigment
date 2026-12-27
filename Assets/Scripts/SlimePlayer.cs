using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class SlimePlayer : MonoBehaviour
{
    public SlimeForms forms;
    SlimeAnim current;
    float time;

    void Start() => Play(forms.idle);

    public void Play(SlimeAnim anim)
    {
        if (current == anim) return;
        current = anim;
        time = 0;
    }

    void Update()
    {
        if (current == null || current.frames.Length == 0) return;
        time += Time.deltaTime;
        int i = (int)(time * current.fps);
        i = current.loop ? i % current.frames.Length
                         : Mathf.Min(i, current.frames.Length - 1);
        GetComponent<SpriteRenderer>().sprite = current.frames[i];
    }
}