using DBEnum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Devices.Models;
using TammMobile.Core.Devices.Models.Actaris;
using TammMobile.Core.Devices.Models.Aem;
using TammMobile.Core.Devices.Models.Cpl;
using TammMobile.Core.Devices.Models.Digicom;
using TammMobile.Core.Devices.Models.Elgas;
using TammMobile.Core.Devices.Models.Elster;
using TammMobile.Core.Devices.Models.Fiorentini;
using TammMobile.Core.Devices.Models.Helpers;
using TammMobile.Core.Devices.Models.HP;
using TammMobile.Core.Devices.Models.Iskra;
using TammMobile.Core.Devices.Models.Itron;
using TammMobile.Core.Devices.Models.Landis;
using TammMobile.Core.Devices.Models.MeterItalia;
using TammMobile.Core.Devices.Models.Metersit;
using TammMobile.Core.Devices.Models.Metrix;
using TammMobile.Core.Devices.Models.Samgas;
using TammMobile.Core.Devices.Models.Siconia;
using TammMobile.Core.Devices.Models.Siemens;
using TammMobile.Core.Devices.Models.Tecnosystem;
using TammMobile.Core.Devices.Models.Texnopark;
using TammMobile.Core.Devices.Models.WaterTech;
using TammMobile.Core.Devices.Models.Zenner;
using TammMobile.Core.SoftwareOptions;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using static TammMobile.Core.Devices.Models.MeterItalia.MeterItaliaEg4Ef4GsmDeviceModel;
using static TammMobile.Core.Devices.Models.Metrix.MetrixMXDeviceModel;

namespace TammMobile.Core.Devices
{
    public sealed class KnownDeviceModels
    {
        public const TammMobileDeviceProtocolKind MeaningfulProtocolForSerialNumberAcknowledgement = TammMobileDeviceProtocolKind.Dlms;

        public const string FiorentiniDefaultKeyT = "4d5944554d4d59474c4f42414c4b4559";
        public const string DigicomDefaultKeyT = "008E08C8B3D109C6B0FBA71E04504036";
        public const string TiesseDefaultKeyT = "4d5944554d4d59474c4f42414c4b4559";
        public const string LandisGyrDefaultKeyT =
#if !DEBUG
            "4d5944554d4d59474c4f42414c4b4559";
#else
            "22000000000000000000000000000000";
#endif
        public const string HPMeterDefaultKeyT = "00000000000000000000000000000002";
        public const string HPMeterDefaultKeyC = "4d5944554d4d59474c4f42414c4b4559";

        public const string MenowattDefaultKeyT = "85E28AFCCF0F03282DA4C78984F7E4C3";
        public const string TerranovaDefaultKeyT = "4d5944554d4d59474c4f42414c4b4559";
        public const string TerranovaDefaultKeyC = "4d5944554d4d59474c4f42414c4b4559";
        public const string JanzDefaultLLSPassword = "3132333435363738";

        public const string LandisGyrZMDDefaultPassword = "3030303030303030";
        public const string LandisGyrIecDefaultPassword = "00000000";

        public const string Siemens7EDefaultPassword = "11111111";
        public const string CewePrometerDefaultPWD = "0000";
        public const string ElsterA1700DefaultPWD = "MARA----";

        public const string IskraMT880DefaultKeyC = "3132333435363738";
        public const string IskraMT831DefaultPWD = "AB1CD2";
        public const string IskraMT851DefaultPWD = "AB1CD2";
        public const string ItronCorusDefaultPWD = "ITRONCIG";

