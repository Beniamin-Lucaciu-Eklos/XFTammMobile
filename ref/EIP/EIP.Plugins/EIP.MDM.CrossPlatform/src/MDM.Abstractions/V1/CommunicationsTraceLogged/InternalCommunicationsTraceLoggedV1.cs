using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged
{
    [ExcludeFromCodeCoverage]
    public class InternalCommunicationsTraceLoggedV1
    {
        /// <summary>
        /// Communication identifier
        /// </summary>
        public string CommunicationId { get; set; }

        /// <summary>
        /// Communication timestamp
        /// </summary>
        public DateTime CommunicationTimestamp { get; set; }

        /// <summary>
        /// External system
        /// </summary>
        public MdmCommunicationsTraceExternalSystem ExternalSystem { get; set; }

        /// <summary>
        /// Technology
        /// </summary>
        public MdmCommunicationsTraceTechnology Technology { get; set; }

        /// <summary>
        /// Communication type for queue technology
        /// </summary>
        public MdmCommunicationsTraceCommunicationTypeForQueueTechnology? CommunicationType { get; set; }

        /// <summary>
        /// Direction
        /// </summary>
        public MdmCommunicationsTraceDirection Direction { get; set; }

        /// <summary>
        /// Content type
        /// </summary>
        public MdmCommunicationsTraceContentType ContentType { get; set; }

        /// <summary>
        /// Communication status
        /// </summary>
        public MdmCommunicationsTraceCommunicationStatus CommunicationStatus { get; set; }

        /// <summary>
        /// Communication status details: http status code for web communication
        /// </summary>
        public string CommunicationStatusDetails { get; set; }

        /// <summary>
        /// Company id
        /// </summary>
        public string CompanyId { get; set; }

        /// <summary>
        /// Address
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// Url
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// Raw value
        /// </summary>
        public string RawValue { get; set; }

        /// <summary>
        /// Raw value is preview - true: the trace message is mapped only for 30 characters | false: the trace message is mapped for all characters
        /// </summary>
        public bool RawValueIsPreview { get; set; }

        /// <summary>
        /// Raw value
        /// </summary>
        public string Dat { get; set; }

        /// <summary>
        /// Additional content
        /// </summary>
        public IInternalCommunicationsTraceLoggedAdditionalContentV1 AdditionalContent { get; set; }

        /// <summary>
        /// Creation timestamp
        /// </summary>
        public DateTime CreationTimestamp { get; set; }
    }

    public static class InternalCommunicationsTraceLoggedExtensions
    {
        public static IEnumerable<CommunicationsTraceLoggedV1> ToCommunicationsTraceLoggedV1(this IEnumerable<InternalCommunicationsTraceLoggedV1> ictlItems, ITrnContext context)
        {
            var ctlItems = new List<CommunicationsTraceLoggedV1>();

            if (ictlItems != null)
            {
                ictlItems.Each(x => ctlItems.Add(x.ToCommunicationsTraceLoggedV1(context)));
            }

            return ctlItems;
        }

        public static CommunicationsTraceLoggedV1 ToCommunicationsTraceLoggedV1(this InternalCommunicationsTraceLoggedV1 ictl, ITrnContext context)
        {
            var ctl = new CommunicationsTraceLoggedV1();

            FillCommunicationsTraceLoggedV1(ctl, ictl, context);

            return ctl;
        }

        public static void FillCommunicationsTraceLoggedV1(CommunicationsTraceLoggedV1 ctl, InternalCommunicationsTraceLoggedV1 ictl, ITrnContext context)
        {
            ctl.CommunicationId = ictl.CommunicationId;
            ctl.CommunicationTimestamp = ictl.CommunicationTimestamp;
            ctl.ExternalSystem = ictl.ExternalSystem.Wrap(context);
            ctl.Technology = ictl.Technology.Wrap(context);
            ctl.RawValue = GetRawValueFormatted(ictl.RawValue);
            ctl.RawValueIsPreview = ictl.RawValueIsPreview;
            ctl.Direction = ictl.Direction.Wrap(context);
            ctl.CommunicationStatus = ictl.CommunicationStatus.Wrap(context);
            ctl.CommunicationStatusDetails = ictl.CommunicationStatusDetails;
            ctl.ContentType = ictl.ContentType.Wrap(context);
            ctl.CommunicationType = ictl.CommunicationType.Wrap(context);
            ctl.Url = ictl.Url;
            ctl.Address = ictl.Address;
            ctl.Dat = ictl.Dat;

            if (ictl.AdditionalContent != null)
            {
                if (ictl.Technology == MdmCommunicationsTraceTechnology.Queue && ictl.AdditionalContent is InternalCommunicationsTraceLoggedAdditionalContentForQueueTechnologyV1)
                {
                    ctl.AdditionalInfo = new CommunicationsTraceLoggedAdditionalInfoForQueueTechnologyV1()
                    {
                        Outcome = ictl.AdditionalContent.Outcome,
                        ErrorMessage = ictl.AdditionalContent.ErrorMessage,
                    };
                }
                else if (ictl.Technology == MdmCommunicationsTraceTechnology.WebService && ictl.AdditionalContent is InternalCommunicationsTraceLoggedAdditionalContentForWebServiceTechnologyV1)
                {
                    ctl.AdditionalInfo = new CommunicationsTraceLoggedAdditionalInfoForWebServiceTechnologyV1()
                    {
                        Outcome = ictl.AdditionalContent.Outcome,
                        ErrorMessage = ictl.AdditionalContent.ErrorMessage,
                        RawResponse = (ictl.AdditionalContent as InternalCommunicationsTraceLoggedAdditionalContentForWebServiceTechnologyV1).RawResponse,
                    };
                }
                // Nota - Task#55952: attualmente la funzionalità di log dei messaggi inviati tramite Web Api non viene sviluppata in quanto potenziale duplicata della medesima feature disponibile a livello di piattaforma EIP
                //else if (ictl.Technology == MdmCommunicationsTraceTechnology.WebApi) { }
            }
        }

        private static string GetRawValueFormatted(string rawValue)
        {
            var rawValueFormatted = rawValue.Replace("\r\n", "");
            rawValueFormatted = Regex.Replace(rawValueFormatted, ">[\\s]{1,}<", "><", RegexOptions.None);
            return rawValueFormatted;
        }
    }
}
