using UnityEngine;
using UnityEngine.SceneManagement;
namespace IL6
{
    public sealed class LoadingEntryFade : MonoBehaviour
    {
        private string _scene;
        private float _elapsed,_duration;
        private bool _loaded;
        public float Opacity=>_loaded?1-Mathf.SmoothStep(0,1,_elapsed/_duration):1;
        public static void Begin(string scene,float seconds)
        {
            var go=new GameObject("__LoadingSceneFade");DontDestroyOnLoad(go);
            var fade=go.AddComponent<LoadingEntryFade>();fade._scene=scene;fade._duration=Mathf.Max(.01f,seconds);
            SceneManager.sceneLoaded+=fade.OnSceneLoaded;
        }
        private void OnSceneLoaded(Scene scene,LoadSceneMode mode){if(scene.name==_scene){_loaded=true;_elapsed=0;}}
        private void Update(){if(!_loaded)return;_elapsed+=Time.unscaledDeltaTime;if(_elapsed>=_duration)Destroy(gameObject);}
        private void OnDestroy(){SceneManager.sceneLoaded-=OnSceneLoaded;}
        private void OnGUI()
        {
            var matrix=GUI.matrix;var color=GUI.color;int depth=GUI.depth;
            GUI.matrix=Matrix4x4.identity;GUI.depth=-10000;GUI.color=new Color(0,0,0,Opacity);
            GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);
            GUI.matrix=matrix;GUI.color=color;GUI.depth=depth;
        }
    }
}
