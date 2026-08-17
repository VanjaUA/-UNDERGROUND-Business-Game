using Cysharp.Threading.Tasks;
using UndergroundBusinessGame.Services;
using Unity.Netcode;
using UnityEngine;

namespace UndergroundBusinessGame.Core
{
    public class GameBootstrapper : MonoBehaviour
    {
        public static DependencyContainer Container { get; private set; }

        [SerializeField] private AppConfig appConfig;

        private void Awake()
        {
            if (Container != null)
            {
                Destroy(gameObject);
                return;
            }

            if (appConfig == null)
            {
                Debug.LogError("[Bootstrapper] AppConfig is missing!");
                return;
            }

            DontDestroyOnLoad(gameObject);
            InitializeApp();
        }

        private void InitializeApp()
        {
            Container = new DependencyContainer();

            ISceneLoadService sceneLoader = new SceneLoadService();
            Container.Register(sceneLoader);

            SetupEnvironment();
            SetupNetwork();

            StartGameAsync().Forget();
        }

        private async UniTaskVoid StartGameAsync()
        {
            ISceneLoadService sceneLoader = Container.Resolve<ISceneLoadService>();
            await sceneLoader.LoadSceneAsync(SceneName.GameScene);

            if (Application.isEditor && !NetworkManager.Singleton.IsHost && !NetworkManager.Singleton.IsClient)
            {
                if (!NetworkManager.Singleton.StartHost())
                {
                    Debug.LogError("[Bootstrapper] Failed to start Host.");
                }
            }
        }

        private void SetupEnvironment()
        {
            if (appConfig.CameraPrefab != null)
            {
                GameObject cameraInstance = Instantiate(appConfig.CameraPrefab);
                DontDestroyOnLoad(cameraInstance);
            }
            else
            {
                Debug.LogError("[Bootstrapper] Camera prefab is not assigned in AppConfig!");
            }

            if (appConfig.LightPrefab != null)
            {
                GameObject lightInstance = Instantiate(appConfig.LightPrefab);
                DontDestroyOnLoad(lightInstance);
            }
            else
            {
                Debug.LogError("[Bootstrapper] Light prefab is not assigned in AppConfig!");
            }
        }

        private void SetupNetwork()
        {
            GameObject prefab = appConfig.NetworkManagerPrefab;
            if (prefab != null)
            {
                GameObject networkInstance = Instantiate(prefab);
                DontDestroyOnLoad(networkInstance);

                NetworkManager networkManager = networkInstance.GetComponent<NetworkManager>();
                if (networkManager != null)
                {
                    Container.Register(networkManager);
                }
                else
                {
                    Debug.LogError("[Bootstrapper] NetworkManager component is missing on the prefab!");
                }
            }
            else
            {
                Debug.LogError("[Bootstrapper] NetworkManager prefab is not assigned in AppConfig!");
            }
        }
    }
}
