using System.Collections.Generic;
using MessagePipe;
using NUnit.Framework;
using VContainer;

namespace TreasureHunt.Common.Tests
{
    /// <summary>The scopes of the game: global, app, module. MessagePipe is registered once, in the app scope.</summary>
    public sealed class SharedBrokerTests
    {
        [Test]
        public void AppScopeAndItsChild_ShareOneBroker()
        {
            using var global = new ContainerBuilder().Build();
            using var app = global.CreateScope(builder => builder.RegisterMessagePipe());
            using var module = app.CreateScope();
            var fromApp = new List<int>();
            var fromModule = new List<int>();

            using var first = module.Resolve<ISubscriber<SettingChangedMessage>>()
                .Subscribe(message => fromModule.Add((int)message.Id));
            using var second = app.Resolve<ISubscriber<SettingChangedMessage>>()
                .Subscribe(message => fromApp.Add((int)message.Id));
            app.Resolve<IPublisher<SettingChangedMessage>>()
                .Publish(new SettingChangedMessage { Id = SettingId.Music });
            module.Resolve<IPublisher<SettingChangedMessage>>()
                .Publish(new SettingChangedMessage { Id = SettingId.Haptics });

            var expected = new[] { (int)SettingId.Music, (int)SettingId.Haptics };
            CollectionAssert.AreEqual(expected, fromApp);
            CollectionAssert.AreEqual(expected, fromModule);
        }
    }
}
