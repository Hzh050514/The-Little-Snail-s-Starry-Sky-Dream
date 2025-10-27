using UnityEngine;
using UnityEngine.SceneManagement; // 引入场景管理命名空间

public class SceneLoader : MonoBehaviour
{
    // 这个方法将在按钮被点击时调用
    public void LoadNextScene()
    {
        // 获取当前场景的索引（编号），然后加1，加载下一个场景
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        SceneManager.LoadScene(nextSceneIndex);
    }
}