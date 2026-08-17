using Cysharp.Threading.Tasks;
using UnityEngine.SceneManagement;

namespace UndergroundBusinessGame.Services
{
    public interface ISceneLoadService
    {
        UniTask LoadSceneAsync(SceneName sceneName);
    }

    public class SceneLoadService : ISceneLoadService
    {
        public async UniTask LoadSceneAsync(SceneName sceneName)
        {
            await SceneManager.LoadSceneAsync(sceneName.ToString()).ToUniTask();
        }
    }

    public enum SceneName
    {
        BootstrapScene = 0,
        GameScene = 1
    }
}
