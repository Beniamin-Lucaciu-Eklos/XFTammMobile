//using DBEnum;
//using System;
//using System.Globalization;
//using System.Xml;
//using TammMobile.Core.Activities;
//using TammMobile.Core.Devices;
//using Terranova.CrossPlatform.Core.Abstractions;
//using Terranova.CrossPlatform.Core.Diagnostics;

//namespace TammMobile.Core.BL.Import
//{
//    public abstract class ConfigurationXmlImporter : XmlImporter
//    {
//        protected readonly ITrnLogger _logger;

//        public ConfigurationXmlImporter(string xmlPathFileName, string nodeConfigurationXPath, string xsdsPath, Organizer organizer, OrganizerRows organizerRows, ITrnLogger logger)
//            : base(xmlPathFileName, xsdsPath, true)
//        {
//            NodeConfigurationXPath = nodeConfigurationXPath;
//            Organizer = organizer;
//            OrganizerRows = organizerRows;
//            _logger = logger;
//        }

//        public override void DoIt()
//        {
//            try
//            {
//                ParseConfiguration();
//            }
//            catch (Exception ex)
//            {
//                _logger.WriteError(ex);
//                throw;
//            }
//        }

//        protected string NodeConfigurationXPath { get; private set; }

//        protected XmlNode SelectNodeConfiguration()
//        {
//            return SelectSingleNode(NodeConfigurationXPath);
//        }

//        public Organizer Organizer { get; private set; }

//        public OrganizerRows OrganizerRows { get; private set; }

//        protected abstract void ParseConfiguration();

//        protected void TouchValueInfoItem(string xPath, IValueInfo vi, Func<string, object> parseXmlValue)
//        {
//            TouchValueInfoItem(SelectNodeConfiguration(), xPath, vi, parseXmlValue);
//        }

//        protected void TouchValueInfoItemAsActiveFlag(string xPath, IValueInfo vi, Func<string, object> parseXmlValue)
//        {
//            TouchValueInfoItemAsActiveFlag(SelectNodeConfiguration(), xPath, vi, parseXmlValue);
//        }

//        protected void ParsePhysicalChannelInformationPlan(XmlNode nodeConfiguration)
//        {
//            PhysicalChannelInformationPlan plan = new PhysicalChannelInformationPlan();
//            bool atLeastOneItem = false;

//            Action<string, PhysicalChannel> parseChannelBaudRate = (node, channel) =>
//            {
//                string baudRateDBValue = GetChildNodeTextOrNull(nodeConfiguration, node);
//                atLeastOneItem |= (baudRateDBValue == string.Empty) || !baudRateDBValue.IsNullOrWhiteSpace();
//                PhysicalChannelBaudRate baudRate = Enum.TryParse(baudRateDBValue, out baudRate)
//                                                    ? (Enum.IsDefined(typeof(PhysicalChannelBaudRate), baudRate) ? baudRate : PhysicalChannelBaudRate.Disabled)
//                                                    : PhysicalChannelBaudRate.Disabled;
//                plan.SetChannelBaudRate(channel, baudRate);
//            };

//            parseChannelBaudRate("pm_rf/rf_ch_1a", PhysicalChannel.Channel_1a);
//            parseChannelBaudRate("pm_rf/rf_ch_1b", PhysicalChannel.Channel_1b);
//            parseChannelBaudRate("pm_rf/rf_ch_2a", PhysicalChannel.Channel_2a);
//            parseChannelBaudRate("pm_rf/rf_ch_2b", PhysicalChannel.Channel_2b);
//            parseChannelBaudRate("pm_rf/rf_ch_3a", PhysicalChannel.Channel_3a);
//            parseChannelBaudRate("pm_rf/rf_ch_3b", PhysicalChannel.Channel_3b);

//            if (atLeastOneItem)
//                OrganizerRows.PhysicalChannelInformationPlan.SetValue(plan);
//            else
//                OrganizerRows.PhysicalChannelInformationPlan.Invalidate();

//        }

