using UnityEngine;

namespace UndergroundBusinessGame.Core
{
    [CreateAssetMenu(fileName = "AppConfig", menuName = "UndergroundBusinessGame/AppConfig")]
    public class AppConfig : ScriptableObject
    {
        [SerializeField] private GameObject networkManagerPrefab;
        [SerializeField] private GameObject cameraPrefab;
        [SerializeField] private GameObject lightPrefab;

        public GameObject NetworkManagerPrefab => networkManagerPrefab;
        public GameObject CameraPrefab => cameraPrefab;
        public GameObject LightPrefab => lightPrefab;
    }
}
