using UnityEngine;

public abstract class SceneBase : MonoBehaviour
{
    public void ChangeScene(string sceneName)
    {
        //loading 등
        SceneController.Instance.LoadScene(sceneName);
    }
}