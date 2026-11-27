#region

using Cysharp.Threading.Tasks;
using UndergroundBusinessGame.Gameplay;
using UndergroundBusinessGame.Services;
using Unity.Netcode;
using UnityEngine;

#endregion

namespace UndergroundBusinessGame.Core
{
    public class GameBootstrapper : MonoBehaviour
    {
        public static DependencyContainer Container { get; private set; }

        [SerializeField] private AppConfigSO appConfig;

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
            SetupGameplayServices();

            StartGameAsync().Forget();
        }

        private void SetupGameplayServices()
        {
            var boardConfig = appConfig.BoardConfig;
            if (boardConfig == null)
            {
                Debug.LogError("[Bootstrapper] BoardConfig is not assigned in AppConfig!");
                return;
            }

            ICellFactory cellFactory = new CellFactory(boardConfig.CellPrefab);
            Container.Register(cellFactory);

            IBoardService boardService = new BoardService(boardConfig, cellFactory);
            Container.Register(boardService);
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

            IBoardService boardService = Container.Resolve<IBoardService>();
            boardService.GenerateBoard();
        }

        private void SetupEnvironment()
        {
            if (appConfig.CameraPrefab != null)
            {
                GameObject cameraInstance = Instantiate(appConfig.CameraPrefab);
                cameraInstance.name = "[MAIN_CAMERA]";
                DontDestroyOnLoad(cameraInstance);
            }
            else
            {
                Debug.LogError("[Bootstrapper] Camera prefab is not assigned in AppConfig!");
            }

            if (appConfig.LightPrefab != null)
            {
                GameObject lightInstance = Instantiate(appConfig.LightPrefab);
                lightInstance.name = "[DIRECTIONAL_LIGHT]";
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
                networkInstance.name = "[NETWORK_MANAGER]";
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