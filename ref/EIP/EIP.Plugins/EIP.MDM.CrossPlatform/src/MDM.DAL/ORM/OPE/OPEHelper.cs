using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.OPE
{
    public static class OPEHelper
    {
        private const char ServiceSeparator = '$';

        public static Dictionary<MdmEnvironmentKind, TrnEnumCollection<MdmServiceKind>> GetEnabledServices(OPE ope, ITrnContext context)
        {
            var items = new Dictionary<MdmEnvironmentKind, TrnEnumCollection<MdmServiceKind>>();

            //Smart Metering
            if (!ope.LKS.IsNullOrWhiteSpace())
            {
                TrnEnumCollection<MdmServiceKind> sm = new TrnEnumCollection<MdmServiceKind>();

                if (ope.LKS.Contains(ServiceSeparator))
                {
                    foreach (string ks in ope.LKS.Split(ServiceSeparator))
                        sm.Add(ks.ParseDbValue<MdmServiceKind>(context));
                }
                else
                {
                    //RETI service list management
                    foreach (char ks in ope.LKS)
                        sm.Add(ks.ToString().ParseDbValue<MdmServiceKind>(context));
                }

                items.Add(MdmEnvironmentKind.SmartMetering, sm);
            }

            //Smart Grid
            if (!ope.LKSSG.IsNullOrWhiteSpace())
            {
                TrnEnumCollection<MdmServiceKind> sg = new TrnEnumCollection<MdmServiceKind>();

                foreach (string ks in ope.LKSSG.Split(ServiceSeparator))
                    sg.Add(ks.ParseDbValue<MdmServiceKind>(context));

                items.Add(MdmEnvironmentKind.SmartGrid, sg);
            }

            //Smart Things
            if (!ope.LKSST.IsNullOrWhiteSpace())
            {
                TrnEnumCollection<MdmServiceKind> st = new TrnEnumCollection<MdmServiceKind>();

                foreach (string ks in ope.LKSST.Split(ServiceSeparator))
                    st.Add(ks.ParseDbValue<MdmServiceKind>(context));

                items.Add(MdmEnvironmentKind.SmartThings, st);
            }

            //Smart Network
            if (!ope.LKSSN.IsNullOrWhiteSpace())
            {
                TrnEnumCollection<MdmServiceKind> sn = new TrnEnumCollection<MdmServiceKind>();

                foreach (string ks in ope.LKSSN.Split(ServiceSeparator))
                    sn.Add(ks.ParseDbValue<MdmServiceKind>(context));

                items.Add(MdmEnvironmentKind.SmartNetwork, sn);
            }

            //Smart Lighting
            if (!ope.LKSSL.IsNullOrWhiteSpace())
            {
                TrnEnumCollection<MdmServiceKind> st = new TrnEnumCollection<MdmServiceKind>();

                foreach (string ks in ope.LKSSL.Split(ServiceSeparator))
                    st.Add(ks.ParseDbValue<MdmServiceKind>(context));

                items.Add(MdmEnvironmentKind.SmartLighting, st);
            }

            return items;
        }

        public static void SetEnabledServices(OPE ope, MdmEnvironmentKind environment, TrnEnumCollection<MdmServiceKind> services, ITrnContext context)
        {
            if (services == null || services.Count == 0)
                return;

            var servicesList = services.Select(x => x.Value.Value).ToList();

            MapServiceList(ope, environment, servicesList);
        }

        public static void SetEnabledServices(OPE ope, MdmEnvironmentKind environment, IEnumerable<MdmServiceKind> services, ITrnContext context)
        {
            if (services == null)
                return;

            var servicesList = services.ToList();

            if (servicesList.Count == 0)
                return;

            MapServiceList(ope, environment, servicesList);
        }

        private static void MapServiceList(OPE ope, MdmEnvironmentKind environment, List<MdmServiceKind> servicesList)
        {
            var environmentServices = environment.GetAvailableServices();
            var servicesAvailable = servicesList.Where(x => environmentServices.Contains(x)).ToList();

            string ksList = null;
            if (servicesAvailable != null && servicesAvailable.Count > 0)
                ksList = string.Join(ServiceSeparator.ToString(), servicesAvailable.Select(x => x.GetDbValue()));

            switch (environment)
            {
                case MdmEnvironmentKind.SmartMetering:
                    ope.LKS = ksList;
                    break;
                case MdmEnvironmentKind.SmartGrid:
                    ope.LKSSG = ksList;
                    break;
                case MdmEnvironmentKind.SmartThings:
                    ope.LKSST = ksList;
                    break;
                case MdmEnvironmentKind.SmartLighting:
                    ope.LKSSL = ksList;
                    break;
                case MdmEnvironmentKind.SmartNetwork:
                    ope.LKSSN = ksList;
                    break;
                default:
                    break;
            }
        }
    }
}