        //TMBL [CR] to be removed
        public const string LdnForActarisSL7000Demo = "SLB761MA96125002";

#if DEBUG_TEST_FEATURES
        public const string ItronGallusITGG034200160272TestLLSPassword = "4e5a316e35764b67";
        public const string ItronGallusITGG034200160271TestLLSPassword = "365277726C69576D";
        public const string ItronRF1ITGSTI13000005969TestPassword = "E0B947E4407ED7DCAF19C9D47AF853F8C9E6CA5A77C8A8D2649786C0";
        public const string ItronRF1ITGF030203031551TestPassword = "4d4f634849553369";
        public const string ItronRF1ITGF030203031556TestPassword = "674269624b697055";
        public const string ItronGallusSvGTestKeyC = "6d6c6253777a746b";
        public const string MeterItaliaMIT0030509211602TestKeyT = "3432919CE168BFD1C256F42CEE6704B5";
        public const string MeterItaliaMIT0032010051235TestKeyT = "A98E3F5169F0D2E9764577E2A351756B";
        public const string MeterItaliaMIT0032110188452TestKeyT = "EFEA546937444ACCFDD33F072FBC6C70";
        public const string SiconiaMIT0032014281217TestKeyT = "692D363B2F444C298E1729EAEE6B09CD";
        public const string SiconiaMIT0032014281217TestKeyC = "FBFBE4D6A3C8AC38F1F5C50D1B7C9C57";
        public const string SiconiaMIT0032315993825TestKeyC = "4E573BDAA5A243046C4B53F5443AA977";
        public const string SiconiaMIT0032316431291TestKeyC = "BE7FF9A40DD9895C6256683EC32A413D";
        public const string ZennerALC030400052265TestKeyC = "766BC8E3CE547B1C45CEC4AA365D248B";
        public const string ZennerALC030400028857TestKeyC = "A306A57503CF47FE7E4423E3BBF7F4BA";
        public const string MetersitTMTSB035001444952TestKeyC = "584A1B4F421F6E681D2765455630497D";
        public const string MetersitTMTSB030501696345TestKeyC = "3359724A6F446E42284A207F25132357";
        public const string MetersitTMTSB030501696345TestKeyT = "2FDAA05C2AFCF49D4A4DE25168FC9B9F";
        public const string MetersitMTSB031500318604TestKeyC = "022448224705042D18041E0612600F43";
        public const string WaterTechWTTS034220007687TestKeyC = "B5F3DE05DAB24920A69827DAC4958AC8";
        public const string WaterTechWTTS034220007765TestKeyC = "C801CF9CB2294E948186B2B7DBE86367";
        public const string WaterTechWTTS034223999954TestKeyC = "00000000000000000000000000000001";
        public const string MetersitMTSB037101545647TestKeyC = "12180F266D681E7C385E75636A797776";
        public const string MetersitMTSB037101246586TestKeyC = "37086D1972627D062F0B5D70680C7E36";
        public const string MetersitMTSB032D05560177TestKeyC = "344A225A254A095E3F2C09674A783C5A";
        public const string MetersitMTSB032D05560176TestKeyC = "074D2729523E69516F5D073069633646";
        public const string MetersitMTSB034100856900TestKeyC = "772F113D7C5A0A345329266C1A4F0609";
        public const string MetersitCI13MTSB033D20053847TestKeyC = "5A31633530636978622A381927447A14";
        public const string ItronGallusNetITGK034390000002TestKeyC = "7EC26AE3D65A1C8A937C279B099D9A9F";
        public const string ItronGallusNetITGH034200023209TestKeyC = "26DB473E8490762F945423F018D5A72F";
        public static readonly string ItronGallusCellITGG034200160270TestKeyC = Encoding.ASCII.GetBytes("nbXfsa0u").ToHexString();
        public const string AemAEM2034116003858TestKeyC = "6B8C683AD65F412AFA5F40455E7D6CB1";
        public const string AemAEM2034116900377TestKeyC = "23B115C25CE2BC79C0A5DB4E534DD5D6";
        public const string AemAEM3034016900003TestKeyC = "A78FC04D6B0B3745C3CC8816148CD08A";
        public const string AemAEM2034019000123TestKeyC = "1700B555CFE1CC304E1398F08B8CCA7F";
        public const string AemAEM2034016007760TestKeyC = "F1F0E9E7B43E2BB6814271965D7F674E";
#endif

        public const string ManufacturerFiorentini = "FIO";
        public const string ManufacturerSamgas = "SMG";
        public const string ManufacturerTexnopark = "TPG";
        public const string ManufacturerLandis = "LGB";
        public const string ManufacturerLandisGyr = "LGZ";
        public const string ManufacturerDigicom = "DGC";
        public const string ManufacturerTiesse = "GWT";
        public const string ManufacturerAEM = "AEM";
        public const string ManufacturerMeterItalia = "MIT";
        public const string ManufacturerCPLConcordia = "CPL";
        public const string ManufacturerMenowatt = "MNW";
        public const string ManufacturerItron = "ITG";
        public const string ManufacturerMetersit = "MTS";
        public const string ManufacturerCewe = "CW";
        public const string ManufacturerTerranova = "TNV";
        public const string ManufacturerHPMeter = "HPM";
        public const string ManufacturerJanz = "JCE";
        public const string ManufacturerIskra = "ISK";
        public const string ManufacturerActaris = "SLB";
        public const string ManufacturerSiemens = "SIE";
        public const string ManufacturerEmh = "EMH";
        public const string ManufacturerElster = "ELS";
        public const string ManufacturerZenner = "ALC";
        public const string ManufacturerSiconia = "MIT";
        public const string ManufacturerWaterTech = "WTT";
        public const string ManufacturerItronCorus = "ITRONCIG";
        public const string ManufacturerDeD = "DED";


#if DEBUG_TEST_FEATURES
        //TMBL [CR] move to simulation

