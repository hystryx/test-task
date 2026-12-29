using UnityEngine;

namespace TreasureHunt.Feedback
{
    internal interface IHaptics
    {
        void Vibrate(int milliseconds);
    }

    /// <summary>Android vibrates for the given time, iOS has one fixed vibration. Elsewhere nothing happens.</summary>
    internal sealed class DeviceHaptics : IHaptics
    {
        public void Vibrate(int milliseconds)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
            using var vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
            using var version = new AndroidJavaClass("android.os.Build$VERSION");
            if (version.GetStatic<int>("SDK_INT") >= 26)
            {
                using var effects = new AndroidJavaClass("android.os.VibrationEffect");
                using var effect = effects.CallStatic<AndroidJavaObject>("createOneShot", (long)milliseconds,
                    effects.GetStatic<int>("DEFAULT_AMPLITUDE"));
                vibrator.Call("vibrate", effect);
            }
            else
            {
                // The reference to Handheld also makes Unity add the VIBRATE permission.
                Handheld.Vibrate();
            }
#elif UNITY_IOS && !UNITY_EDITOR
            Handheld.Vibrate();
#endif
        }
    }
}
