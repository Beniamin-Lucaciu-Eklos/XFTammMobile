using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Triggers;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers
{
    [ExcludeFromCodeCoverage]
    public class EventTriggerForWebV1 : EventTriggerV1
    {
        public DateTime? ProcessingDate { get; set; }
        public MdmEventTriggerStatus Status { get; set; }
        public string ErrorMessage { get; set; }
        public CompanyMainInfoV1 Company { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
                .Add(nameof(ProcessingDate), ProcessingDate)
                .Add(nameof(Status), Status)
                .AddIf(() => nameof(ErrorMessage), ErrorMessage, () => ErrorMessage);
        }
    }

    public static class EventTriggerForWebV1Extensions
    {
        public static IEnumerable<WebTriggerV1> ToWebTriggerV1(this IEnumerable<EventTriggerForWebV1> itrig, ITrnContext context)
        {
            List<WebTriggerV1> items = new List<WebTriggerV1>();

            if (itrig != null)
                itrig.Each(x =>
                {
                    items.Add(x.ToWebTriggerV1(context));
                });

            return items;
        }

        public static WebTriggerV1 ToWebTriggerV1(this EventTriggerForWebV1 itrig, ITrnContext context)
        {
            var wtrig = new WebTriggerV1();

            FillWebTriggerV1(wtrig, itrig, context);

            return wtrig;
        }

        private static void FillWebTriggerV1(WebTriggerV1 wtrig, EventTriggerForWebV1 itrig, ITrnContext context)
        {
            wtrig.Id = itrig.Id;

            wtrig.ActionCode = itrig.Action;
            wtrig.ActionDescription = MdmEventTriggerActionExtensions.GetEventTriggerActionResource(itrig.Action, context.Resources, context.User.GetCultureInfo());
            wtrig.TypeCode = itrig.Type;
            wtrig.TypeDescription = MdmEventTriggerTypeExtensions.GetEventTriggerTypeResource(itrig.Type, context.Resources, context.User.GetCultureInfo());
            wtrig.Status = itrig.Status.Wrap(context);
            wtrig.CreationDate = itrig.TriggerDate;
            wtrig.ProcessingDate = itrig.ProcessingDate;
            wtrig.RawData = itrig.AdditionalInfo;
            wtrig.Company = itrig.Company;

            wtrig.ErrorMessage = itrig.ErrorMessage;
        }
    }
}
