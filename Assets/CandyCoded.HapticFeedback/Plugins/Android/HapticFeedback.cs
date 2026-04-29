// Copyright (c) Scott Doxey. All Rights Reserved. Licensed under the MIT License. See LICENSE in the project root for license information.
// Modified: Replaced .aar dependency with direct VibrationEffect API calls for Android 12+ compatibility.

using UnityEngine;

namespace CandyCoded.HapticFeedback.Android
{

    public enum HapticFeedbackConstants
    {

        LONG_PRESS = 0,

        VIRTUAL_KEY = 1,

        KEYBOARD_TAP = 3,

        CLOCK_TICK = 4,

        CALENDAR_DATE = 5,

        CONTEXT_CLICK = 6,

        KEYBOARD_PRESS = KEYBOARD_TAP,

        KEYBOARD_RELEASE = 7,

        VIRTUAL_KEY_RELEASE = 8,

        TEXT_HANDLE_MOVE = 9,

        ENTRY_BUMP = 10,

        DRAG_CROSSING = 11,

        GESTURE_START = 12,

        GESTURE_END = 13,

        EDGE_SQUEEZE = 14,

        EDGE_RELEASE = 15,

        CONFIRM = 16,

        REJECT = 17

    }

    public static class HapticFeedback
    {

        // android.os.VibrationEffect predefined constants (API 29+)
        private const int EFFECT_CLICK       = 0;
        private const int EFFECT_TICK        = 2;
        private const int EFFECT_HEAVY_CLICK = 5;

        private static AndroidJavaObject _vibrator;
        private static AndroidJavaClass  _vibrationEffectClass;
        private static int               _sdkInt = -1;

        private static int SdkInt
        {
            get
            {
                if (_sdkInt < 0)
                {
                    using (var version = new AndroidJavaClass("android.os.Build$VERSION"))
                        _sdkInt = version.GetStatic<int>("SDK_INT");
                }
                return _sdkInt;
            }
        }

        private static AndroidJavaObject Vibrator
        {
            get
            {
                if (_vibrator != null) return _vibrator;

                using (var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var activity    = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
                {
                    _vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
                }
                return _vibrator;
            }
        }

        private static AndroidJavaClass VibrationEffectClass
        {
            get
            {
                if (_vibrationEffectClass != null) return _vibrationEffectClass;
                if (SdkInt >= 26)
                    _vibrationEffectClass = new AndroidJavaClass("android.os.VibrationEffect");
                return _vibrationEffectClass;
            }
        }

        public static void PerformHapticFeedback(HapticFeedbackConstants hapticFeedbackConstants)
        {
            try
            {
                if (SdkInt >= 29) // Android 10+ : 미리 정의된 햅틱 패턴 사용
                {
                    int effectId;
                    switch (hapticFeedbackConstants)
                    {
                        case HapticFeedbackConstants.LONG_PRESS:
                            effectId = EFFECT_HEAVY_CLICK;
                            break;
                        case HapticFeedbackConstants.CONTEXT_CLICK:
                            effectId = EFFECT_TICK;
                            break;
                        default:
                            effectId = EFFECT_CLICK;
                            break;
                    }

                    using (var effect = VibrationEffectClass.CallStatic<AndroidJavaObject>("createPredefined", effectId))
                    {
                        Vibrator.Call("vibrate", effect);
                    }
                }
                else if (SdkInt >= 26) // Android 8.0+ : 단순 진동
                {
                    long duration = (hapticFeedbackConstants == HapticFeedbackConstants.LONG_PRESS) ? 100L : 50L;
                    using (var effect = VibrationEffectClass.CallStatic<AndroidJavaObject>("createOneShot", duration, -1))
                    {
                        Vibrator.Call("vibrate", effect);
                    }
                }
                else // Android 8.0 미만 (레거시)
                {
                    long duration = (hapticFeedbackConstants == HapticFeedbackConstants.LONG_PRESS) ? 100L : 50L;
                    Vibrator.Call("vibrate", duration);
                }
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("[HapticFeedback] Android vibration error: " + e.Message);
            }
        }

    }

}
