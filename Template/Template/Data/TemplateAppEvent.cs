using Prism.Events;

namespace Terranova.CrossPlatform.Mobile.Template.Data
{
    public class TemplateAppEventPayload
    {
        public bool RestartRequired { get; set; }
    }

    public class TemplateAppEvent : PubSubEvent<TemplateAppEventPayload>
    {
    }
}