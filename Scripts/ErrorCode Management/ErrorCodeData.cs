using UnityEngine;

namespace ArcadeLX.Manager
{
    [CreateAssetMenu(menuName = "ArcadeLX/ErroCode",fileName = "ErrorCodeData")]
    public class ErrorCodeData : ScriptableObject
    {
        public int ErrorCode;
        public string ErrorCodeTitle;
        public string ErrorCodeMessage;
    }

}