using Prism.Events;

namespace Terranova.CrossPlatform.Mobile.Template
{
    public class TemplateAppEventPayload
    {
        public bool RestartRequired { get; set; }
    }

    public class TemplateAppEvent : PubSubEvent<TemplateAppEventPayload>
    {
    }
}