//        //protected void ParseRemoteClients(XmlNode nodeConfiguration, bool isRemoteClientPrefixedChildNodes)
//        //{
//        //    Action<IValueInfo<RemoteClient>, string> setRemoteClientValue = (remoteClient, clientNumber) =>
//        //    {
//        //        string clientXPath = "remote_clients/remote_client" + clientNumber;
//        //        string typeNodeXPath = clientXPath + (isRemoteClientPrefixedChildNodes ? "/bt:type" : "/type");
//        //        TouchValueInfoItem(typeNodeXPath, remoteClient, xmlValue =>
//        //        {
//        //            RemoteClient client = new RemoteClient();
//        //            CommunicationTypes? communicationType = xmlValue.TryParseAsEnumDBValue<CommunicationTypes>();
//        //            switch (communicationType)
//        //            {
//        //                case CommunicationTypes.GPRS:
//        //                    string ip = GetChildNodeTextOrNull(nodeConfiguration, clientXPath + (isRemoteClientPrefixedChildNodes ? "/bt:ip" : "/ip"));
//        //                    string port = GetChildNodeTextOrNull(nodeConfiguration, clientXPath + (isRemoteClientPrefixedChildNodes ? "/bt:port" : "/port"));
//        //                    client = new RemoteClient(ip, port);
//        //                    break;

//        //                case CommunicationTypes.GSM:
//        //                    string telephone = GetChildNodeTextOrNull(nodeConfiguration, clientXPath + (isRemoteClientPrefixedChildNodes ? "/bt:tel" : "/tel"));
//        //                    client = new RemoteClient(telephone);
//        //                    break;
//        //            }

//        //            return client;
//        //        });
//        //    };

//        //    setRemoteClientValue(OrganizerRows.RemoteClient1, "1");
//        //    setRemoteClientValue(OrganizerRows.RemoteClient2, "2");
//        //    setRemoteClientValue(OrganizerRows.RemoteClient3, "3");
//        //    setRemoteClientValue(OrganizerRows.RemoteClient4, "4");
//        //}
//    }

//    internal class ConfigurationXmlImporterV1 : ConfigurationXmlImporter
//    {
//        private const string DefaultNamespaceUri = null;

//        public ConfigurationXmlImporterV1(string xmlPathFileName, string nodeConfigurationXPath, string xsdsPath, Organizer organizer, OrganizerRows organizerRows, ITrnLogger logger)
//            : base(xmlPathFileName, nodeConfigurationXPath, xsdsPath, organizer, organizerRows, logger)
//        {
//        }

//        protected override string NamespaceUri { get { return DefaultNamespaceUri; } }

//        protected override void ParseConfiguration()
//        {
//            XmlNode nodeConfiguration = SelectNodeConfiguration();

//            TouchValueInfoItem("disco", Organizer.Disco, xmlValue => xmlValue);

//            TouchValueInfoItem("time/tzone", OrganizerRows.TimeZone, xmlValue => DBEnum<KnownTimeZoneValue>.ParseDBValue(xmlValue));

//            TouchValueInfoItem("time/dst_auto", OrganizerRows.AutoDst, xmlValue => DBEnum<AutoDSTValue>.ParseDBValue(xmlValue));

//            TouchValueInfoItem("billing/gas_hod", OrganizerRows.StartOfConventionalGasDay, xmlValue => xmlValue.TryParseAsTime());

//            TouchValueInfoItem("pm_inst_mode", OrganizerRows.PMInstMode, xmlValue => xmlValue);

//            TouchValueInfoItem("sim/pin", OrganizerRows.SimPin, xmlValue => xmlValue);

//            TouchValueInfoItem("sim/iccid", OrganizerRows.Iccid, xmlValue => xmlValue);

//            TouchValueInfoItem("sim/tel", OrganizerRows.SimTelephoneNumber, xmlValue => xmlValue);

//            TouchValueInfoItem("sim/sim_on_chip", OrganizerRows.IsSimOnChip, xmlValue => xmlValue.IsActiveFlag());

