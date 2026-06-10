using SLS.Core.Logging;
using UnityEngine;

namespace Manager.App
{
    public class App : MonoBehaviour
    {
        [SerializeField] private LogLevel logLevel = default;

        private IUnityLogger logger = default;

        private void Start() => Init();

        private void OnApplicationQuit() => Terminate();

        private void Init()
        {
            logger = new UnityLogger(logLevel);
        }

        private void Terminate()
        {

        }

        private void OnValidate()
        {
            
        }
    }
}