        public const string LdnForSamgasGsmDemo = "SMGR034115006647";
        public const string LdnForSamgas169Demo = "SMGR034015003270";
        public const string LdnForSamgasNBIOTDemo = "SMGR034217999270";
        public const string LdnForItronCellDemo = "ITGG034200160271";
        public const string LdnForItronRF1sVGDemo = "ITGF030203031551";
        public const string LdnForItronGallusR1sVGDemo = "ITGF030203031551";
        public const string LdnForItronGallusR2sVGDemo = "ITGF030203031551";
        public const string LdnForItronCorusDemo = "ACGCORAds1010443";
        public const string LdnForItronGallusNetDemo = "ITGK030203031551";
        public const string LdnForLANDISGYR169Demo = "LGB0301002000016";
        public const string LdnForDigicomGatewayDemo = "DGCR030100000290";
        public const string LdnForTiesseGatewayDemo = "GWTR030100000016";
        public const string LdnForTERRANOVA169Demo = "TNVR030100000016";
        public const string LdnForTERRANOVAGatewayDemo = "TNVR030100000016";
        public const string LdnForMenoWattGatewayDemo = "MNW0301002000016";
        public const string MeteringPointIdForDemo = "12345678901234";
        public const string DeviceIdForJanz3801Demo = "C3801R4LRFPLC000001";
        public const string LdnForJanz3801Demo = "JCE1R4LRFPLC0001";
        public const string LdnForSiconiaNBIoTDemo = "MITB034117999270";
        public const string LdnForSiconiaNtcNBIoTDemo = "MITB034117999270";
        public const string LdnForSiconia169Demo = "MIT0032316431291";
        public const string LdnForIskraMT880Demo = "ISKT880M68412364";
        public const string LdnForLandisGYRZMDDemo = "LGZ761MA96125002";
        public const string LdnForEmhLZQJDemo = "XXXXXXXXXXXXXXXX";
        public const string LdnForElsterA1700Demo = "46204427";
        public const string LdnForFiorentiniSSMIcon250Demo = "FIOU031925000007";
        public const string LdnForFiorentiniRsvNBIoTDemo = "FIOR034421000045";
        public const string LdnForFiorentiniSsmIconNBIoTDemo = "FIOR034423001194";
        public const string LdnForFiorentiniSsmNtcNBIoTDemo = "FION03C422999910";
        public const string LdnForFiorentiniHMEGsmDemo = "FIOR038115006647";
        public const string LdnForFiorentiniHMIconNBIoTDemo = "FIOR037424999000";
        public const string LdnForFiorentiniSsmIcon169Demo = "FION03C022000002";
        public const string LdnForFiorentiniSsmAquoEvDemo = "FIOW034423038400";
        public const string LdnForFiorentiniAquoLora = "FIOW070123001194";
        public const string LdnForTexnoparkRseGsmDemo = "TPGR034120055490";
        public const string LdnForZennerGsmDemo = "ALCR030400028857";
        public const string LdnForZennerNBIoTDemo = "ALC030400052265";
        public const string LdnForAemEus169Demo = "AEM3034016900003";
        public const string LdnForAemEus2169Demo = "AEM2034019000123";
        public const string LdnForAemGsmDemo = "AEM2034116003858";
        public const string LdnForWaterTechWtNBIoTDemo = "WTTS034220007687";
        public const string LdnForWaterTechNtcNBIoTDemo = "WTTS034220007687";
        public const string LdnForMetersitDomusNextGprsDlmsDemo = "MTSB030501696345";
        public const string SupplyPointCodeForDemo = "12345678901234";
        public const string LdnForHPMeterItaliaGsm = "HPMF030203031551";
        public const string PdrForDemo = "12345100000200";
        public const string PdrForFiorentiniExplorerMiniDemo = "20170622000000";
        public const string LdnForMetersitGsmDemo = "MTSB034115006647";
        public const string MetrologicalFirmwareForMetersitGsmDemo = "CL0162F5";
        public const string NonMetrologicalFirmwareForMetersitGsmDemo = "A192233A";
        //see android class IECCeweGetActionSimulator
        public const string LdnForCeweDemo = "CW016199";
        public const string FirmwareVersionForCeweDemo = "2,0,0";
        public const string FirmwareVersionForElsterA1700Demo = "0,0,0";
        public const string LdnForMetersit169Demo = "MTSR034015003270";
        public const string MetrologicalFirmwareForMetersit169Demo = "14030";
        public const string NonMetrologicalFirmwareForMetersit169Demo = "35000";
        public const string LdnForMeterItaliaGsm = "MIT0032010051235";
#endif

        private static readonly Lazy<KnownDeviceModels> _instance = new Lazy<KnownDeviceModels>(() => new KnownDeviceModels());

        public static KnownDeviceModels Instance { get { return _instance.Value; } }

        private KnownDeviceModels()
        {
            _knownModels = BuildKnownDeviceModelList();
        }