//            TouchValueInfoItem("gprs/apn", OrganizerRows.Apn, xmlValue => xmlValue);

//            TouchValueInfoItem("gprs/usn", OrganizerRows.ApnUsn, xmlValue => xmlValue);

//            TouchValueInfoItem("gprs/pwd", OrganizerRows.ApnPwd, xmlValue => xmlValue);

//            TouchValueInfoItem("sac/ip", OrganizerRows.SacIp, xmlValue => xmlValue);

//            TouchValueInfoItem("sac/port", OrganizerRows.SacPort, xmlValue => xmlValue);

//            // ParseRemoteClients(nodeConfiguration, false);

//            ParsePhysicalChannelInformationPlan(nodeConfiguration);

//            TouchValueInfoItem("pm_rf/rf_status", OrganizerRows.PM1RFMode, xmlValue => xmlValue.IsActiveFlag());

//            TouchValueInfoItemAsActiveFlag("wakeup/auto_connect", OrganizerRows.SACCommunicationEnabled, xmlValue => xmlValue.IsActiveFlag());

//            TouchValueInfoItem("wakeup/wakeup_time", OrganizerRows.AwakeningTime1, xmlValue => xmlValue.TryParseAsTime());
//            TouchValueInfoItem("wakeup/wakeup_time2", OrganizerRows.AwakeningTime2, xmlValue => xmlValue.TryParseAsTime());
//            TouchValueInfoItem("wakeup/wakeup_time3", OrganizerRows.AwakeningTime3, xmlValue => xmlValue.TryParseAsTime());
//            TouchValueInfoItem("wakeup/wakeup_time4", OrganizerRows.AwakeningTime4, xmlValue => xmlValue.TryParseAsTime());

//            TouchValueInfoItem("wakeup/wakeup_duration", OrganizerRows.WakeUpDuration, xmlValue => xmlValue.TryParseAsInt(CultureInfo.InvariantCulture));

//            TouchValueInfoItem("wakeup/random_interval", OrganizerRows.WakeUpRandomInterval, xmlValue => xmlValue.TryParseAsTime());

//            TouchValueInfoItem("supply/pgv/pgv0", OrganizerRows.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime, xmlValue => xmlValue.IsActiveFlag());

//            TouchValueInfoItem("supply/pgv/pgv1", OrganizerRows.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold, xmlValue => xmlValue.IsActiveFlag());

//            TouchValueInfoItem("supply/pgv/pgv2", OrganizerRows.ValveMustBeClosedWhenCriticalBatteryLevel, xmlValue => xmlValue.IsActiveFlag());

//            TouchValueInfoItem("supply/pgv/pgv3", OrganizerRows.ValveMustBeClosedWhenUnauthorizedBatteryChange, xmlValue => xmlValue.IsActiveFlag());

//            TouchValueInfoItem("supply/pgv/pgv4", OrganizerRows.ValveMustBeClosedWhenTooLongBatteryChange, xmlValue => xmlValue.IsActiveFlag());

//            TouchValueInfoItem("supply/pgv/pgv5", OrganizerRows.ValveMustBeClosedWhenMeasuringSystemFault, xmlValue => xmlValue.IsActiveFlag());

//            TouchValueInfoItem("supply/pgv/pgv6", OrganizerRows.ValveCannotBeClosedOnSpecialDays, xmlValue => xmlValue.IsActiveFlag());

//            TouchValueInfoItem("supply/pgv/pgv7", OrganizerRows.ValvePINNeededForOpening, xmlValue => xmlValue.IsActiveFlag());

//            TouchValueInfoItem("supply/pgv/pgv8", OrganizerRows.ValveMandatoryTestOnLossInOpening, xmlValue => xmlValue.IsActiveFlag());

//            TouchValueInfoItem("supply/nct", OrganizerRows.ValveNumberOfDaysWithoutCommsThreshold, xmlValue => xmlValue.TryParseAsUshort(CultureInfo.InvariantCulture));

//            TouchValueInfoItem("supply/valve_password", OrganizerRows.ValveEnablePin, xmlValue => xmlValue);

