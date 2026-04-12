using System;
using UnityEngine;
using Unity.Notifications;
#if UNITY_ANDROID
using Unity.Notifications.Android;
using UnityEngine.Android;
#elif UNITY_IOS
using Unity.Notifications.iOS;
#endif

public class PushAlarmManager : MonoBehaviour
{
    public static PushAlarmManager instance;

    public static PushAlarmManager Instance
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
        if (instance != null)
        {
            Destroy(this.gameObject);
        }
        else
        {
            instance = this;
        }
    }

    void Start()
    {
#if UNITY_ANDROID
        RegisterAndroidChannel();
        RegisterRegularAlarm();
#elif UNITY_IOS
        StartCoroutine(RequestiOSPermission());
        RegisterRegularAlarm();
#endif
    }

#if UNITY_IOS
    System.Collections.IEnumerator RequestiOSPermission()
    {
        using (var req = new AuthorizationRequest(AuthorizationOption.Alert | AuthorizationOption.Sound, true))
        {
            while (!req.IsFinished)
                yield return null;
        }
    }
#endif

    public void SendNotification(string title, string explain, DateTime time)
    {
#if UNITY_ANDROID
        try
        {
            var notification = new AndroidNotification();
            notification.Title = title;
            notification.Text = explain;
            notification.FireTime = time;
            notification.SmallIcon = "icon_1";
            notification.LargeIcon = "icon_0";
            notification.ShowInForeground = false;
            string channelId = "my_channel_id";
            AndroidNotificationCenter.SendNotification(notification, channelId);
        }
        catch (Exception e)
        {
            Debug.LogError(e.ToString());
        }
#elif UNITY_IOS
        SchedulePushNotification(title, explain, time);
#endif
    }

    public void CancelAllNotifications()
    {
#if UNITY_ANDROID
        AndroidNotificationCenter.CancelAllNotifications();
#elif UNITY_IOS
        iOSNotificationCenter.RemoveAllScheduledNotifications();
#endif
    }

    public static void RequestNotificationPermission()
    {
#if UNITY_ANDROID
        // Android 13(API 33) 이상에서 POST_NOTIFICATIONS 권한 요청
        if (!Permission.HasUserAuthorizedPermission("android.permission.POST_NOTIFICATIONS"))
        {
            Permission.RequestUserPermission("android.permission.POST_NOTIFICATIONS");
        }
#endif
        // iOS 권한은 Start()의 RequestiOSPermission 코루틴에서 처리
    }

#if UNITY_ANDROID
    /// <summary>
    /// Android 알림 채널 등록 (앱 시작 시 한 번만 호출)
    /// </summary>
    void RegisterAndroidChannel()
    {
        var channel = new AndroidNotificationChannel()
        {
            Id = "my_channel_id",
            Name = "Default Channel",
            Importance = Importance.Default,
            Description = "Generic notifications"
        };
        AndroidNotificationCenter.RegisterNotificationChannel(channel);
    }
#endif

    public void SchedulePushNotification(string title, string message, DateTime scheduleTime)
    {
        if (scheduleTime <= DateTime.Now)
        {
            Debug.Log("예약 시간이 현재 시간보다 이르거나 같습니다. 올바른 예약 시간을 입력하세요.");
            return;
        }

#if UNITY_ANDROID
        try
        {
            var notification = new AndroidNotification();
            notification.Title = title;
            notification.Text = message;
            notification.FireTime = scheduleTime;
            notification.LargeIcon = "icon_0";
            notification.ShowInForeground = false;
            string channelId = "my_channel_id";
            AndroidNotificationCenter.SendNotification(notification, channelId);
        }
        catch (Exception e)
        {
            Debug.Log("푸시알람 예약 중 오류 발생: " + e.ToString());
        }
#elif UNITY_IOS
        try
        {
            var notification = new iOSNotification();
            notification.Identifier = "_notification_" + Guid.NewGuid().ToString();
            notification.Title = title;
            notification.Body = message;
            notification.ShowInForeground = false;
            notification.ForegroundPresentationOption = PresentationOption.Alert | PresentationOption.Sound;

            var timeTrigger = new iOSNotificationTimeIntervalTrigger()
            {
                TimeInterval = scheduleTime - DateTime.Now,
                Repeats = false
            };
            notification.Trigger = timeTrigger;
            iOSNotificationCenter.ScheduleNotification(notification);
        }
        catch (Exception e)
        {
            Debug.Log("푸시알람 예약 중 오류 발생: " + e.ToString());
        }
#endif
    }

    public void RegisterRegularAlarm() // 정기적 푸시알람 등록 (매일 저녁 7시 30분)
    {
        CancelAllNotifications();

        DateTime time = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 19, 30, 0);

        for (int i = 1; i < 13; i++)
        {
            DateTime fireTime = time.AddDays(i);
            string title = "오늘의 말씀 퀴즈 도전";
            string message = "하루에 한 번 말씀퀴즈에 도전!";
            SchedulePushNotification(title, message, fireTime);
        }
    }

    void TestAlarm()
    {
        CancelAllNotifications();
        DateTime time = DateTime.Now;

        for (int i = 1; i < 13; i++)
        {
            DateTime fireTime = time.AddSeconds(i * 10);
            string title = "오늘의 말씀 퀴즈 도전";
            string message = "하루에 한 번 말씀퀴즈에 도전!";
            SchedulePushNotification(title, message, fireTime);
        }
    }
}