        private List<IDeviceModel> _knownModels;
        private List<IDeviceModel> BuildKnownDeviceModelList()
        {
            return (new List<IDeviceModel>())
                    .AddF(new DeviceModel())

                    .AddF(new ActarisSL7000DeviceModel())
                    .AddF(new AemEusGsmDeviceModel())
                    .AddF(new AemEus169DeviceModel())
                    .AddF(new AemEus2169DeviceModel())
                    .AddF(new EmhLZQJDeviceModel())
                    .AddF(new ElsterA1700DeviceModel())
                    .AddF(new FiorentiniAquoLoraDeviceModel())
                    .AddF(new FiorentiniAquoNBIoTDeviceModel())
                    .AddF(new FiorentiniSSMIcon250LTEDeviceModel())
                    .AddF(new FiorentiniSSMIcon250LTEGen1DeviceModel())
                    .AddF(new FiorentiniSSMIcon250LTEGen2_260_248_DeviceModel())
                    .AddF(new FiorentiniSSMIcon250LTELatestGen2DeviceModel())
                    .AddF(new FiorentiniSSMIcon250LTEGen3DeviceModel())
                    .AddF(new FiorentiniRsvNBIoTDeviceModel())
                    .AddF(new FiorentiniSSMNtcNBIoTDeviceModel())
                    .AddF(new FiorentiniSSMIconNBIoTDeviceModel())
                    .AddF(new FiorentiniSSMIcon169DeviceModel())
                    .AddF(new FiorentiniHMIconNBIoTDeviceModel())
                    .AddF(new FiorentiniHMEGsmDeviceModel())
                    .AddF(new IskraMT831DeviceModel())
                    .AddF(new IskraMT851DeviceModel())
                    .AddF(new IskraMT860DeviceModel())
                    .AddF(new IskraMT880DeviceModel())
                    .AddF(new ItronGallusCellDeviceModel())
                    .AddF(new ItronGallusNetDeviceModel())
                    .AddF(new ItronGallusNetHDeviceModel())
                    .AddF(new ItronGallusNetKDeviceModel())
                    .AddF(new ItronGallusSvgBaseDeviceModel())
                    .AddF(new ItronGallusSvgR1DeviceModel())
                    .AddF(new ItronGallusSvgR2DeviceModel())
                    .AddF(new ItronRF1SvgDeviceModel())
                    .AddF(new LandisGyrZmdDlmsDeviceModel())
                    .AddF(new LandisGyrZmdIecDeviceModel())
                    .AddF(new MeterItaliaEg4Ef4GsmDeviceModel())
                    .AddF(new MeterItaliaEf4Eg4169DeviceModel())
                    .AddF(new MeterItaliaFW250601OrPreviousDeviceModel())
                    .AddF(new MeterItaliaFW250801_350400DeviceModel())
                    .AddF(new MeterItaliaFW350401OrLatestDeviceModel())
                    .AddF(new SamgasRseGsmDeviceModel())
                    .AddF(new SamgasRseGsmFwDigicomDeviceModel())
                    .AddF(new SamgasRseGsmFw301DeviceModel())
                    .AddF(new SamgasRseGsmFw302DeviceModel())
                    .AddF(new SamgasRseGsmFw500AndLatestDeviceModel())
                    .AddF(new SamgasRseNBIoTDeviceModel())
                    .AddF(new FiorentiniRseNBIoTGen2DeviceModel())
                    .AddF(new FiorentiniRseNBIoTGen3DeviceModel())
                    .AddF(new SamgasRse169DeviceModel())
                    .AddF(new SamgasRse169FwDigicomDeviceModel())
                    .AddF(new SamgasRse169FwDigicom300OrLatestDeviceModel())
                    .AddF(new SamgasRse169FiorentiniFwBaseDeviceModel())
                    .AddF(new SamgasRse169Fw400DeviceModel())
                    .AddF(new SamgasRse169Fw401DeviceModel())
                    .AddF(new SamgasRse169Fw402DeviceModel())
                    .AddF(new SamgasRse169Fw601OrLatestDeviceModel())
                    .AddF(new Siconia169DeviceModel())
                    .AddF(new SiconiaNBIoTDeviceModel())
                    .AddF(new SiconiaNtcNBIoTDeviceModel())
                    .AddF(new Siemens7EDeviceModel())
                    .AddF(new TexnoparkRseGsmDeviceModel())
                    .AddF(new TMEnelDirectDeviceModel())
                    .AddF(new TMEnelSemiDirectDeviceModel())
                    .AddF(new TMEnelGemisDeviceModel())
                    .AddF(new TMEnelGesisDeviceModel())
                    .AddF(new TMEnelGetisDeviceModel())
                    .AddF(new TMEnelGismDeviceModel())
                    .AddF(new TMEnelGissDeviceModel())
                    .AddF(new TMEnelGistDeviceModel())
                    .AddF(new WaterTechWtgsNBIoTDeviceModel())
                    .AddF(new WaterTechNtcNBIoTDeviceModel())
                    .AddF(new ZennerNBIoTDeviceModel())
                    .AddF(new ZennerGsmDeviceModel())
                    .AddF(new MetersitDn169DlmsDeviceModel())
                    .AddF(new MetersitDnNBIoTDlmsDeviceModel())
                    .AddF(new MetersitDnNBIoTDlmsFWO701DeviceModel())
                    .AddF(new MetersitDnNBIoTDlmsFWO702OrLatestDeviceModel())
                    .AddF(new MetersitDn169IecDeviceModel())
                    .AddF(new MetersitDnNBIoTIecDeviceModel())
                    .AddF(new MetersitDnNBIoTIecFWO701WithG6OrSmallerDeviceModel())
                    .AddF(new MetersitDnNBIoTIecFWO701WithG10OrGraterDeviceModel())
                    .AddF(new MetersitDnNBIoTIecFWO702OrLatestWithG6OrSmallerDeviceModel())
                    .AddF(new MetersitDnNBIoTIecFWO702OrLatestWithG10OrGraterDeviceModel())
                    .AddF(new MetersitDnGprsDlmsDeviceModel())
                    .AddF(new MetersitDnGprsDlmsFw399OrPreviousDeviceModel())
                    .AddF(new MetersitDnGprsDlmsFw400DeviceModel())
                    .AddF(new MetersitDnGprsDlmsFw401OrLatestDeviceModel())
                    .AddF(new MetersitDnGprsIecDeviceModel())
                    .AddF(new MetersitDnGprsIecFw190OrPreviousDeviceModel())
                    .AddF(new MetersitDnGprsIecFw191_399DeviceModel())
                    .AddF(new MetersitDnGprsIecFw400OrLatestDeviceModel())
                    .AddF(new MetersitCINBIoTDlms13DeviceModel())
                    .AddF(new MetersitCINBIoTIec13DeviceModel())
                    .AddF(new HPMeterItaliaGsmDeviceModel())
                    .AddF(new FiorentiniExplorerMiniDeviceModel())
                    .AddF(new FiorentiniExplorerPlusDeviceModel())
                    .AddF(new FiorentiniExplorerZeroDeviceModel())
                    .AddF(new ElgasPicoElcorDeviceModel())
                    .AddF(new MeterItaliaEcor4DeviceModel())
                    .AddF(new CplConcordiaEcor3DeviceModel())
                    .AddF(new SacofgasPhDeviceModel())
                    .AddF(new CplConcordiaEGDeviceModel())
                    .AddF(new TecnosystemCuboDeviceModel())                    
                    .AddF(new MetrixMXDeviceModel())
                    .AddF(new MetrixMX3000DeviceModel())
                    .AddF(new MetrixMX3000SDeviceModel())
                    .AddF(new TecnosystemPitagoraDeviceModel())
                    .AddF(new FiorentiniHMDeviceModel())
                    .AddF(new ItronCorusDeviceModel())
                    .AddF(new FiorentiniFastModusDeviceModel())
                    .AddF(new DigicomGatewayDeviceModel())
                    .AddF(new CplConcordiaF4DeviceModel())
                    .AddF(new FiorentiniFastModusDeviceModel())
                    .AddF(new DeDIMPFCDeviceModel())

#if DEBUG_TEST_FEATURES
                    .AddF(new FiorentiniSSMAquoDeviceModel())
#endif
;
        }