//            TouchValueInfoItem("leakage_test/duration", OrganizerRows.LeakageTestDuration, xmlValue => xmlValue.TryParseAsUshort(CultureInfo.InvariantCulture));

//            TouchValueInfoItem("leakage_test/flow", OrganizerRows.LeakageGasFlow, xmlValue => xmlValue.TryParseAsUshort(CultureInfo.InvariantCulture));

//            TouchValueInfoItem("firmware/filename", OrganizerRows.FileName, xmlValue => xmlValue);

//            TouchValueInfoItem("firmware/kdl", OrganizerRows.FirmwareKDL, xmlValue => xmlValue);

//            TouchValueInfoItem("firmware/hash_tag", OrganizerRows.FirmwareHashTag, xmlValue => xmlValue);

//            TouchValueInfoItem("keys/keyC", OrganizerRows.KeyC, xmlValue => xmlValue);
//        }
//    }

//    /// <summary>
//    /// Aggiornare XSD
//    /// </summary>
//    internal class ConfigurationXmlImporterV1Dot1 : ConfigurationXmlImporter
//    {
//        private const string DefaultNamespaceUri = NamespaceConfiguration;

//        public ConfigurationXmlImporterV1Dot1(string xmlPathFileName, string nodeConfigurationXPath, string xsdsPath, Organizer organizer, OrganizerRows organizerRows, ITrnLogger logger)
//            : base(xmlPathFileName, nodeConfigurationXPath, xsdsPath, organizer, organizerRows, logger)
//        {
//            NamespaceManager.AddNamespace("bt", NamespaceBusinessTypes);
//            NamespaceManager.AddNamespace("xsi", "http://www.w3.org/2001/XMLSchema-instance");
//        }

//        protected override string NamespaceUri { get { return DefaultNamespaceUri; } }

//        protected override void ParseConfiguration()
//        {
//            XmlNode nodeConfiguration = SelectNodeConfiguration();

//            TouchValueInfoItem("billing/pdr", Organizer.SupplyPointCode, xmlValue => xmlValue);

//            TouchValueInfoItem("disco", Organizer.Disco, xmlValue => xmlValue);

//            TouchValueInfoItem("time/tzone", OrganizerRows.TimeZone, xmlValue => DBEnum<KnownTimeZoneValue>.ParseDBValue(xmlValue));

//            TouchValueInfoItem("time/dst_auto", OrganizerRows.AutoDst, xmlValue => DBEnum<AutoDSTValue>.ParseDBValue(xmlValue));

//            TouchValueInfoItem("billing/gas_hod", OrganizerRows.StartOfConventionalGasDay, xmlValue => xmlValue.TryParseAsTime());

//            TouchValueInfoItem("pm_inst_mode", OrganizerRows.PMInstMode, xmlValue => xmlValue);

//            TouchValueInfoItem("sim/pin", OrganizerRows.SimPin, xmlValue => xmlValue);

//            TouchValueInfoItem("sim/iccid", OrganizerRows.Iccid, xmlValue => xmlValue);

//            TouchValueInfoItem("sim/tel", OrganizerRows.SimTelephoneNumber, xmlValue => xmlValue);

//            TouchValueInfoItem("sim/sim_on_chip", OrganizerRows.IsSimOnChip, xmlValue => xmlValue.IsActiveFlag());

//            TouchValueInfoItem("gprs/bt:apn", OrganizerRows.Apn, xmlValue => xmlValue);

//            TouchValueInfoItem("gprs/bt:usn", OrganizerRows.ApnUsn, xmlValue => xmlValue);

//            TouchValueInfoItem("gprs/bt:pwd", OrganizerRows.ApnPwd, xmlValue => xmlValue);

//            TouchValueInfoItem("sac/bt:ip", OrganizerRows.SacIp, xmlValue => xmlValue);

//            TouchValueInfoItem("sac/bt:port", OrganizerRows.SacPort, xmlValue => xmlValue);

//            //ParseRemoteClients(nodeConfiguration, true);

