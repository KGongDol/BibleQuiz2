using UnityEngine;
using System.Collections;
#if UNITY_ANDROID
using Google.Play.Review;
#endif
public class GoogleReview : MonoBehaviour
{
    public static GoogleReview instance = null;
    public static GoogleReview Instance
    {
        get
        {
            if (instance == null)
                return null;

            return instance;
        }
    }
    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(this.gameObject);
        }
    }

    private void Start()
    {
    }

    public void GooglePlayReview()
    {
#if UNITY_ANDROID
        StartCoroutine(StartGooglePlayReview());
#endif
    }

#if UNITY_ANDROID
    IEnumerator StartGooglePlayReview()
    {
        var reviewManager = new ReviewManager();

        var requestFlowOperation = reviewManager.RequestReviewFlow();
        yield return requestFlowOperation;

        if (requestFlowOperation.Error != ReviewErrorCode.NoError)
        {
            Debug.LogError("requestFlowOperation Error ::" + requestFlowOperation.Error.ToString());
            yield break;
        }

        var playReviewInfo = requestFlowOperation.GetResult();

        var launchFlowOperation = reviewManager.LaunchReviewFlow(playReviewInfo);
        yield return launchFlowOperation;

        if (launchFlowOperation.Error != ReviewErrorCode.NoError)
        {
            Debug.LogError("launchFlowOperation Error ::" + launchFlowOperation.Error.ToString());
            yield break;
        }
    }
#endif

}
