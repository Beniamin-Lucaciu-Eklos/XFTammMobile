using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged
{
    [ExcludeFromCodeCoverage]
    public class InternalCommunicationsTraceLoggedExtendedV1 : InternalCommunicationsTraceLoggedV1
    {
        /// <summary>
        /// Company Description
        /// </summary>
        public string CompanyDescription { get; set; }
    }

    public static class InternalCommunicationsTraceLoggedExtendedExtensions
    {
        public static IEnumerable<CommunicationsTraceLoggedExtendedV1> ToCommunicationsTraceLoggedExtendedV1(this IEnumerable<InternalCommunicationsTraceLoggedExtendedV1> ictlExItems, ITrnContext context)
        {
            var ctlExItems = new List<CommunicationsTraceLoggedExtendedV1>();

            if (ictlExItems != null)
            {
                ictlExItems.Each(x => ctlExItems.Add(x.ToCommunicationsTraceLoggedExtendedV1(context)));
            }

            return ctlExItems;
        }

        public static CommunicationsTraceLoggedExtendedV1 ToCommunicationsTraceLoggedExtendedV1(this InternalCommunicationsTraceLoggedExtendedV1 ictlEx, ITrnContext context)
        {
            var ctlEx = new CommunicationsTraceLoggedExtendedV1();

            InternalCommunicationsTraceLoggedExtensions.FillCommunicationsTraceLoggedV1(ctlEx, ictlEx, context);

            if (!ictlEx.CompanyId.IsNullOrEmpty())
            {
                ctlEx.Company = new CompanyMainInfoV1()
                {
                    Id = ictlEx.CompanyId,
                    Description = ictlEx.CompanyDescription,
                };
            }

            return ctlEx;
        }
    }
}
