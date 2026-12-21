using UnityEngine;

namespace Util
{
    public class SceneMover : MonoBehaviour
    {
        public static void ToConfigScene()
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("ConfigScene");
        }

        public static void ToConversationScene()
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("SampleScene");
        }
    }
}