        public List<IDeviceModel> GetAllKnownDeviceModel()
        {
            return _knownModels;
        }

        public IDeviceModel GetUndefinedDeviceModel()
        {
            return GetKnownDeviceModelCore(DeviceModelKind.Undefined).Clone();
        }

        public IDeviceModel GetKnownDeviceModel(string modelKindDbValue)
        {
            DeviceModelKind modelKind;
            if (DBEnum<DeviceModelKind>.TryParseDBValue(modelKindDbValue, out modelKind))
                return GetKnownDeviceModelCore(modelKind).Clone();
            else
                return GetKnownDeviceModelCore(DeviceModelKind.Undefined).Clone();
        }

        public IDeviceModel GetKnownDeviceModel(DeviceModelKind modelKind)
        {
            return GetKnownDeviceModelCore(modelKind).Clone();
        }

        private IDeviceModel GetKnownDeviceModelCore(DeviceModelKind modelKind)
        {
            var knownModel = _knownModels.FirstOrDefault(x => x.Kind == modelKind);
            return knownModel;
        }

        public List<IDeviceModel> GetKnownDeviceModels()
        {
            return FindCore(null, null, CommunicationProfile.Undefined).Clone();
        }

        public List<IDeviceModel> GetKnownDeviceModels(string manufacturer, string type, CommunicationProfile commProfile)
        {
            return FindCore(manufacturer, type, commProfile).Clone();
        }

        public IDeviceModel Find(DeviceModelKind modelKind)
        {
            return FindCore(modelKind, DeviceModelVersionKind.Undefined).Clone();
        }

        public IDeviceModel Find(DeviceModelKind modelKind, DeviceModelVersionKind modelVersion)
        {
            return FindCore(modelKind, modelVersion).Clone();
        }

        private IDeviceModel FindCore(DeviceModelKind modelKind, DeviceModelVersionKind modelVersion)
        {
            IDeviceModel model = _knownModels.FirstOrDefault(x => x.Kind == modelKind && x.ModelVersion == modelVersion);
            return model;
        }

        public List<IDeviceModel> FindCore(string manufacturer, string type, CommunicationProfile commProfile)
        {
            IEnumerable<IDeviceModel> knownModels = _knownModels;

            if (!manufacturer.IsNullOrWhiteSpace())
                knownModels = knownModels.Where(x => x.Manufacturers.Contains(manufacturer));

            if (manufacturer == ManufacturerSamgas)
            {
                if (!type.IsNullOrWhiteSpace())
                    knownModels = knownModels.Where(x => x.Type == type);

                if (commProfile != CommunicationProfile.Undefined)
                {
                    knownModels = knownModels.Where(x => x.CommProfile == commProfile);
                }
            }

            return knownModels.ToList();
        }

        public IDeviceModel FindKnownModelOrUndefined(string serialNumber, TammMobileDeviceProtocolKind protocol)
        {
            IDeviceModel model = null;

            model = FindKnownModelsByCore(serialNumber, null, null, null, protocol, ProtocolVersion.UNDEFINED).FirstOrDefault();

            return model?.Clone() ?? new DeviceModel();
        }

