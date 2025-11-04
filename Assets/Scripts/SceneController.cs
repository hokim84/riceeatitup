using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : Singleton<SceneController>
{
    // 씬 전환 이벤트
    public event Action<string> OnSceneLoadStarted;
    public event Action<Scene> OnSceneLoadCompleted;
    public event Action<Scene> OnSceneUnloadStarted;
    public event Action<Scene> OnSceneUnloadCompleted;
    
    // 씬 전환 진행률 이벤트
    public event Action<float> OnSceneLoadProgress;

    protected override void Awake()
    {
        base.Awake();
        
        // Unity SceneManager 이벤트 구독
        SceneManager.sceneLoaded += HandleSceneLoaded;
        SceneManager.sceneUnloaded += HandleSceneUnloaded;
    }

    private void OnDestroy()
    {
        // 이벤트 구독 해제
        SceneManager.sceneLoaded -= HandleSceneLoaded;
        SceneManager.sceneUnloaded -= HandleSceneUnloaded;
    }

    /// <summary>
    /// 씬을 이름으로 동기 로드
    /// </summary>
    public void LoadScene(string sceneName)
    {
        OnSceneLoadStarted?.Invoke(sceneName);
        SceneManager.LoadScene(sceneName);
    }

    /// <summary>
    /// 씬을 빌드 인덱스로 동기 로드
    /// </summary>
    public void LoadScene(int sceneBuildIndex)
    {
        OnSceneLoadStarted?.Invoke(SceneManager.GetSceneByBuildIndex(sceneBuildIndex).name);
        SceneManager.LoadScene(sceneBuildIndex);
    }

    /// <summary>
    /// 다음 씬 로드
    /// </summary>
    public void LoadNextScene()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex + 1;
        
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            LoadScene(nextSceneIndex);
        }
        else
        {
            Debug.LogWarning("다음 씬이 존재하지 않습니다.");
        }
    }

    /// <summary>
    /// 이전 씬 로드
    /// </summary>
    public void LoadPreviousScene()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int previousSceneIndex = currentSceneIndex - 1;
        
        if (previousSceneIndex >= 0)
        {
            LoadScene(previousSceneIndex);
        }
        else
        {
            Debug.LogWarning("이전 씬이 존재하지 않습니다.");
        }
    }

    /// <summary>
    /// 씬을 비동기로 로드
    /// </summary>
    public void LoadSceneAsync(string sceneName, Action onComplete = null)
    {
        StartCoroutine(LoadSceneAsyncCoroutine(sceneName, onComplete));
    }

    /// <summary>
    /// 씬을 비동기로 로드
    /// </summary>
    public void LoadSceneAsync(int sceneBuildIndex, Action onComplete = null)
    {
        StartCoroutine(LoadSceneAsyncCoroutine(sceneBuildIndex, onComplete));
    }

    /// <summary>
    /// 현재 씬 다시 로드
    /// </summary>
    public void ReloadCurrentScene()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        LoadScene(currentScene.name);
    }

    /// <summary>
    /// 씬을 Additive 모드로 로드
    /// </summary>
    public void LoadSceneAdditive(string sceneName, Action onComplete = null)
    {
        StartCoroutine(LoadSceneAdditiveCoroutine(sceneName, onComplete));
    }

    /// <summary>
    /// 씬 언로드
    /// </summary>
    public void UnloadScene(string sceneName, Action onComplete = null)
    {
        StartCoroutine(UnloadSceneCoroutine(sceneName, onComplete));
    }

    // 비동기 씬 로드 코루틴
    private IEnumerator LoadSceneAsyncCoroutine(string sceneName, Action onComplete)
    {
        OnSceneLoadStarted?.Invoke(sceneName);
        
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        
        while (!asyncLoad.isDone)
        {
            OnSceneLoadProgress?.Invoke(asyncLoad.progress);
            yield return null;
        }
        
        onComplete?.Invoke();
    }

    // 비동기 씬 로드 코루틴 (인덱스)
    private IEnumerator LoadSceneAsyncCoroutine(int sceneBuildIndex, Action onComplete)
    {
        string sceneName = System.IO.Path.GetFileNameWithoutExtension(
            SceneUtility.GetScenePathByBuildIndex(sceneBuildIndex));
        OnSceneLoadStarted?.Invoke(sceneName);
        
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneBuildIndex);
        
        while (!asyncLoad.isDone)
        {
            OnSceneLoadProgress?.Invoke(asyncLoad.progress);
            yield return null;
        }
        
        onComplete?.Invoke();
    }

    // Additive 모드로 씬 로드 코루틴
    private IEnumerator LoadSceneAdditiveCoroutine(string sceneName, Action onComplete)
    {
        OnSceneLoadStarted?.Invoke(sceneName);
        
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
        
        while (!asyncLoad.isDone)
        {
            OnSceneLoadProgress?.Invoke(asyncLoad.progress);
            yield return null;
        }
        
        onComplete?.Invoke();
    }

    // 씬 언로드 코루틴
    private IEnumerator UnloadSceneCoroutine(string sceneName, Action onComplete)
    {
        Scene scene = SceneManager.GetSceneByName(sceneName);
        
        if (scene.isLoaded)
        {
            OnSceneUnloadStarted?.Invoke(scene);
            
            AsyncOperation asyncUnload = SceneManager.UnloadSceneAsync(sceneName);
            
            while (!asyncUnload.isDone)
            {
                yield return null;
            }
            
            onComplete?.Invoke();
        }
        else
        {
            Debug.LogWarning($"씬 '{sceneName}'이 로드되어 있지 않습니다.");
        }
    }

    // Unity SceneManager 이벤트 핸들러
    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        OnSceneLoadCompleted?.Invoke(scene);
        Debug.Log($"씬 로드 완료: {scene.name}");
    }

    private void HandleSceneUnloaded(Scene scene)
    {
        OnSceneUnloadCompleted?.Invoke(scene);
        Debug.Log($"씬 언로드 완료: {scene.name}");
    }

    /// <summary>
    /// 현재 활성 씬 이름 반환
    /// </summary>
    public string GetCurrentSceneName()
    {
        return SceneManager.GetActiveScene().name;
    }

    /// <summary>
    /// 현재 활성 씬 빌드 인덱스 반환
    /// </summary>
    public int GetCurrentSceneIndex()
    {
        return SceneManager.GetActiveScene().buildIndex;
    }
}