//            ParsePhysicalChannelInformationPlan(nodeConfiguration);

//            TouchValueInfoItem("pm_rf/rf_status", OrganizerRows.PM1RFMode, xmlValue => xmlValue.IsActiveFlag());

//            TouchValueInfoItemAsActiveFlag("wakeup/auto_connect", OrganizerRows.SACCommunicationEnabled, xmlValue => xmlValue.IsActiveFlag());

//            TouchValueInfoItem("wakeup/wakeup_time", OrganizerRows.AwakeningTime1, xmlValue => xmlValue.TryParseAsTime());
//            TouchValueInfoItem("wakeup/wakeup_time2", OrganizerRows.AwakeningTime2, xmlValue => xmlValue.TryParseAsTime());
//            TouchValueInfoItem("wakeup/wakeup_time3", OrganizerRows.AwakeningTime3, xmlValue => xmlValue.TryParseAsTime());
//            TouchValueInfoItem("wakeup/wakeup_time4", OrganizerRows.AwakeningTime4, xmlValue => xmlValue.TryParseAsTime());

//            TouchValueInfoItem("wakeup/wakeup_duration", OrganizerRows.WakeUpDuration, xmlValue => xmlValue.TryParseAsInt(CultureInfo.InvariantCulture));

//            TouchValueInfoItem("wakeup/random_interval", OrganizerRows.WakeUpRandomInterval, xmlValue => xmlValue.TryParseAsTime());

//            TouchValueInfoItem("supply/pgv/pgv0", OrganizerRows.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime, xmlValue => xmlValue.IsActiveFlag());

//            TouchValueInfoItem("supply/pgv/pgv1", OrganizerRows.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold, xmlValue => xmlValue.IsActiveFlag());

//            TouchValueInfoItem("supply/pgv/pgv2", OrganizerRows.ValveMustBeClosedWhenCriticalBatteryLevel, xmlValue => xmlValue.IsActiveFlag());

//            TouchValueInfoItem("supply/pgv/pgv3", OrganizerRows.ValveMustBeClosedWhenUnauthorizedBatteryChange, xmlValue => xmlValue.IsActiveFlag());

//            TouchValueInfoItem("supply/pgv/pgv4", OrganizerRows.ValveMustBeClosedWhenTooLongBatteryChange, xmlValue => xmlValue.IsActiveFlag());

//            TouchValueInfoItem("supply/pgv/pgv5", OrganizerRows.ValveMustBeClosedWhenMeasuringSystemFault, xmlValue => xmlValue.IsActiveFlag());

//            TouchValueInfoItem("supply/pgv/pgv6", OrganizerRows.ValveCannotBeClosedOnSpecialDays, xmlValue => xmlValue.IsActiveFlag());

//            TouchValueInfoItem("supply/pgv/pgv7", OrganizerRows.ValvePINNeededForOpening, xmlValue => xmlValue.IsActiveFlag());

//            TouchValueInfoItem("supply/pgv/pgv8", OrganizerRows.ValveMandatoryTestOnLossInOpening, xmlValue => xmlValue.IsActiveFlag());

//            TouchValueInfoItem("supply/nct", OrganizerRows.ValveNumberOfDaysWithoutCommsThreshold, xmlValue => xmlValue.TryParseAsUshort(CultureInfo.InvariantCulture));

//            TouchValueInfoItem("supply/valve_password", OrganizerRows.ValveEnablePin, xmlValue => xmlValue);

//            TouchValueInfoItem("leakage_test/duration", OrganizerRows.LeakageTestDuration, xmlValue => xmlValue.TryParseAsUshort(CultureInfo.InvariantCulture));

//            TouchValueInfoItem("leakage_test/flow", OrganizerRows.LeakageGasFlow, xmlValue => xmlValue.TryParseAsUshort(CultureInfo.InvariantCulture));

//            TouchValueInfoItem("firmware/filename", OrganizerRows.FileName, xmlValue => xmlValue);

//            TouchValueInfoItem("firmware/kdl", OrganizerRows.FirmwareKDL, xmlValue => xmlValue);