        public List<IDeviceModel> FindKnownModelsBy(IDeviceIdentity desiredIdentity)
        {
            return FindKnownModelsByCore(desiredIdentity.SerialNumber.Value, desiredIdentity.NonMetrologicalFirmwareVersion.Value, desiredIdentity.DeviceId.Value, desiredIdentity.Model.Manufacturer, desiredIdentity.Model.Protocol, desiredIdentity.Model.ProtocolVersion)
                    .Clone();
        }

        public List<IDeviceModel> FindKnownModelsBy(string serialNumber, string nonMetrologicalFirmwareVersion, string deviceId, string manufacturerId, TammMobileDeviceProtocolKind protocol)
        {
            return FindKnownModelsByCore(serialNumber, nonMetrologicalFirmwareVersion, deviceId, manufacturerId, protocol, ProtocolVersion.UNDEFINED)
                    .Clone();
        }

        private List<IDeviceModel> FindKnownModelsByCore(string serialNumber, string nonMetrologicalFirmwareVersion, string deviceID, string manufacturerID, TammMobileDeviceProtocolKind protocol, ProtocolVersion protocolVersion)
        {
            List<IDeviceModel> matchedModels = new List<IDeviceModel>();

            switch (protocolVersion)
            {
                case ProtocolVersion.DLMS_LLSCP_ITRON_CORUS:
                    {
                        List<IDeviceModel> allModels = FindCore(null, null, CommunicationProfile.Gprs);
                        IEnumerable<IDeviceModel> sameProtocolModels = ExtractModelsWithProtocolCore(protocol, allModels);

                        foreach (IDeviceModel model in sameProtocolModels)
                        {
                            matchedModels.Add(model);
                        }
                    }
                    break;

                default:
                    switch (protocol)
                    {
                        case TammMobileDeviceProtocolKind.Dlms:
                            matchedModels.AddRange(FindDLMSKnownModelsByCore(serialNumber, deviceID));
                            break;

                        default:
                            List<IDeviceModel> allModels = FindCore(null, null, CommunicationProfile.Undefined);
                            IEnumerable<IDeviceModel> sameProtocolModels = ExtractModelsWithProtocolCore(protocol, allModels);
                            foreach (IDeviceModel model in sameProtocolModels)
                            {
                                matchedModels.Add(model);
                            }
                            break;
                    }
                    break;
            }

            return matchedModels;
        }

        private List<IDeviceModel> FindDLMSKnownModelsByCore(string serialNumber, string deviceId)
        {
            List<IDeviceModel> matchedModels = new List<IDeviceModel>();

            if (!serialNumber.IsNullOrWhiteSpace())
            {
                List<IDeviceModel> allModels = FindCore(null, null, CommunicationProfile.Undefined);
                IEnumerable<IDeviceModel> dlmsModels = ExtractModelsWithProtocolCore(TammMobileDeviceProtocolKind.Dlms, allModels);
                IEnumerable<IDeviceModel> sameManufacturerModels = ExtractModelsWithManufacturerCore(serialNumber.Substring(0, 3), dlmsModels);

                foreach (IDeviceModel model in sameManufacturerModels)
                {
                    if (model.Kind == DeviceModelKind.Undefined)
                        continue;

                    bool isModelFound = false;

                    if (model.Kind == DeviceModelKind.SamgasRseGsm
                        || model.Kind == DeviceModelKind.SamgasRse169
                        || model.Kind == DeviceModelKind.SamgasRseNBIoT)
                    {
                        isModelFound = (model.Kind == DeviceModelKind.SamgasRseNBIoT && SamgasRSEHelper.IsSamgasRseNBIoT(serialNumber))
                                        || (model.Kind != DeviceModelKind.SamgasRseNBIoT && SamgasRSEHelper.IsSameModel(model, serialNumber));
                    }
                    else if (model.Kind == DeviceModelKind.TexnoparkRseGsm)
                    {
                        isModelFound = TexnoparkRSEHelper.IsTexnoparkRseGSM(serialNumber);
                    }
                    else if (model.Kind == DeviceModelKind.FiorentiniHmeGsm)
                    {
                        isModelFound = FiorentiniHelper.IsFiorentiniHmeGsm(serialNumber);
                    }
                    else if (model.Kind == DeviceModelKind.FiorentiniSsmIcon250Lte)
                    {
                        isModelFound = FiorentiniHelper.IsFiorentiniSsmIcon250Lte(serialNumber);
                    }
                    else if (model.Kind == DeviceModelKind.FiorentiniHMIconNBIoT)
                    {
                        isModelFound = FiorentiniHelper.IsFiorentiniHMIconNBIoT(serialNumber);
                    }
                    else if (model.Kind == DeviceModelKind.ItronGallusNet)
                    {
                        isModelFound = ItronHelper.IsItronGallusNet(serialNumber);
                    }
                    else if (model.Kind == DeviceModelKind.ItronGallusCell)
                    {
                        isModelFound = ItronHelper.IsItronGallusCell(serialNumber);
                    }
                    else if (model.Kind == DeviceModelKind.ItronGallusSvg || model.Kind == DeviceModelKind.ItronRf1Svg)
                    {
                        isModelFound = ItronHelper.IsItronGallusSVG(serialNumber);
                    }
                    else if (model.Kind == DeviceModelKind.MetersitDomusNextGprsDlms
                        || model.Kind == DeviceModelKind.MetersitDomusNext169Dlms
                            || model.Kind == DeviceModelKind.MetersitDomusNextNBIoTDlms
                            || model.Kind == DeviceModelKind.MetersitCINBIoTDlms13)
                    {
                        isModelFound = MetersitDomusNextHelper.IsMetersitModel(serialNumber);
                    }
                    else if (model.Kind == DeviceModelKind.IskraMT880
                                || model.Kind == DeviceModelKind.ActarisSL7000
                                || model.Kind == DeviceModelKind.LandisGyrZmdDlms)
                    {
                        //TODO?
                        isModelFound = true;
                    }
                    else
                    {
                        bool unableToEvaluateNothingButManufacturerId = true;
                        isModelFound = unableToEvaluateNothingButManufacturerId;
                    }

                    if (isModelFound)
                        matchedModels.Add(model);
                }
            }

            return matchedModels;
        }

