#region

using UndergroundBusinessGame.Gameplay;
using UnityEngine;

#endregion

namespace UndergroundBusinessGame.Core
{
    [CreateAssetMenu(fileName = "AppConfig", menuName = "UndergroundBusinessGame/AppConfig")]
    public class AppConfigSO : ScriptableObject
    {
        [SerializeField] private GameObject networkManagerPrefab;
        [SerializeField] private GameObject cameraPrefab;
        [SerializeField] private GameObject lightPrefab;
        [SerializeField] private BoardConfigSO boardConfig;

        public GameObject NetworkManagerPrefab => networkManagerPrefab;
        public GameObject CameraPrefab => cameraPrefab;
        public GameObject LightPrefab => lightPrefab;
        public BoardConfigSO BoardConfig => boardConfig;
    }
}