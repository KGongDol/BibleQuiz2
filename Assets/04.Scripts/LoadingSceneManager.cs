using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;

public class LoadingSceneManager : MonoBehaviour
{
    static string nextScene;

    public Image loadingChar;
    public Image loadingBar;
    public Sprite[] sprites;
    public Sprite[] scripts;
    public Image scriptImg;
    Coroutine co;

    AsyncOperationHandle<SceneInstance> loadHandle;
    private void OnApplicationPause(bool pause)
    {
        if (pause)
        {
            // 리소스 재로딩 코드 튕기지않게
            Resources.UnloadUnusedAssets();
        }
    }

    private void Awake()
    {
        Application.targetFrameRate = 60;
    }

    private void Start()
    {
        co = StartCoroutine(LoadProgressAddress());
        scriptImg.sprite = scripts[Random.Range(0, 4)];
    }

    public static void LoadScene(string sceneName)
    {
        nextScene = sceneName;
        SceneManager.LoadScene("LoadingScene");
    }

    public IEnumerator LoadProgress()
    {
        AsyncOperation op = SceneManager.LoadSceneAsync(nextScene);
        op.allowSceneActivation = false;

        float timer = 0.0f;
        int   index = 0;

        loadingChar.rectTransform.anchoredPosition = new Vector2(-400, 0);

        while (!op.isDone)
        {
            yield return null;

            if (op.progress < 0.9f)
            {
                index = (int)(op.progress / 0.15f);
                loadingBar.sprite = sprites[index];
                loadingChar.rectTransform.anchoredPosition = Vector2.Lerp(loadingChar.rectTransform.anchoredPosition, new Vector2( -400 + (index *100), 0), 20 * Time.deltaTime);
            }
            else
            {
                timer += Time.deltaTime * 3;
                index = 5 + (int)timer;
                if (index > 8)
                    index = 8;
                loadingBar.sprite = sprites[index];
                loadingChar.rectTransform.anchoredPosition = Vector2.Lerp(loadingChar.rectTransform.anchoredPosition, new Vector2(-400 + (index * 100), 0), 20 * Time.deltaTime);
                if (timer >= 4f)
                {
                    op.allowSceneActivation = true;
                    yield break;
                }
            }
        }
    }

    IEnumerator LoadProgressAddress()
    {
        Debug.Log($"[Loading] Addressables.LoadSceneAsync 시작: {nextScene}");
        loadHandle = Addressables.LoadSceneAsync(nextScene, LoadSceneMode.Single, false);

        float animTimer = 0.0f;
        float timeoutTimer = 0.0f;
        int index = 0;
        float logTimer = 0f;
        bool activating = false;

        while (true)
        {
            yield return null;
            logTimer += Time.deltaTime;
            timeoutTimer += Time.deltaTime;

            // 실패 즉시 처리
            if (loadHandle.Status == AsyncOperationStatus.Failed)
            {
                Debug.LogError($"[Loading] 로드 실패 → 로고로 복귀 | Exception={loadHandle.OperationException}");
                Addressables.Release(loadHandle);
                SceneManager.LoadScene("01.Logo");
                yield break;
            }

            // 성공 시 씬 활성화 (animTimer >= 2f 최소 연출 보장)
            if (!activating && loadHandle.Status == AsyncOperationStatus.Succeeded && animTimer >= 2f)
            {
                activating = true;
                Debug.Log("[Loading] 로드 성공 → 씬 활성화");
                loadingBar.sprite = sprites[8];
                loadingChar.rectTransform.anchoredPosition = new Vector2(-400 + (8 * 100), 0);
                yield return loadHandle.Result.ActivateAsync();
                Addressables.Release(loadHandle);
                yield break;
            }

            // 60초 타임아웃
            if (timeoutTimer >= 60f)
            {
                Debug.LogError($"[Loading] 타임아웃(60s) → 로고로 복귀 | Status={loadHandle.Status} | Progress={loadHandle.PercentComplete}");
                Addressables.Release(loadHandle);
                SceneManager.LoadScene("01.Logo");
                yield break;
            }

            // 2초마다 진행률 로그
            if (logTimer >= 2f)
            {
                logTimer = 0f;
                Debug.Log($"[Loading] 로드 중... {(loadHandle.PercentComplete * 100):F0}% | Status={loadHandle.Status} | elapsed={timeoutTimer:F1}s");
            }

            // 로딩바 애니메이션
            float progress = loadHandle.PercentComplete;
            if (progress < 0.9f)
            {
                index = (int)(progress / 0.15f);
                if (index > 5) index = 5;
            }
            else
            {
                animTimer += Time.deltaTime;
                index = 5 + Mathf.Min((int)animTimer, 3);
            }
            loadingBar.sprite = sprites[index];
            loadingChar.rectTransform.anchoredPosition = Vector2.Lerp(
                loadingChar.rectTransform.anchoredPosition,
                new Vector2(-400 + (index * 100), 0),
                20 * Time.deltaTime);
        }
    }
}