        private static IEnumerable<IDeviceModel> ExtractModelsWithProtocolCore(TammMobileDeviceProtocolKind protocol, IEnumerable<IDeviceModel> source)
        {
            var sameProtocolModels = source.Where(model => model.Kind != DeviceModelKind.Undefined
                                                    && model.Protocol == protocol);
            return sameProtocolModels;
        }

        private static IEnumerable<IDeviceModel> ExtractModelsWithManufacturerCore(string manufacturer, IEnumerable<IDeviceModel> source)
        {
            var sameManufacturerModels = source.Where(model => model.Kind != DeviceModelKind.Undefined &&
                                                               model.Manufacturers.Contains(manufacturer));
            return sameManufacturerModels;
        }

        private List<IDeviceModel> GetLicensedModels(string companyId, ITMSoftwareOptionsService swSettings)
        {
            return GetLicensedModels(null, null, CommunicationProfile.Undefined, companyId, swSettings);
        }

        private List<IDeviceModel> GetLicensedModels(string manufacturer, string type, CommunicationProfile commProfile, string companyId, ITMSoftwareOptionsService swSettings)
        {
            List<IDeviceModel> knownModels = FindCore(manufacturer, type, commProfile);
            var licensedModels = FilterByLicensedModels(knownModels, companyId, swSettings);
            return licensedModels.Clone();
        }

        public List<IDeviceModel> GetAuthorizedModels(string companyId, ITMSoftwareOptionsService swSettings, IEnumerable<string> swFeatures)
        {
            var licensedModels = GetLicensedModels(companyId, swSettings);
            var authorizedModels = licensedModels.Where(x => x.IsAuthorized(companyId, swFeatures, swSettings));

            return authorizedModels.ToList();
        }

        public List<IDeviceModel> FilterByAuthorizedModels(List<IDeviceModel> models, string companyId, ITMSoftwareOptionsService softwareSettings, IEnumerable<string> swFeatures)
        {
            var licensedModels = FilterByLicensedModels(models, companyId, softwareSettings);

            var authorizedModelKinds = GetAuthorizedModels(companyId, softwareSettings, swFeatures).Select(x => x.DeviceKind).ToList();

            var filteredModels = licensedModels.Where(x => authorizedModelKinds.Contains(x.DeviceKind));
            return filteredModels.ToList();
        }

        private List<IDeviceModel> FilterByLicensedModels(List<IDeviceModel> models, string companyId, ITMSoftwareOptionsService softwareSettings)
        {
            Dictionary<DeviceModelKind, IDeviceModel> filteredModels = new Dictionary<DeviceModelKind, IDeviceModel>();

            List<string> enabledModules = softwareSettings.GetEnabledByCompany(companyId);

            foreach (string enabledModule in enabledModules)
            {
                foreach (IDeviceModel model in models)
                {
                    if (model.DeviceModules.Contains(enabledModule) && !filteredModels.ContainsKey(model.Kind))
                    {
                        bool licensed = true;

                        if (model.CommProfile == CommunicationProfile.NFC)
                        {
                            if (enabledModule == MdmSwSettingConstants.TammMobileModuleCodeForWaterSmartMetersConfigurator)
                            {
                                licensed = enabledModules.Contains(MdmSwSettingConstants.TammMobileModuleCodeForNFCCommunicationManagement);
                            }
                            else if (enabledModule == MdmSwSettingConstants.TammMobileModuleCodeForWaterSmartMetersConfiguratorOEM)
                            {
                                licensed = enabledModules.Contains(MdmSwSettingConstants.TammMobileModuleCodeForOEMNFCCommunicationManagement);
                            }
                        }

                        if (licensed)
                            filteredModels.Add(model.Kind, model);
                    }
                }
            }

            var licensedModels = filteredModels.Values.ToList();
            return licensedModels;
        }

