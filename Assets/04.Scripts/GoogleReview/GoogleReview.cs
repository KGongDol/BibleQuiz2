using UnityEngine;
using Google.Play.Review;
using System.Collections;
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
        StartCoroutine(StartGooglePlayReview());
    }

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

}
