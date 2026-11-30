using UnityEngine;

namespace ArcadeLX.Manager {

    [CreateAssetMenu(menuName = "ArcadeLX/Tutorial/ClipData")]
    public class ClipData : ScriptableObject {
        public string AnimationId;
        public string AnimationMessage;
        public float Duration = 2;
        public AudioClip AudioClip;
    }

}