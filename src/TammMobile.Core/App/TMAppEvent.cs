using Terranova.CrossPlatform.Mobile.MVVM.Events;

namespace TammMobile.Core.App;

public class TMAppEventPayload
{
    public bool RestartRequired { get; set; }
}

public class TMAppEvent : PubSubEvent<TMAppEventPayload>
{
}