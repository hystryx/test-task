using System;
using MessagePipe;
using UnityEngine.Events;
using UnityEngine.UI;

namespace TreasureHunt.Common
{
    public static class ViewSubscriptions
    {
        public static IDisposable Subscribe(this Button button, UnityAction clicked)
        {
            button.onClick.AddListener(clicked);
            return new Subscription(() => button.onClick.RemoveListener(clicked));
        }

        /// <summary>For a button of the UI: every press is published too.</summary>
        public static IDisposable Subscribe(this Button button, UnityAction clicked,
            IPublisher<ButtonClickedMessage> clicks) =>
            button.Subscribe(() =>
            {
                clicks.Publish(new ButtonClickedMessage());
                clicked();
            });

        public static IDisposable Subscribe(this Toggle toggle, UnityAction<bool> changed)
        {
            toggle.onValueChanged.AddListener(changed);
            return new Subscription(() => toggle.onValueChanged.RemoveListener(changed));
        }
    }
}
