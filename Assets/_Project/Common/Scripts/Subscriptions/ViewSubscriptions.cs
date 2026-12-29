using System;
using UnityEngine.Events;
using UnityEngine.UI;

namespace TreasureHunt.Common
{
    public static class ViewSubscriptions
    {
        public static IDisposable Listen(this Button button, UnityAction clicked)
        {
            button.onClick.AddListener(clicked);
            return new Subscription(() => button.onClick.RemoveListener(clicked));
        }

        public static IDisposable Listen(this Toggle toggle, UnityAction<bool> changed)
        {
            toggle.onValueChanged.AddListener(changed);
            return new Subscription(() => toggle.onValueChanged.RemoveListener(changed));
        }
    }
}