        public static bool IsModelLicensed(IDeviceModel model, string serialNumber, string nonMetrologicalFirmwareVersion, string companyId, ITMSoftwareOptionsService softwareSettings)
        {
            bool isLicensed = false;

            if (model is null)
                return false;

            if (serialNumber.IsNullOrWhiteSpace())
                return true; //nel dubbio non blocchiamo, vedi dispositivi CTR

            var enabledCompanyModules = softwareSettings.GetEnabledByCompany(companyId);

            if (model.Kind == DeviceModelKind.MetersitDomusNextNBIoTIec
                || model.Kind == DeviceModelKind.MetersitDomusNextNBIoTDlms
                || model.Kind == DeviceModelKind.MetersitDomusNextGprsIec
                || model.Kind == DeviceModelKind.MetersitDomusNextGprsDlms
                || model.Kind == DeviceModelKind.MetersitDomusNext169Iec
                || model.Kind == DeviceModelKind.MetersitDomusNext169Dlms
                || model.Kind == DeviceModelKind.MetersitCINBIoTIec
                || model.Kind == DeviceModelKind.MetersitCINBIoTDlms13)
            {
                if (MetersitDomusNextHelper.IsSameModel(model, serialNumber) || nonMetrologicalFirmwareVersion.IsNullOrEmpty())
                {
                    Calibro calibro = MetersitDomusNextHelper.GetCalibroFromLdn(serialNumber);

                    if (calibro != Calibro.Undefined)
                    {
                        if (calibro <= Calibro.G6)
                        {
                            if (model.CommProfile == CommunicationProfile.Gprs)
                            {
                                isLicensed = enabledCompanyModules.Any(x => x == MdmSwSettingConstants.TammMobileModuleCodeForPP4Device);
                            }
                            else if (model.CommProfile == CommunicationProfile.NBIoT)
                            {
                                isLicensed = enabledCompanyModules.Any(x => x == MdmSwSettingConstants.TammMobileModuleCodeForNBIoTDevice);
                            }
                            else if (model.CommProfile == CommunicationProfile.RF)
                            {
                                isLicensed = enabledCompanyModules.Any(x => x == MdmSwSettingConstants.TammMobileModuleCodeForPM1Device);
                            }
                        }
                        else if (calibro > Calibro.G6 && calibro <= Calibro.G40)
                            isLicensed = enabledCompanyModules.Any(x => x == MdmSwSettingConstants.TammMobileModuleCodeForDlmsFromG6ToG40Device);
                        else
                            isLicensed = enabledCompanyModules.Any(x => x == MdmSwSettingConstants.TammMobileModuleCodeForDlmsFromG40Device);
                    }
                    else
                        isLicensed = true;
                }
            }
            else if (model.Kind == DeviceModelKind.MetersitDomusNextGprsDlms)
            {
                isLicensed = enabledCompanyModules.Where(x => model.DeviceModules.Contains(x)).Count() > 0;
            }
            else if (model.Kind == DeviceModelKind.SamgasRse169
                 || model.Kind == DeviceModelKind.SamgasRseGsm
                 || model.Kind == DeviceModelKind.SamgasRseNBIoT)
            {
                if ((model.Kind == DeviceModelKind.SamgasRseNBIoT && SamgasRSEHelper.IsSamgasRseNBIoT(serialNumber))
                    || (model.Kind != DeviceModelKind.SamgasRseNBIoT && SamgasRSEHelper.IsSameModel(model, serialNumber)))
                {
                    isLicensed = enabledCompanyModules.Where(x => model.DeviceModules.Contains(x)).Count() > 0;
                }
            }
            else if (model.Kind == DeviceModelKind.FiorentiniHmeGsm
                        || model.Kind == DeviceModelKind.FiorentiniSsmIcon250Lte
                        || model.Kind == DeviceModelKind.FiorentiniRsvNBIoT
                        || model.Kind == DeviceModelKind.FiorentiniSsmNtcNBIoT
                        || model.Kind == DeviceModelKind.FiorentiniSsmIcon169)
            {
                if (FiorentiniHelper.IsSameModel(model, serialNumber))
                {
                    isLicensed = enabledCompanyModules.Where(x => model.DeviceModules.Contains(x)).Count() > 0;
                }
            }
            else if (model.Kind == DeviceModelKind.TexnoparkRseGsm)
            {
                if (TexnoparkRSEHelper.IsSameModel(model, serialNumber))
                {
                    isLicensed = enabledCompanyModules.Where(x => model.DeviceModules.Contains(x)).Count() > 0;
                }
            }
            else if (model.Kind == DeviceModelKind.ItronGallusNet
                || model.Kind == DeviceModelKind.ItronGallusCell
                || model.Kind == DeviceModelKind.ItronGallusSvg)
            {
                if (ItronHelper.IsSameModel(model, serialNumber))
                {
                    isLicensed = enabledCompanyModules.Where(x => model.DeviceModules.Contains(x)).Count() > 0;
                }
            }
            else
            {
                //verifico solo di avere i moduli sw associati al modello
                isLicensed = enabledCompanyModules.Where(x => model.DeviceModules.Contains(x)).Count() > 0;
            }

            return isLicensed;
        }
    }
}
