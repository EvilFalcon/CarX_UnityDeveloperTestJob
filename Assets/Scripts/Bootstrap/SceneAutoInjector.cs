using UnityEngine;
using VContainer;

namespace Bootstrap
{
    public sealed class SceneAutoInjector
    {
        private readonly IObjectResolver _resolver;

        public SceneAutoInjector(IObjectResolver resolver)
        {
            _resolver = resolver;
        }

        public void InjectScene()
        {
            foreach (var root in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
                InjectRecursive(root);
        }

        private void InjectRecursive(GameObject currentGameObject)
        {
            foreach (var monoBehaviour in currentGameObject.GetComponents<MonoBehaviour>())
            {
                if (monoBehaviour == null)
                    continue;
                
                if (monoBehaviour is IAutoInject)
                    _resolver.Inject(monoBehaviour);
            }

            for (var childIndex = 0; childIndex < currentGameObject.transform.childCount; childIndex++)
                InjectRecursive(currentGameObject.transform.GetChild(childIndex).gameObject);
        }
    }

    public interface IAutoInject { }
}

