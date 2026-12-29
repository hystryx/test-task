using System;
using System.Collections.Generic;
using MessagePipe;
using NUnit.Framework;
using UnityEngine;
using VContainer;

namespace TreasureHunt.Common.Tests
{
    public sealed class SettingsTests
    {
        private readonly List<SettingChanged> _published = new();
        private IObjectResolver _resolver;
        private IDisposable _subscription;
        private string _key;

        [SetUp]
        public void SetUp()
        {
            _key = "TreasureHunt.Tests." + Guid.NewGuid();
            _published.Clear();
            var builder = new ContainerBuilder();
            var options = builder.RegisterMessagePipe();
            builder.RegisterMessageBroker<SettingChanged>(options);
            _resolver = builder.Build();
            _subscription = _resolver.Resolve<ISubscriber<SettingChanged>>().Subscribe(_published.Add);
        }

        [TearDown]
        public void TearDown()
        {
            _subscription.Dispose();
            _resolver.Dispose();
            PlayerPrefs.DeleteKey(_key);
            PlayerPrefs.Save();
        }

        [Test]
        public void WithoutSave_EverythingIsOn()
        {
            var settings = Create();

            foreach (SettingId id in Enum.GetValues(typeof(SettingId)))
            {
                Assert.IsTrue(settings.IsEnabled(id), id.ToString());
            }
        }

        [TestCase(SettingId.Sound)]
        [TestCase(SettingId.Music)]
        [TestCase(SettingId.Haptics)]
        public void Change_IsSavedAtOnce(SettingId changed)
        {
            Create().SetEnabled(changed, false);

            var loaded = Create();
            foreach (SettingId id in Enum.GetValues(typeof(SettingId)))
            {
                Assert.AreEqual(id != changed, loaded.IsEnabled(id), id.ToString());
            }
        }

        [Test]
        public void Change_PublishesMessage()
        {
            Create().SetEnabled(SettingId.Music, false);

            Assert.AreEqual(1, _published.Count);
            Assert.AreEqual(SettingId.Music, _published[0].Id);
            Assert.IsFalse(_published[0].Enabled);
        }

        [Test]
        public void SameValue_PublishesAndSavesNothing()
        {
            Create().SetEnabled(SettingId.Sound, true);

            Assert.IsEmpty(_published);
            Assert.IsFalse(PlayerPrefs.HasKey(_key));
        }

        [Test]
        public void BrokenSave_LogsAndGivesDefaults()
        {
            PlayerPrefs.SetString(_key, "{broken");
            UnityEngine.TestTools.LogAssert.Expect(LogType.Error,
                new System.Text.RegularExpressions.Regex("settings save is broken"));

            Assert.IsTrue(Create().IsEnabled(SettingId.Sound));
        }

        private Settings Create() => new(new PlayerPrefsSettingsStorage(_key),
            _resolver.Resolve<IPublisher<SettingChanged>>());
    }
}