//            TouchValueInfoItem("firmware/hash_tag", OrganizerRows.FirmwareHashTag, xmlValue => xmlValue);

//            TouchValueInfoItem("keys/keyC", OrganizerRows.KeyC, xmlValue => xmlValue);
//        }
//    }

//    /// <summary>
//    /// Aggiornare XSD
//    /// </summary>
//    internal class ConfigurationXmlImporterV2 : ConfigurationXmlImporter
//    {
//        private const string DefaultNamespaceUri = NamespaceConfiguration;

//        public ConfigurationXmlImporterV2(string xmlPathFileName, string nodeConfigurationXPath, string xsdsPath, Organizer organizer, OrganizerRows organizerRows, ITrnLogger logger)
//            : base(xmlPathFileName, nodeConfigurationXPath, xsdsPath, organizer, organizerRows, logger)
//        {
//            NamespaceManager.AddNamespace("bt", NamespaceBusinessTypes);
//            NamespaceManager.AddNamespace("xsi", "http://www.w3.org/2001/XMLSchema-instance");
//        }

//        protected override string NamespaceUri { get { return DefaultNamespaceUri; } }

//        protected override void ParseConfiguration()
//        {
//            XmlNode nodeConfiguration = SelectNodeConfiguration();

//            TouchValueInfoItem("billing/metering_point_id", Organizer.SupplyPointCode, xmlValue => xmlValue);

//            TouchValueInfoItem("disco", Organizer.Disco, xmlValue => xmlValue);

//            TouchValueInfoItem("time/tzone", OrganizerRows.TimeZone, xmlValue => DBEnum<KnownTimeZoneValue>.ParseDBValue(xmlValue));

//            TouchValueInfoItem("time/dst_auto", OrganizerRows.AutoDst, xmlValue => DBEnum<AutoDSTValue>.ParseDBValue(xmlValue));

//            TouchValueInfoItem("billing/gas_hod", OrganizerRows.StartOfConventionalGasDay, xmlValue => xmlValue.TryParseAsTime());

//            TouchValueInfoItem("pm_inst_mode", OrganizerRows.PMInstMode, xmlValue => xmlValue);

//            TouchValueInfoItem("sim/pin", OrganizerRows.SimPin, xmlValue => xmlValue);

//            TouchValueInfoItem("sim/iccid", OrganizerRows.Iccid, xmlValue => xmlValue);

//            TouchValueInfoItem("sim/tel", OrganizerRows.SimTelephoneNumber, xmlValue => xmlValue);

//            TouchValueInfoItem("sim/sim_on_chip", OrganizerRows.IsSimOnChip, xmlValue => xmlValue.IsActiveFlag());

//            TouchValueInfoItem("gprs/bt:apn", OrganizerRows.Apn, xmlValue => xmlValue);

//            TouchValueInfoItem("gprs/bt:usn", OrganizerRows.ApnUsn, xmlValue => xmlValue);

//            TouchValueInfoItem("gprs/bt:pwd", OrganizerRows.ApnPwd, xmlValue => xmlValue);

//            TouchValueInfoItem("sac/bt:ip", OrganizerRows.SacIp, xmlValue => xmlValue);

//            TouchValueInfoItem("sac/bt:port", OrganizerRows.SacPort, xmlValue => xmlValue);

//            //ParseRemoteClients(nodeConfiguration, true);

//            ParsePhysicalChannelInformationPlan(nodeConfiguration);

//            TouchValueInfoItem("pm_rf/rf_status", OrganizerRows.PM1RFMode, xmlValue => xmlValue.IsActiveFlag());

//            TouchValueInfoItemAsActiveFlag("wakeup/auto_connect", OrganizerRows.SACCommunicationEnabled, xmlValue => xmlValue.IsActiveFlag());

