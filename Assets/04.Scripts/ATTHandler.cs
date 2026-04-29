using System.Collections;
using UnityEngine;

#if UNITY_IOS
using Unity.Advertisement.IosSupport;
#endif

public class ATTHandler : MonoBehaviour
{
    void Start()
    {
#if UNITY_IOS && !UNITY_EDITOR
        StartCoroutine(RequestATTWithDelay());
#endif
    }

#if UNITY_IOS && !UNITY_EDITOR
    private IEnumerator RequestATTWithDelay()
    {
        // iOS 윈도우가 완전히 활성화된 후 요청해야 다이얼로그가 표시됨
        yield return new WaitForSeconds(1.0f);

        var status = ATTrackingStatusBinding.GetAuthorizationTrackingStatus();
        if (status == ATTrackingStatusBinding.AuthorizationTrackingStatus.NOT_DETERMINED)
        {
            ATTrackingStatusBinding.RequestAuthorizationTracking();
        }
    }
#endif
}
