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
        loadHandle = Addressables.LoadSceneAsync(nextScene, LoadSceneMode.Single, false);
 
        float timer = 0.0f;
        int index = 0;

        while (true)
        {
            yield return null;

            if(loadHandle.PercentComplete < 0.9f)
            {
                index = (int)(loadHandle.PercentComplete / 0.15f);

                loadingBar.sprite = sprites[index];
                loadingChar.rectTransform.anchoredPosition = Vector2.Lerp(loadingChar.rectTransform.anchoredPosition, new Vector2(-400 + (index * 100), 0), 20 * Time.deltaTime);
            }
            else
            {
                timer += Time.deltaTime * 10;
                index = 5 + (int)timer;
                if (index > 8)
                    index = 8;
                loadingBar.sprite = sprites[index];
                loadingChar.rectTransform.anchoredPosition = Vector2.Lerp(loadingChar.rectTransform.anchoredPosition, new Vector2(-400 + (index * 100), 0), 20 * Time.deltaTime);

                if (timer >= 4f)
                {
                    if(loadHandle.Status == AsyncOperationStatus.Succeeded)
                    { 
                        loadHandle.Result.ActivateAsync();
                        yield break;
                    }
                    if (loadHandle.Status == AsyncOperationStatus.Failed)
                    {
                        SceneManager.LoadScene("01.Logo");
                        yield break;
                    }
                }
            }
        }
    }
}
