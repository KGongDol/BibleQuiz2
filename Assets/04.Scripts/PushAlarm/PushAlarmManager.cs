using System;
using UnityEngine;
using Unity.Notifications;
#if UNITY_ANDROID
using Unity.Notifications.Android;
#elif UNITY_IOS
using Unity.Notifications.iOS;
#endif
using UnityEngine.Android;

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
        if(instance != null)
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
#endif
    }


    public void SendNotification(string title, string explain, DateTime time)
    {
#if UNITY_ANDROID
#elif UNITY_IOS

#endif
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
    }

    public void CancelAllNotifications()
    {
#if UNITY_ANDROID
        AndroidNotificationCenter.CancelAllNotifications();
#elif UNITY_IOS
        //iOSNotificationCenter.RemoveAllScheduledNotifications();
#endif
    }

    public static void RequestNotificationPermission()
    {
#if UNITY_ANDROID
        // Android 13(API 33) 이상에서는 POST_NOTIFICATIONS 권한 요청
        if (!Permission.HasUserAuthorizedPermission("android.permission.POST_NOTIFICATIONS"))
        {
            Permission.RequestUserPermission("android.permission.POST_NOTIFICATIONS");
        }
#endif
    }

    /// <summary>
    /// Android 알림 채널 등록 (앱 실행 시 한 번만 호출)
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

    public void SchedulePushNotification(string title, string message, DateTime scheduleTime)
    {
        // 예약 시간이 현재보다 미래인지 확인
        if (scheduleTime <= DateTime.Now)
        {
            Debug.Log("예약 시간이 현재 시간보다 이르거나 같습니다. 올바른 미래 시간을 입력하세요.");
            return;
        }

        try
        {
            // Android: 알림 객체 생성 및 설정
            var notification = new AndroidNotification();
            notification.Title = title;
            notification.Text = message;
            notification.FireTime = scheduleTime;
            notification.LargeIcon = "icon_0";
            notification.ShowInForeground = false;
            string channelId = "my_channel_id"; // 미리 등록된 채널 ID 사용

            AndroidNotificationCenter.SendNotification(notification, channelId);
        }
        catch (Exception e)
        {
            Debug.Log("푸시알람 예약 중 오류 발생: " + e.ToString());
        }
    }

    public void RegisterRegularAlarm() // 정기적 푸쉬알람 등록 (금일 제외 2주치)
    {
        CancelAllNotifications();

        DateTime time = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 19, 30, 0);

        for (int i =1; i < 13; i++)
        {
            DateTime fireTime = time.AddDays(i);
            string title = "말씀을 향한 한 걸음";
            string message = "하루에 한 번 성경퀴즈 도전!";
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
            string title = "말씀을 향한 한 걸음";
            string message = "하루에 한 번 성경퀴즈 도전!";
            SchedulePushNotification(title, message, fireTime);
        }
    }
}