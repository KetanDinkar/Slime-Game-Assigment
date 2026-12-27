using UnityEngine;

[System.Serializable]
public class SlimeAnim
{
    public Sprite[] frames;
    public float fps = 8;
    public bool loop = true;
}

[CreateAssetMenu(fileName = "SlimeForms", menuName = "Slime/Forms")]
public class SlimeForms : ScriptableObject
{
    public SlimeAnim idle, move, lean, jump;
}