using UnityEngine;

[CreateAssetMenu(menuName ="Game/ClipData")]
public class ClipData : ScriptableObject
{
    public string AnimationId;
    public string AnimationMessage;
    public float Duration = 2;
    public AudioClip AudioClip;
}