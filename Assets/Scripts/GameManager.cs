// 2025-11-04 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : Singleton<GameManager>
{
    protected override void Awake()
    {
        base.Awake();
        
        // SceneController 이벤트 구독
        SubscribeToSceneEvents();
    }

    private void OnDestroy()
    {
        // 이벤트 구독 해제
        UnsubscribeFromSceneEvents();
    }

    private void SubscribeToSceneEvents()
    {
        SceneController.Instance.OnSceneLoadStarted += HandleSceneLoadStarted;
        SceneController.Instance.OnSceneLoadCompleted += HandleSceneLoadCompleted;
        SceneController.Instance.OnSceneLoadProgress += HandleSceneLoadProgress;
    }

    private void UnsubscribeFromSceneEvents()
    {
        if (SceneController.Instance != null)
        {
            SceneController.Instance.OnSceneLoadStarted -= HandleSceneLoadStarted;
            SceneController.Instance.OnSceneLoadCompleted -= HandleSceneLoadCompleted;
            SceneController.Instance.OnSceneLoadProgress -= HandleSceneLoadProgress;
        }
    }

    // 씬 이벤트 핸들러
    private void HandleSceneLoadStarted(string sceneName)
    {
        Debug.Log($"씬 로드 시작: {sceneName}");
        // 로딩 UI 표시 등
    }

    private void HandleSceneLoadCompleted(Scene scene)
    {
        Debug.Log($"씬 로드 완료 처리: {scene.name}");
        // 게임 초기화 등
    }

    private void HandleSceneLoadProgress(float progress)
    {
        // 로딩 진행률 업데이트
    }

    // GameManager 전용 메서드
    public void LoadNextScene()
    {
        SceneController.Instance.LoadNextScene();
    }

    public void LoadScene(string sceneName)
    {
        SceneController.Instance.LoadScene(sceneName);
    }

    public void ReloadCurrentScene()
    {
        SceneController.Instance.ReloadCurrentScene();
    }
}