//            TouchValueInfoItem("wakeup/wakeup_time", OrganizerRows.AwakeningTime1, xmlValue => xmlValue.TryParseAsTime());
//            TouchValueInfoItem("wakeup/wakeup_time2", OrganizerRows.AwakeningTime2, xmlValue => xmlValue.TryParseAsTime());
//            TouchValueInfoItem("wakeup/wakeup_time3", OrganizerRows.AwakeningTime3, xmlValue => xmlValue.TryParseAsTime());
//            TouchValueInfoItem("wakeup/wakeup_time4", OrganizerRows.AwakeningTime4, xmlValue => xmlValue.TryParseAsTime());
//            TouchValueInfoItem("wakeup/push_frequency", OrganizerRows.PushFrequency1, xmlValue => xmlValue.TryParseAsTime());
//            TouchValueInfoItem("wakeup/push_frequency2", OrganizerRows.PushFrequency2, xmlValue => xmlValue.TryParseAsTime());

//            TouchValueInfoItem("wakeup/wakeup_duration", OrganizerRows.WakeUpDuration, xmlValue => xmlValue.TryParseAsInt(CultureInfo.InvariantCulture));

//            TouchValueInfoItem("wakeup/random_interval", OrganizerRows.WakeUpRandomInterval, xmlValue => xmlValue.TryParseAsTime());

//            TouchValueInfoItem("supply/pgv/pgv0", OrganizerRows.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime, xmlValue => xmlValue.IsActiveFlag());

//            TouchValueInfoItem("supply/pgv/pgv1", OrganizerRows.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold, xmlValue => xmlValue.IsActiveFlag());

//            TouchValueInfoItem("supply/pgv/pgv2", OrganizerRows.ValveMustBeClosedWhenCriticalBatteryLevel, xmlValue => xmlValue.IsActiveFlag());

//            TouchValueInfoItem("supply/pgv/pgv3", OrganizerRows.ValveMustBeClosedWhenUnauthorizedBatteryChange, xmlValue => xmlValue.IsActiveFlag());

//            TouchValueInfoItem("supply/pgv/pgv4", OrganizerRows.ValveMustBeClosedWhenTooLongBatteryChange, xmlValue => xmlValue.IsActiveFlag());

//            TouchValueInfoItem("supply/pgv/pgv5", OrganizerRows.ValveMustBeClosedWhenMeasuringSystemFault, xmlValue => xmlValue.IsActiveFlag());

//            TouchValueInfoItem("supply/pgv/pgv6", OrganizerRows.ValveCannotBeClosedOnSpecialDays, xmlValue => xmlValue.IsActiveFlag());

//            TouchValueInfoItem("supply/pgv/pgv7", OrganizerRows.ValvePINNeededForOpening, xmlValue => xmlValue.IsActiveFlag());

//            TouchValueInfoItem("supply/pgv/pgv8", OrganizerRows.ValveMandatoryTestOnLossInOpening, xmlValue => xmlValue.IsActiveFlag());

//            TouchValueInfoItem("supply/nct", OrganizerRows.ValveNumberOfDaysWithoutCommsThreshold, xmlValue => xmlValue.TryParseAsUshort(CultureInfo.InvariantCulture));

//            TouchValueInfoItem("supply/valve_password", OrganizerRows.ValveEnablePin, xmlValue => xmlValue);

//            TouchValueInfoItem("leakage_test/duration", OrganizerRows.LeakageTestDuration, xmlValue => xmlValue.TryParseAsUshort(CultureInfo.InvariantCulture));

//            TouchValueInfoItem("leakage_test/flow", OrganizerRows.LeakageGasFlow, xmlValue => xmlValue.TryParseAsUshort(CultureInfo.InvariantCulture));

//            TouchValueInfoItem("firmware/filename", OrganizerRows.FileName, xmlValue => xmlValue);

//            TouchValueInfoItem("firmware/kdl", OrganizerRows.FirmwareKDL, xmlValue => xmlValue);

//            TouchValueInfoItem("firmware/hash_tag", OrganizerRows.FirmwareHashTag, xmlValue => xmlValue);

//            TouchValueInfoItem("keys/keyC", OrganizerRows.KeyC, xmlValue => xmlValue);
//        }
//    }
//}
