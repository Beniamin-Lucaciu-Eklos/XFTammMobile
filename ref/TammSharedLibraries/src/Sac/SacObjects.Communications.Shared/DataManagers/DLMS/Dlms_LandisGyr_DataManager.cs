using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents;
using static SACObjects.Communications.DataManagers.DlmsDataManagerHelper;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.DataManagers
{
    public class Dlms_LandisGyr_DataManager : Dlms_DataManager
    {
        readonly DlmsProfileElement LandisQuarter_ProfileElement = new DlmsProfileElement(DataHelper.Period.QuarterHour, DlmsObjectId.LoadProfileRecordingPeriod1, new CapturedEntityDescriptor[]
                {
                    new CapturedEntityDescriptor(OutType.Clock,                OutType.None,         DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.StatoDispositivo,     OutType.None,         DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.EP_15,                OutType.EP_15,        DlmsDataType.DoubleLong,         DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EQInd_15,             OutType.EQInd_15,     DlmsDataType.DoubleLong,         DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EQexpCap_15,          OutType.EQexpCap_15,  DlmsDataType.DoubleLong,         DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EPexp_15,             OutType.EPexp_15,     DlmsDataType.DoubleLong,         DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EQCap_15,             OutType.EQCap_15,     DlmsDataType.DoubleLong,         DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EQexpInd_15,          OutType.EQexpInd_15,  DlmsDataType.DoubleLong,         DecimateUnitConverter)
                });

        readonly DlmsProfileElement LandisBilling_ProfileElement = new DlmsProfileElement(DataHelper.Period.Billing, DlmsObjectId.Dbase_Billing_Period_Schema1_L, new CapturedEntityDescriptor[]
                {
                    new CapturedEntityDescriptor(OutType.Clock,                OutType.None, DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.Parametri,            OutType.DFA,  DlmsDataType.DoubleLongUnsigned),               //Counter
                    new CapturedEntityDescriptor(OutType.EEA_m,                OutType.DFA, 1, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EEA_m,                OutType.DFA, 2, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EEA_m,                OutType.DFA, 3, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EEA_m,                OutType.DFA, 4, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERInd_m,             OutType.DFA, 1, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERInd_m,             OutType.DFA, 2, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERInd_m,             OutType.DFA, 3, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERInd_m,             OutType.DFA, 4, DlmsDataType.Long64, DecimateUnitConverter),

                    new CapturedEntityDescriptor(OutType.EERCap_m,             OutType.DFA, 1, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERCap_m,             OutType.DFA, 2, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERCap_m,             OutType.DFA, 3, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERCap_m,             OutType.DFA, 4, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EEAexp_m,             OutType.DFA, 1, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EEAexp_m,             OutType.DFA, 2, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EEAexp_m,             OutType.DFA, 3, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EEAexp_m,             OutType.DFA, 4, DlmsDataType.Long64, DecimateUnitConverter),

                    new CapturedEntityDescriptor(OutType.EERexpCap_m,          OutType.DFA, 1, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERexpCap_m,          OutType.DFA, 2, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERexpCap_m,          OutType.DFA, 3, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERexpCap_m,          OutType.DFA, 4, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERexpInd_m,          OutType.DFA, 1, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERexpInd_m,          OutType.DFA, 2, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERexpInd_m,          OutType.DFA, 3, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERexpInd_m,          OutType.DFA, 4, DlmsDataType.Long64, DecimateUnitConverter),

                    new CapturedEntityDescriptor(OutType.EMaxP_m,              OutType.DFA, 1, DlmsDataType.DoubleLong, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.ETimeStampMaxP_m,     OutType.DFA, 1, DlmsDataType.OctetString, null),
                    new CapturedEntityDescriptor(OutType.EMaxP_m,              OutType.DFA, 2, DlmsDataType.DoubleLong, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.ETimeStampMaxP_m,     OutType.DFA, 2, DlmsDataType.OctetString, null),
                    new CapturedEntityDescriptor(OutType.EMaxP_m,              OutType.DFA, 3, DlmsDataType.DoubleLong, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.ETimeStampMaxP_m,     OutType.DFA, 3, DlmsDataType.OctetString, null),
                    new CapturedEntityDescriptor(OutType.EMaxP_m,              OutType.DFA, 4, DlmsDataType.DoubleLong, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.ETimeStampMaxP_m,     OutType.DFA, 4, DlmsDataType.OctetString, null),

                    new CapturedEntityDescriptor(OutType.EMaxPexp_m,           OutType.DFA, 1, DlmsDataType.DoubleLong, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.ETimeStampMaxPexp_m,  OutType.DFA, 1, DlmsDataType.OctetString, null),
                    new CapturedEntityDescriptor(OutType.EMaxPexp_m,           OutType.DFA, 2, DlmsDataType.DoubleLong, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.ETimeStampMaxPexp_m,  OutType.DFA, 2, DlmsDataType.OctetString, null),
                    new CapturedEntityDescriptor(OutType.EMaxPexp_m,           OutType.DFA, 3, DlmsDataType.DoubleLong, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.ETimeStampMaxPexp_m,  OutType.DFA, 3, DlmsDataType.OctetString, null),
                    new CapturedEntityDescriptor(OutType.EMaxPexp_m,           OutType.DFA, 4, DlmsDataType.DoubleLong, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.ETimeStampMaxPexp_m,  OutType.DFA, 4, DlmsDataType.OctetString, null),

                    new CapturedEntityDescriptor(OutType.Tot_EP_pf,            OutType.DFA,  DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EQInd_pf,         OutType.DFA,  DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EQexpCap_pf,      OutType.DFA,  DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EPexp_pf,         OutType.DFA,  DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EQCap_pf,         OutType.DFA,  DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EQexpInd_pf,      OutType.DFA,  DlmsDataType.Long64, DecimateUnitConverter),
                });

        readonly DlmsProfileElement LandisBilling_ProfileElement_LongV1 = new DlmsProfileElement(DataHelper.Period.Billing, DlmsObjectId.Dbase_Billing_Period_Schema1_L, new CapturedEntityDescriptor[]
              {
                    new CapturedEntityDescriptor(OutType.Clock,                OutType.None, DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.Parametri,            OutType.DFA,  DlmsDataType.DoubleLongUnsigned),               //Counter
                    new CapturedEntityDescriptor(OutType.EEA_m,                OutType.DFA, 1, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EEA_m,                OutType.DFA, 2, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EEA_m,                OutType.DFA, 3, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EEA_m,                OutType.DFA, 4, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERInd_m,             OutType.DFA, 1, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERInd_m,             OutType.DFA, 2, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERInd_m,             OutType.DFA, 3, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERInd_m,             OutType.DFA, 4, DlmsDataType.Long64, DecimateUnitConverter),

                    new CapturedEntityDescriptor(OutType.EERCap_m,             OutType.DFA, 1,  DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERCap_m,             OutType.DFA, 2, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERCap_m,             OutType.DFA, 3, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERCap_m,             OutType.DFA, 4, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EEAexp_m,             OutType.DFA, 1, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EEAexp_m,             OutType.DFA, 2, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EEAexp_m,             OutType.DFA, 3, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EEAexp_m,             OutType.DFA, 4, DlmsDataType.Long64, DecimateUnitConverter),

                    new CapturedEntityDescriptor(OutType.EERexpCap_m,          OutType.DFA, 1, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERexpCap_m,          OutType.DFA, 2, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERexpCap_m,          OutType.DFA, 3, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERexpCap_m,          OutType.DFA, 4, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERexpInd_m,          OutType.DFA, 1, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERexpInd_m,          OutType.DFA, 2, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERexpInd_m,          OutType.DFA, 3, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERexpInd_m,          OutType.DFA, 4, DlmsDataType.Long64, DecimateUnitConverter),

                    new CapturedEntityDescriptor(OutType.EMaxP_m,              OutType.DFA, 1, DlmsDataType.DoubleLong, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.ETimeStampMaxP_m,     OutType.DFA, 1, DlmsDataType.OctetString, null),
                    new CapturedEntityDescriptor(OutType.EMaxP_m,              OutType.DFA, 2, DlmsDataType.DoubleLong, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.ETimeStampMaxP_m,     OutType.DFA, 2, DlmsDataType.OctetString, null),
                    new CapturedEntityDescriptor(OutType.EMaxP_m,              OutType.DFA, 3, DlmsDataType.DoubleLong, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.ETimeStampMaxP_m,     OutType.DFA, 3, DlmsDataType.OctetString, null),
                    new CapturedEntityDescriptor(OutType.EMaxP_m,              OutType.DFA, 4, DlmsDataType.DoubleLong, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.ETimeStampMaxP_m,     OutType.DFA, 4, DlmsDataType.OctetString, null),

                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.OctetString),

                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.OctetString),

                    new CapturedEntityDescriptor(OutType.EMaxPexp_m,           OutType.DFA, 1, DlmsDataType.DoubleLong, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.ETimeStampMaxPexp_m,  OutType.DFA, 1, DlmsDataType.OctetString, null),
                    new CapturedEntityDescriptor(OutType.EMaxPexp_m,           OutType.DFA, 2, DlmsDataType.DoubleLong, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.ETimeStampMaxPexp_m,  OutType.DFA, 2, DlmsDataType.OctetString, null),
                    new CapturedEntityDescriptor(OutType.EMaxPexp_m,           OutType.DFA, 3, DlmsDataType.DoubleLong, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.ETimeStampMaxPexp_m,  OutType.DFA, 3, DlmsDataType.OctetString, null),
                    new CapturedEntityDescriptor(OutType.EMaxPexp_m,           OutType.DFA, 4, DlmsDataType.DoubleLong, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.ETimeStampMaxPexp_m,  OutType.DFA, 4, DlmsDataType.OctetString, null),

                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.OctetString),

                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.OctetString),

                    new CapturedEntityDescriptor(OutType.Tot_EP_pf,            OutType.DFA,  DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EQInd_pf,         OutType.DFA,  DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EQexpCap_pf,      OutType.DFA,  DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EPexp_pf,         OutType.DFA,  DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EQCap_pf,         OutType.DFA,  DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EQexpInd_pf,      OutType.DFA,  DlmsDataType.Long64, DecimateUnitConverter),
              });

        readonly DlmsProfileElement LandisBilling_ProfileElement_LongV2 = new DlmsProfileElement(DataHelper.Period.Billing, DlmsObjectId.Dbase_Billing_Period_Schema1_L, new CapturedEntityDescriptor[]
             {
                    new CapturedEntityDescriptor(OutType.Clock,                OutType.None, DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.Parametri,            OutType.DFA,  DlmsDataType.DoubleLongUnsigned),               //Counter
                    new CapturedEntityDescriptor(OutType.EEA_m,                OutType.DFA, 1, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EEA_m,                OutType.DFA, 2, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EEA_m,                OutType.DFA, 3, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EEA_m,                OutType.DFA, 4, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERInd_m,             OutType.DFA, 1, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERInd_m,             OutType.DFA, 2, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERInd_m,             OutType.DFA, 3, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERInd_m,             OutType.DFA, 4, DlmsDataType.Long64, DecimateUnitConverter),

                    new CapturedEntityDescriptor(OutType.EERCap_m,             OutType.DFA, 1, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERCap_m,             OutType.DFA, 2, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERCap_m,             OutType.DFA, 3, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERCap_m,             OutType.DFA, 4, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EEAexp_m,             OutType.DFA, 1, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EEAexp_m,             OutType.DFA, 2, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EEAexp_m,             OutType.DFA, 3, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EEAexp_m,             OutType.DFA, 4, DlmsDataType.Long64, DecimateUnitConverter),

                    new CapturedEntityDescriptor(OutType.EERexpCap_m,          OutType.DFA, 1, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERexpCap_m,          OutType.DFA, 2, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERexpCap_m,          OutType.DFA, 3, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERexpCap_m,          OutType.DFA, 4, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERexpInd_m,          OutType.DFA, 1, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERexpInd_m,          OutType.DFA, 2, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERexpInd_m,          OutType.DFA, 3, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERexpInd_m,          OutType.DFA, 4, DlmsDataType.Long64, DecimateUnitConverter),

                    new CapturedEntityDescriptor(OutType.EMaxP_m,              OutType.DFA, 1, DlmsDataType.DoubleLong, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.ETimeStampMaxP_m,     OutType.DFA, 1, DlmsDataType.OctetString, null),
                    new CapturedEntityDescriptor(OutType.EMaxP_m,              OutType.DFA, 2, DlmsDataType.DoubleLong, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.ETimeStampMaxP_m,     OutType.DFA, 2, DlmsDataType.OctetString, null),
                    new CapturedEntityDescriptor(OutType.EMaxP_m,              OutType.DFA, 3, DlmsDataType.DoubleLong, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.ETimeStampMaxP_m,     OutType.DFA, 3, DlmsDataType.OctetString, null),
                    new CapturedEntityDescriptor(OutType.EMaxP_m,              OutType.DFA, 4, DlmsDataType.DoubleLong, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.ETimeStampMaxP_m,     OutType.DFA, 4, DlmsDataType.OctetString, null),

                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.OctetString),

                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.OctetString),

                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.OctetString),

                    new CapturedEntityDescriptor(OutType.EMaxPexp_m,           OutType.DFA, 1, DlmsDataType.DoubleLong, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.ETimeStampMaxPexp_m,  OutType.DFA, 1, DlmsDataType.OctetString, null),
                    new CapturedEntityDescriptor(OutType.EMaxPexp_m,           OutType.DFA, 2, DlmsDataType.DoubleLong, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.ETimeStampMaxPexp_m,  OutType.DFA, 2, DlmsDataType.OctetString, null),
                    new CapturedEntityDescriptor(OutType.EMaxPexp_m,           OutType.DFA, 3, DlmsDataType.DoubleLong, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.ETimeStampMaxPexp_m,  OutType.DFA, 3, DlmsDataType.OctetString, null),
                    new CapturedEntityDescriptor(OutType.EMaxPexp_m,           OutType.DFA, 4, DlmsDataType.DoubleLong, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.ETimeStampMaxPexp_m,  OutType.DFA, 4, DlmsDataType.OctetString, null),

                    new CapturedEntityDescriptor(OutType.Tot_EP_pf,            OutType.DFA,  DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EQInd_pf,         OutType.DFA,  DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EQexpCap_pf,      OutType.DFA,  DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EPexp_pf,         OutType.DFA,  DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EQCap_pf,         OutType.DFA,  DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EQexpInd_pf,      OutType.DFA,  DlmsDataType.Long64, DecimateUnitConverter),
             });

        readonly DlmsProfileElement LandisBilling_ProfileElement_short = new DlmsProfileElement(DataHelper.Period.Billing, DlmsObjectId.Dbase_Billing_Period_Schema1_L, new CapturedEntityDescriptor[]
               {
                    new CapturedEntityDescriptor(OutType.Clock,                OutType.None, DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.Parametri,            OutType.DFA,  DlmsDataType.DoubleLongUnsigned),               //Counter
                    new CapturedEntityDescriptor(OutType.EEA_m,                OutType.DFA, 1, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERInd_m,             OutType.DFA, 1, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERCap_m,             OutType.DFA, 1, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EEAexp_m,             OutType.DFA, 1, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERexpCap_m,          OutType.DFA, 1, DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EERexpInd_m,          OutType.DFA, 1, DlmsDataType.Long64, DecimateUnitConverter),

                    new CapturedEntityDescriptor(OutType.EMaxP_m,              OutType.DFA, 1, DlmsDataType.DoubleLong, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.ETimeStampMaxP_m,     OutType.DFA, 1, DlmsDataType.OctetString, null),
                    new CapturedEntityDescriptor(OutType.EMaxPexp_m,           OutType.DFA, 1, DlmsDataType.DoubleLong, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.ETimeStampMaxPexp_m,  OutType.DFA, 1, DlmsDataType.OctetString, null),

                    new CapturedEntityDescriptor(OutType.Tot_EP_pf,            OutType.DFA,  DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EQInd_pf,         OutType.DFA,  DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EQexpCap_pf,      OutType.DFA,  DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EPexp_pf,         OutType.DFA,  DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EQCap_pf,         OutType.DFA,  DlmsDataType.Long64, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EQexpInd_pf,      OutType.DFA,  DlmsDataType.Long64, DecimateUnitConverter),
               });

        readonly DateTime DTI;

        /// <summary>
        /// Indica se il bit di misura disturbata debba o no invalidare la misura quartoraria (parametro in app.config)
        /// </summary>
        readonly bool HideDisturbedValidationLandis = false;

        public Dlms_LandisGyr_DataManager(DateTime dti)
            : base()
        {
            //TMBL [SHARING Configuration]
            HideDisturbedValidationLandis = SacApplication.Current.Options.HideDisturbedValidationLandis;

            BaseTime = new TimeZoneHelper(TimeZoneHelper.OFG_STANDARD_ELE, TimeZoneHelper.Zone.West_Europe_Standard_Time, true);    //Mezzanotte

            ActualLogSources.Insert(DlmsObjectId.EventLog1, LogSource.standard);
            ActualDBases.Add(LandisQuarter_ProfileElement);
            ActualDBases.Add(LandisBilling_ProfileElement);
            base.validity_for_missing_values = ValidityCheck.Ok;
            DTI = dti;
        }

        bool MisuraDiPowerUp = false;

        #region Ridefinizione classe per Log Eventi specifico Landis+Gyr ======================================================

        public class EventLog_Landis : EventLog
        {
            public UInt32 Status { get; set; }
            public string ErrorObject { get; set; } //??
        }

        #endregion

        #region Data validation ===============================================================================================

        protected override int Compensate(int delta)
        {
            return delta - 1;
        }

        protected override List<MeasureDescriptor> ClearResult(List<MeasureDescriptor> lResult, DlmsProfileElement elemento)
        {
            if (elemento.Obis != DlmsObjectId.LoadProfileRecordingPeriod1)
                return lResult;

            // Gestione della fine DST (giornata con un'ora in più). Il campione con timestamp 02:00 compare 2 volte ed il secondo va scartato
            // perchè è un doppione di quello precedente (serve solo ad indicare il passaggio)
            // Non posso basarmi sul bit di DST perchè alcuni Landis hanno una gestione diversa di tale bit

            //bool IsEndOfDST = (lResult[0].Timestamp_R.Date == CalendarHelper.GetEndOfDaylightSaving(lResult[0].Timestamp_R.Year).Date) ? true : false;

            //if (IsEndOfDST)
            //{
            //    bool TrovatoPrimodue = false;
            //    for(int i=0;i<lResult.Count;i+=6)
            //    {
            //        if (lResult[i].Timestamp_R.TimeOfDay==TimeSpan.FromHours(2))
            //        {
            //            if (!TrovatoPrimodue)
            //            {
            //                TrovatoPrimodue = true;
            //            }
            //            else
            //            {
            //                lResult[i].Check = ValidityCheck.SkipSavingForBug;
            //                lResult[i + 1].Check = ValidityCheck.SkipSavingForBug;
            //                lResult[i + 2].Check = ValidityCheck.SkipSavingForBug;
            //                lResult[i + 3].Check = ValidityCheck.SkipSavingForBug;
            //                lResult[i + 4].Check = ValidityCheck.SkipSavingForBug;
            //                lResult[i + 5].Check = ValidityCheck.SkipSavingForBug;
            //                break;
            //            }
            //        }
            //    }
            //}


            // Gestione inizio DST (giornata con un'ora in meno). Il campione delle delle 3 va scartato perchè è uguale a quello precedente
            //if (lResult[0].Timestamp_R.Date == CalendarHelper.GetStartOfDaylightSaving(lResult[0].Timestamp_R.Year).Date)
            //{
            //    for (int i = 0; i < lResult.Count; i += 6)
            //    {
            //        if (lResult[i].Timestamp_R.TimeOfDay == TimeSpan.FromHours(3))
            //        {                     
            //            lResult[i].Check = ValidityCheck.SkipSavingForBug;
            //            lResult[i + 1].Check = ValidityCheck.SkipSavingForBug;
            //            lResult[i + 2].Check = ValidityCheck.SkipSavingForBug;
            //            lResult[i + 3].Check = ValidityCheck.SkipSavingForBug;
            //            lResult[i + 4].Check = ValidityCheck.SkipSavingForBug;
            //            lResult[i + 5].Check = ValidityCheck.SkipSavingForBug;
            //            break;                       
            //        }
            //    }
            //}

            // Se c'è una ValidityCheck=OutOfRange è un SetClock e quindi la misura invalida precedente la buttiamo e quella invalida 
            // successiva la sommiamo a quella OutofRange e la dichiariamo valida.
            // Se il clock è riportato indietro nel quarto d'ora precedente alla fine ci saranno 2 campioni con la stessa data
            // ed il secondo verrebbe filtrato. Allora li sommiamo e cancelliamo il primo
            const int NumeroProfileElement = 6;
            int NumeroDiCampioni = lResult.Count;

            // In lResult, per ogni timestamp, ci sono le misure di tutte e sei i tipi di misure (attiva, reattiva ecc)
            for (int i = 0; i < NumeroDiCampioni; i += NumeroProfileElement)
            {
                if (lResult[i].Check == ValidityCheck.Service)
                {
                    MergeAndMarkForRemove_New(lResult, i, NumeroProfileElement, NumeroDiCampioni);
                }
            }
            return lResult.Where(t => t.Check != ValidityCheck.SkipSavingForBug).ToList();
        }

        // Per il Landis sommiamo i valori che hanno lo stesso timestamp perchè generati da un set del clock
        protected override void Insert(MeasureDescriptor item, MeterTrace mt, int n)
        {
            mt.Check[n] = (mt.Check[n] == ValidityCheck.Invalid) ? ValidityCheck.Invalid : item.Check;
            mt.Values[n] += item.Valore;
        }

        void MergeAndMarkForRemove_New(List<MeasureDescriptor> lMisure, int i, int NumeroProfileElement, int NumeroDiCampioni)
        {
            //La misura precedente si invalida
            MarkPreviousRecordForRemove(lMisure, i, NumeroProfileElement);

            //Questa misura la sommiamo alla successiva (se non è l'ultima) e la cancello, quella successiva quindi si trasforma in valida 

            if (i < (NumeroDiCampioni - NumeroProfileElement))
            {
                MergeRecords(lMisure, i, i + NumeroProfileElement, NumeroProfileElement);
            }
            else
            {
                //Caso in cui il SetClock si è presentato nell'ultimo campione. Non dovrebbe mai accadere.
                // Potrei prenderlo valido o invalido, scelgo di invalidarlo
                for (int z = i; z < i + NumeroProfileElement; z++)
                {
                    lMisure[z].Check = ValidityCheck.Invalid;
                }
            }
        }

        //void MergeAndMarkForRemove(List<MeasureDescriptor> lMisure, int i, int NumeroProfileElement, int NumeroDiCampioni)
        //{
        //    //La misura precedente invalida
        //    MarkPreviousRecordForRemove(lMisure, i, NumeroProfileElement);
        //    // Cerco il caso in cui il set del clock ha provocato un avanzamento del tempo tale per cui sono finito nel quarto d'ora successivo
        //    int periodo_New = (int)(lMisure[i].Timestamp_R.TimeOfDay.Ticks / TimeSpan.FromMinutes(15).Ticks);
        //    int periodo_Old = (int)(lMisure[i - NumeroProfileElement].Timestamp_R.TimeOfDay.Ticks / TimeSpan.FromMinutes(15).Ticks);

        //    if (periodo_New > periodo_Old)
        //    {
        //        HandleForwardJump(lMisure, i, NumeroProfileElement, periodo_New * 15);
        //    }
        //    else
        //    {
        //        //Questa misura la somma alla successiva (se non è l'ultima) e la cancello
        //        //Quella successiva invalida la rendo valida
        //        if (i < (NumeroDiCampioni - NumeroProfileElement))
        //        {
        //            MergeRecords(lMisure, i, i + NumeroProfileElement, NumeroProfileElement);
        //            // Caso in cui ho rimesso il clock andando indietro nel periodo precedente: ho 2 timestamp uguali da sommare
        //            if (i >= 2 * NumeroProfileElement)
        //            {
        //                if (lMisure[i - 2 * NumeroProfileElement].Timestamp_R == lMisure[i + NumeroProfileElement].Timestamp_R)
        //                {
        //                    MergeRecords(lMisure, i - 2 * NumeroProfileElement, i + NumeroProfileElement, NumeroProfileElement);
        //                }
        //            }
        //        }
        //        else
        //        {
        //            //Caso in cui il SetClock si è presentato nell'ultimo campione. Non dovrebbe mai accadere.
        //            // Potrei prenderlo valido o invalido, scelgo di invalidarlo
        //            for (int z = i; z < i + NumeroProfileElement; z++)
        //            {
        //                lMisure[z].Check = ValidityCheck.Invalid;
        //            }
        //        }
        //    }
        //}

        void MarkPreviousRecordForRemove(List<MeasureDescriptor> lMisure, int i, int record_length)
        {
            if (i >= record_length)
            {
                for (int j = i - record_length; j < i; j++)
                    lMisure[j].Check = ValidityCheck.SkipSavingForBug;
            }
        }

        //Il campione con il clock set diventa valido ed il timestamp va a rimpiazzare la mancanza del timestamp a cavallo
        void HandleForwardJump(List<MeasureDescriptor> lMisure, int i, int record_length, int time_in_minutes)
        {
            DateTime NewTimestamp = lMisure[i].Timestamp_R.Date + TimeSpan.FromMinutes(time_in_minutes);
            for (int z = i; z < i + record_length; z++)
            {
                lMisure[z].Timestamp_R = NewTimestamp;
                lMisure[z].Check = ValidityCheck.Ok;
                lMisure[z + record_length].Check = ValidityCheck.Ok;
            }
        }

        void MergeRecords(List<MeasureDescriptor> lMisure, int skip_record, int valid_record, int record_length)
        {
            for (int i = 0; i < record_length; i++)
            {
                lMisure[i + valid_record].Valore += lMisure[i + skip_record].Valore;
                lMisure[i + skip_record].Check = ValidityCheck.SkipSavingForBug;
                lMisure[i + valid_record].Check = ValidityCheck.Ok;
            }
        }

        protected override List<MeasureDescriptor> AutoEstrazioneValori(CapturedEntityDescriptor[] elemento, XmlNodeList nodeList, DateTime dtTimeStamp_R, ValidityCheck vStato)
        {
            if (vStato == ValidityCheck.SkipSavingForBug)
            {
                //In questo caso c'è stato un power up e la misura non c'è
                return new List<MeasureDescriptor>(0);
            }
            //Se il timestamp non è un multiplo di 15 minuti vuol dire che è un power down (se è valida).
            //Traslo il timestamp al quarto d'ora successivo per facilitare l'analisi successiva 
            if (vStato == ValidityCheck.Ok)
                TraslaMisuraSeNonQuartoraria(ref dtTimeStamp_R);
            return base.AutoEstrazioneValori(elemento, nodeList, dtTimeStamp_R, vStato);
        }

        /// <summary>
        /// Approssima il timestamp al quarto d'ora per eccesso
        /// Capita in caso di di Power Down
        /// </summary>
        /// <param name="dt_PD">timestamp da approssimare</param>
        private void TraslaMisuraSeNonQuartoraria(ref DateTime dt_PD)
        {
            long ts = (dt_PD.TimeOfDay.Ticks % TimeSpan.FromMinutes(15).Ticks);

            if (ts >= TimeSpan.FromMinutes(1).Ticks)
            {
                long minuti_del_giorno = 15 * ((dt_PD.TimeOfDay.Ticks / TimeSpan.FromMinutes(15).Ticks) + 1);
                dt_PD = new DateTime(dt_PD.Year, dt_PD.Month, dt_PD.Day) + TimeSpan.FromMinutes(minuti_del_giorno);
            }
        }

        protected override ValidityCheck CheckRecordValidity(DlmsObjectId obisId, byte[] status)
        {
            switch (obisId)
            {
                case DlmsObjectId.LoadProfileRecordingPeriod1:
                    return CheckStatusForDbase15(status);
                case DlmsObjectId.Dbase_Billing_Period_Schema1_L:
                    return ValidityCheck.Ok;
            }
            return base.CheckRecordValidity(obisId, status);
        }

        /// <summary>
        /// Recupera i dati registrati al momento del giorno di inizio DST
        /// </summary>
        /// <param name="dt_D">Timestamp del Device</param>
        /// <returns>Timestamp Remoto</returns>
        protected override DateTime TimeConversionError(DateTime dt_D)
        {
            //Se la data è inesistente è il campione delle ore 2 con valori validi 
            if (!BaseTime.Device.IsInvalidTime(dt_D))
                return DateTime.MinValue;
            dt_D += TimeSpan.FromHours(1);
            DateTime dt_R = BaseTime.ConvertDeviceToRemoteTime(dt_D);
            return dt_R - TimeSpan.FromHours(1);
        }

        #endregion

        // Il Dbase_Billing_Period_Schema1_L ha un numero variabile di picchi di potenza, quindi vengono rimossi quelli oltre il 4to per mantenere la struttura dell'xml 
        // digeribile nel post process
        protected override void FilterXmlPostProcessUnit(ref DlmsProfileElement elemento, ref XmlDocument docXmlResponse)
        {
            if (elemento.Obis == DlmsObjectId.Dbase_Billing_Period_Schema1_L)
            {
                FilterXmlBillingPeriod(ref docXmlResponse, ref elemento);
            }
            SetCorrectScaler(elemento);
        }


        public void FilterXmlBillingPeriod(ref XmlDocument xmlDocResponse, ref DlmsProfileElement elemento)
        {
            XmlNodeList records = xmlDocResponse.SelectNodes("//Data/Array/Structure");
            XmlNode N = records[0];
            if (N != null)
            {
                int NumeroParametri = N.SelectNodes("descendant::*").Count;

                //In base alla lunghezza dell'xml decido quale tra i profili noti devo caricare. 
                // Se è tra uno di quelli non conosciuti applico lo stesso meccanismo di prima che cancella i massimi non attesi

                switch (NumeroParametri)
                {
                    case 18:
                        elemento = LandisBilling_ProfileElement_short;
                        break;
                    case 48:
                        //E' quello standard, non c'è bisogno di fare nulla
                        break;
                    case 80:
                        elemento = LandisBilling_ProfileElement_LongV1;
                        break;
                    case 72:
                        elemento = LandisBilling_ProfileElement_LongV2;
                        break;
                    default:
                        LoggerManager.Warn("Unknown Billing profile, used default");
                        CutMax(ref records);
                        break;
                }
            }
        }

        protected void CutMax(ref XmlNodeList records)
        {
            foreach (XmlNode record in records)
            {
                XmlNodeList nodeList = record.SelectNodes("DoubleLong");

                if (nodeList == null || nodeList.Count == 0 || nodeList.Count <= 8)
                    continue;
                // Rimuove quelli dalla posizione 9 (indice 8) in poi (sono coppie DoubleLong, che contiene il picco, e OctetString che contiene il timestamp)
                // sull'ipotesi che i primi siano i picchi maggiori, quindi quelli che vengono dopo l'8 sono ininfluenti come dati
                for (int i = nodeList.Count - 1; i >= 8; i--)
                {
                    record.RemoveChild(nodeList[i].NextSibling);    // Remove the octet-string
                    record.RemoveChild(nodeList[i]);                // Remove the double-long
                }
            }
        }

        #region DbaseBilling ==================================================================================================

        static HashSet<OutType> Fascia4_somma = new HashSet<OutType> { OutType.EEA_m, OutType.EERInd_m, OutType.EERCap_m, OutType.EEAexp_m, OutType.EERexpCap_m, OutType.EERexpInd_m };
        static HashSet<OutType> Fascia4_massimo = new HashSet<OutType> { OutType.PiccoPotAtt_pf, OutType.PiccoPotAttExp_pf };

        protected override List<MeterReading> BuildBillingMeterReadings(DateTime dtRef, IEnumerable<MeasureDescriptor> letture)
        {
            //Non costruisco la tabella ma lascio le misure di fine mese
            //Occorre recuperare la "Fascia 4" che abbiamo deciso di aggiungere alla "Fascia 1"
            foreach (MeasureDescriptor item in letture.Where(t => t.Fascia == 4))
            {
                MeasureDescriptor md_temp = letture.FirstOrDefault(t => t.Fascia == 1 && t.Grandezza == item.Grandezza && t.Timestamp_R == item.Timestamp_R);
                if (md_temp == null)
                {
                    item.Fascia = 1;
                }
                else
                {
                    //Consumi
                    if (Fascia4_somma.Contains(item.Grandezza))
                    {
                        md_temp.Valore += item.Valore;  //Validity?
                    }
                    //Massimi
                    else if (Fascia4_massimo.Contains(item.Grandezza) && item.Valore > md_temp.Valore)
                        md_temp.Valore = item.Valore;
                    //Timestamp e altre misure non sommabili le lascio perdere
                }
            }
            return null;
        }

        //protected override MeterTable BuildBillingTable(DateTime dtRef, IEnumerable<MeasureDescriptor> letture)
        //{
        //    //Non costruisco la tabella ma lascio le misure di fine mese
        //    //Occorre recuperare la "Fascia 4" che abbiamo deciso di aggiungere alla "Fascia 1"
        //    foreach (MeasureDescriptor item in letture.Where(t => t.Fascia == 4))
        //    {
        //        MeasureDescriptor md_temp = letture.FirstOrDefault(t => t.Fascia == 1 && t.Grandezza == item.Grandezza && t.Timestamp_R == item.Timestamp_R);
        //        if (md_temp == null)
        //        {
        //            item.Fascia = 1;
        //        }
        //        else
        //        {
        //            //Consumi
        //            if (Fascia4_somma.Contains(item.Grandezza))
        //            {
        //                md_temp.Valore += item.Valore;  //Validity?
        //            }
        //            //Massimi
        //            else if (Fascia4_massimo.Contains(item.Grandezza) && item.Valore > md_temp.Valore)
        //                md_temp.Valore = item.Valore;
        //            //Timestamp e altre misure non sommabili le lascio perdere
        //        }
        //    }
        //    return null;
        //    /*
        //    ElectricalBillingTable dBaseBilling = new ElectricalBillingTable();
        //    dBaseBilling.Channel = 0;
        //    dBaseBilling.DataS = dtRef; //BaseTime.StandardTime(dtRef) non è necessaria perchè i LANDIS sono con OFG = 0
        //    dBaseBilling.Check = ValidityCheck.Ok;  //Valore di default poi modificato in base ai Check dei componenti
        //    dBaseBilling.Tipo = TipoTable.TableDatiFattElettrico;
        //    //dBaseBilling.Counter = 
        //    double dEEA_F4, dEERInd_F4, dEERCap_F4, dEEAexp_F4, dEERexpCap_F4, dEERexpInd_F4, dEMaxP_F4, dEMaxQ_F4;
        //    dEEA_F4 = dEERInd_F4 = dEERCap_F4 = dEEAexp_F4 = dEERexpCap_F4 = dEERexpInd_F4 = dEMaxP_F4 = dEMaxQ_F4 = 0;
        //    ClockValue cvETimeStampMaxP_F4, cvETimeStampMaxQ_F4;
        //    cvETimeStampMaxP_F4 = cvETimeStampMaxQ_F4 = null;
        //    HashSet<OutType> hsPresences = new HashSet<OutType>();  //Contatore per le grandezze
        //    foreach (var item in letture)
        //    {
        //        switch (item.PhysicalQuantity)
        //        {
        //            case OutType.Parametri:
        //                dBaseBilling.Counter = (uint)item.Valore;
        //                break;
        //            case OutType.EEA_F1_m:
        //                dBaseBilling.EEA_F1 = item.Valore;
        //                break;
        //            case OutType.EEA_F2_m:
        //                dBaseBilling.EEA_F2 = item.Valore;
        //                break;
        //            case OutType.EEA_F3_m:
        //                dBaseBilling.EEA_F3 = item.Valore;
        //                break;
        //            case OutType.EEA_F4_m:
        //                dEEA_F4 = item.Valore;
        //                break;
        //            case OutType.EERInd_F1_m:
        //                dBaseBilling.EERInd_F1 = item.Valore;
        //                break;
        //            case OutType.EERInd_F2_m:
        //                dBaseBilling.EERInd_F2 = item.Valore;
        //                break;
        //            case OutType.EERInd_F3_m:
        //                dBaseBilling.EERInd_F3 = item.Valore;
        //                break;
        //            case OutType.EERInd_F4_m:
        //                dEERInd_F4 = item.Valore;
        //                break;
        //            case OutType.EERCap_F1_m:
        //                dBaseBilling.EERCap_F1 = item.Valore;
        //                break;
        //            case OutType.EERCap_F2_m:
        //                dBaseBilling.EERCap_F2 = item.Valore;
        //                break;
        //            case OutType.EERCap_F3_m:
        //                dBaseBilling.EERCap_F3 = item.Valore;
        //                break;
        //            case OutType.EERCap_F4_m:
        //                dEERCap_F4 = item.Valore;
        //                break;
        //            case OutType.EEAexp_F1_m:
        //                dBaseBilling.EEAexp_F1 = item.Valore;
        //                break;
        //            case OutType.EEAexp_F2_m:
        //                dBaseBilling.EEAexp_F2 = item.Valore;
        //                break;
        //            case OutType.EEAexp_F3_m:
        //                dBaseBilling.EEAexp_F3 = item.Valore;
        //                break;
        //            case OutType.EEAexp_F4_m:
        //                dEEAexp_F4 = item.Valore;
        //                break;
        //            case OutType.EERexpCap_F1_m:
        //                dBaseBilling.EERexpCap_F1 = item.Valore;
        //                break;
        //            case OutType.EERexpCap_F2_m:
        //                dBaseBilling.EERexpCap_F2 = item.Valore;
        //                break;
        //            case OutType.EERexpCap_F3_m:
        //                dBaseBilling.EERexpCap_F3 = item.Valore;
        //                break;
        //            case OutType.EERexpCap_F4_m:
        //                dEERexpCap_F4 = item.Valore;
        //                break;
        //            case OutType.EERexpInd_F1_m:
        //                dBaseBilling.EERexpInd_F1 = item.Valore;
        //                break;
        //            case OutType.EERexpInd_F2_m:
        //                dBaseBilling.EERexpInd_F2 = item.Valore;
        //                break;
        //            case OutType.EERexpInd_F3_m:
        //                dBaseBilling.EERexpInd_F3 = item.Valore;
        //                break;
        //            case OutType.EERexpInd_F4_m:
        //                dEERexpInd_F4 = item.Valore;
        //                break;
        //            case OutType.EMaxP_F1_m:
        //                dBaseBilling.EMaxP_F1 = item.Valore;
        //                break;
        //            case OutType.ETimeStampMaxP_F1_m:
        //                dBaseBilling.ETimeStampMaxP_F1 = GetDeviceClockValue(new DateTime((long)item.Valore));
        //                break;
        //            case OutType.EMaxP_F2_m:
        //                dBaseBilling.EMaxP_F2 = item.Valore;
        //                break;
        //            case OutType.ETimeStampMaxP_F2_m:
        //                dBaseBilling.ETimeStampMaxP_F2 = GetDeviceClockValue(new DateTime((long)item.Valore));
        //                break;
        //            case OutType.EMaxP_F3_m:
        //                dBaseBilling.EMaxP_F3 = item.Valore;
        //                break;
        //            case OutType.ETimeStampMaxP_F3_m:
        //                dBaseBilling.ETimeStampMaxP_F3 = GetDeviceClockValue(new DateTime((long)item.Valore));
        //                break;
        //            case OutType.EMaxP_F4_m:
        //                dEMaxP_F4 = item.Valore;
        //                break;
        //            case OutType.ETimeStampMaxP_F4_m:
        //                cvETimeStampMaxP_F4 = GetDeviceClockValue(new DateTime((long)item.Valore));
        //                break;
        //            case OutType.EMaxQ_F1_m:
        //                dBaseBilling.EMaxQ_F1 = item.Valore;
        //                break;
        //            case OutType.ETimeStampMaxQ_F1_m:
        //                dBaseBilling.ETimeStampMaxQ_F1 = GetDeviceClockValue(new DateTime((long)item.Valore));
        //                break;
        //            case OutType.EMaxQ_F2_m:
        //                dBaseBilling.EMaxQ_F2 = item.Valore;
        //                break;
        //            case OutType.ETimeStampMaxQ_F2_m:
        //                dBaseBilling.ETimeStampMaxQ_F2 = GetDeviceClockValue(new DateTime((long)item.Valore));
        //                break;
        //            case OutType.EMaxQ_F3_m:
        //                dBaseBilling.EMaxQ_F3 = item.Valore;
        //                break;
        //            case OutType.ETimeStampMaxQ_F3_m:
        //                dBaseBilling.ETimeStampMaxQ_F3 = GetDeviceClockValue(new DateTime((long)item.Valore));
        //                break;
        //            case OutType.EMaxQ_F4_m:
        //                dEMaxQ_F4 = item.Valore;
        //                break;
        //            case OutType.ETimeStampMaxQ_F4_m:
        //                cvETimeStampMaxQ_F4 = GetDeviceClockValue(new DateTime((long)item.Valore));
        //                break;
        //            case OutType.Tot_EP_pf:
        //                dBaseBilling.EEA_Tot = item.Valore;
        //                break;
        //            case OutType.Tot_EQInd_pf:
        //                dBaseBilling.EERInd_Tot = item.Valore;
        //                break;
        //            case OutType.Tot_EQCap_pf:
        //                dBaseBilling.EERCap_Tot = item.Valore;
        //                break;
        //            case OutType.Tot_EPexp_pf:
        //                dBaseBilling.EEAexp_Tot = item.Valore;
        //                break;
        //            case OutType.Tot_EQexpInd_pf:
        //                dBaseBilling.EERexpInd_Tot = item.Valore;
        //                break;
        //            case OutType.Tot_EQexpCap_pf:
        //                dBaseBilling.EERexpCap_Tot = item.Valore;
        //                break;
        //            default:
        //                continue;
        //        }
        //        hsPresences.Add(item.PhysicalQuantity);
        //        dBaseBilling.Check = BillingValidity(dBaseBilling.Check, item.Check);
        //    }
        //    //Recupero della fascia 4
        //    dBaseBilling.EEA_F1 += dEEA_F4;
        //    dBaseBilling.EERInd_F1 += dEERInd_F4;
        //    dBaseBilling.EERCap_F1 += dEERCap_F4;
        //    dBaseBilling.EEAexp_F1 += dEEAexp_F4;
        //    dBaseBilling.EERexpCap_F1 += dEERexpCap_F4;
        //    dBaseBilling.EERexpInd_F1 += dEERexpInd_F4;
        //    if (dBaseBilling.EMaxP_F1 < dEMaxP_F4)
        //    {
        //        dBaseBilling.EMaxP_F1 = dEMaxP_F4;
        //        dBaseBilling.ETimeStampMaxP_F1 = cvETimeStampMaxP_F4;
        //    }
        //    if (dBaseBilling.EMaxQ_F1 < dEMaxQ_F4)
        //    {
        //        dBaseBilling.EMaxQ_F1 = dEMaxQ_F4;
        //        dBaseBilling.ETimeStampMaxQ_F1 = cvETimeStampMaxQ_F4;
        //    }
        //    //Verifica finale dello stato in base alla presenza di tutti i componenti
        //    if (hsPresences.Count != 47)        //<----- Numero di elementi attesi --------------------------------------------
        //        dBaseBilling.Check = BillingValidity(dBaseBilling.Check, ValidityCheck.Null);
        //    return dBaseBilling;    //Le componenti arrivano a record e dovrebbereo sempre essere tutti, se manca qlcuno mancherà sempre: inutile richiedere ancora
        //    */
        //}

        #endregion

        #region Dbase15 =======================================================================================================

        protected override void AcquireMeasures(IEnumerable<MeasureDescriptor> news)
        {
            MeasuresContainer.AddRange(news);
        }

        protected ValidityCheck CheckStatusForDbase15(byte[] status)
        {
            // Caso di Power down prolungato oltre il quarto d'ora:
            //  la misura del power up va buttata, quella che segue è disturbed ma la prendiamo buona, la power down va presa buona 
            // Caso di Power down breve (dentro il quarto d'ora):
            //  la misura è regolare come timestamp, non è disturbata ed ha i bit di power up e down entrambi settati (C0)

            // Caso di set clock:
            // si presentano 3 misure: 
            // 1) è disturbed e va buttata 
            // 2) indica il set del clock ed ha gli stessi consumi di 1) e va presa
            // 3) è disturbed ma va presa e va sommata con la 2)

            // Caso di cambio DST:
            // La misura la cancelliamo tanto è doppia

            //if ((status[0] & 0x08) != 0)  // cambio DST
            //{
            //    MisuraDiPowerUp = false;
            //    return ValidityCheck.SkipSavingForBug; // La misura del Cambio ora non va salvata 
            //}


            if ((status[0] & 0x01) != 0)  //Fatal Device Error
            {
                MisuraDiPowerUp = false;
                return ValidityCheck.Invalid;
            }

            if (((status[0] & 0x80) != 0) && ((status[0] & 0x40) != 0))  //Power down breve
            {
                MisuraDiPowerUp = false;
                return ValidityCheck.Ok;
            }

            if ((status[0] & 0x40) != 0)  //Power Up
            {
                MisuraDiPowerUp = true;
                return ValidityCheck.SkipSavingForBug; // La misura del Power up non va salvata (prima veniva scartata in seguito, ora non più)
            }

            if ((status[0] & 0x80) != 0)  //Power down (la prendo anche se disturbed)
            {
                MisuraDiPowerUp = false;
                return ValidityCheck.Ok;
            }

            if ((status[0] & 0x04) != 0)  //Solo Disturbed (la prendo se prima c'è stato un power up)
            {
                if (MisuraDiPowerUp)
                {
                    MisuraDiPowerUp = false;
                    return ValidityCheck.Ok;
                }
                else
                {
                    MisuraDiPowerUp = false;
                    //La misura disturbata viene invalidata o meno a seconda della scelta fatta nell'app.config
                    //Bisogna tener conto che la misura di fine giornata non deve essere presa
                    if ((status[2] & 0x08) != 0)  // Caso 00080000  di fine giorno
                        return ValidityCheck.SkipSavingForBug;
                    else
                        return HideDisturbedValidationLandis ? ValidityCheck.Ok : ValidityCheck.Invalid;  // il caso di disturbed prima e dopo un set clock lo recupero dopo
                }
            }

            if ((status[0] & 0x20) != 0)  // Set clock
            {
                MisuraDiPowerUp = false;
                return ValidityCheck.Service; // La marco come OutOfRange per distinguerla così posso trattare correttamente le misure prima e dopo che per ora sono marcate invalid
            }

            if ((status[2] & 0x08) != 0)  // Caso 00080000  di fine giorno, fine DST, inizio DST, Power up (ma in quel caso qui non ci arrivo), distubed prima del Set del clock (ma in quel caso qui non ci arrivo)
                return ValidityCheck.SkipSavingForBug;
            //Nota: la descrizione esatta del bit 19 (00080000) presa dal manuale Landis dice che: "Start of interval SOI: This bit indicates the start of the capture period."
            // In genere è un doppione della misura precedente e quindi non va presa

            //if ((status[0] & 0x80) != 0)  //Power Down  La misura è buona
            //return ValidityCheck.Ok;
            MisuraDiPowerUp = false;
            return ValidityCheck.Ok;
        }

        /// <summary>
        /// Se il timestamp è maggiore dell'ora attuale significa che è la curva del giorno attuale chiesta con comando
        /// </summary>
        /// <param name="Grandezza"></param>
        /// <param name="Timestamp"></param>
        /// <param name="DTNow"></param>
        /// <returns></returns>
        protected override MeasureDescriptor InsertMeasure(OutType Grandezza, OutType GrandezzaTM, DateTime Timestamp, DateTime DTNow)
        {
            ValidityCheck Val = (GrandezzaTM == OutType.DFA) ? ValidityCheck.Null : validity_for_missing_values;
            if (Timestamp > DTNow)
                Val = ValidityCheck.Null;
            return new MeasureDescriptor() { Check = Val, Grandezza = Grandezza, Timestamp_R = Timestamp };
        }

        public override bool ForceMerge(DateTime dt)
        {
            return (dt.Date == DTI.Date);
        }

        #endregion

        #region Event Log =====================================================================================================

        protected override EventLog ExtractEventLogFromXmlNode(XmlNode nodeStructure)
        {
            EventLog_Landis eventLog = new EventLog_Landis();
            try
            {
                XmlNodeList xmlOctetStringList = nodeStructure.SelectNodes("OctetString/@Value");
                eventLog.DateTime = CosemOctetStringToDateTime(xmlOctetStringList[0].Value);
                eventLog.DateTime = BaseTime.ConvertDeviceToRemoteTime(eventLog.DateTime);

                eventLog.Status = CosemHexStringToUint(nodeStructure.SelectSingleNode("DoubleLongUnsigned/@Value").Value);
                eventLog.IdEvent = CosemHexStringToByte(nodeStructure.SelectSingleNode("Unsigned/@Value").Value);
                eventLog.ErrorObject = xmlOctetStringList[1].Value;
            }
            catch (Exception ex)
            {
                LoggerManager.Debug("Error while extracting event logs: {0}", ex.Message, ex);
                return null;
            }
            return eventLog;
        }

        protected override bool FillStrategyResultWithEvent(EventLog eventLog, List<MeterEvent> lme, LogSource logSrc)
        {
            if (eventLog == null)
                return false;

            DeviceEventInfoV1 item = DeviceEventsMapper.GetInfo(Costruttore.LANDISGYR, eventLog.IdEvent, MdmDeviceEventQueue.NonMetrological);

            MeterEvent meterEvent = FillEventShared(item, eventLog, lme, logSrc);


            //meterEvent.InfoAggiuntive1 = SACObjects.Communications.StringBitHelper.DecodeBitMask(((EventLog_Landis)eventLog).Status, LandisBitDescription, ',');
            meterEvent.InfoAggiuntive1 = StringBitHelper.DecodeBitMask(((EventLog_Landis)eventLog).Status & usMaskeraEventiLandis, DescrizioniLandis, ',');
            meterEvent.InfoAggiuntive2 = StringBitHelper.DecodeBitMask(((EventLog_Landis)eventLog).Status & usMaskeraCondizioniLandis, DescrizioniLandis, ','); //((EventLog_Landis)eventLog).ErrorObject;


            if (lme.Contains(meterEvent))    //Questo test controlla il contenuto di MeterEvent?
                return false;

            lme.Add(meterEvent);
            return true;
        }

        //quasi identico al VDEW: cambia solo il bit 3 che è una condizione invece che un evento
        const ushort usMaskeraEventiLandis = 0x75F0;
        const ushort usMaskeraCondizioniLandis = 0x8A0F;    //~usMaskeraEventiLandis
        public static readonly string[] DescrizioniLandis = new string[] {
            "[0] A fatal device error exists (legally relevant error)",
            "[1] Power reserve of the device clock is exhausted",
            "[2] Disturbed reading",
            "[3] Daylight saving active",

            "[4] Reset contatori consumi (Fine periodo di fatturazione)",
            "[5] Device clock was set",
            "[6] Power UP",
            "[7] Power DOWN",

            "[8] A variable was altered by setting",
            "[9] There is (at least) an unacceptable operating conditions",
            "[10] Recognized end of impermissible operating conditions",
            "[11] At least one invalid external control exists",

            "[12] Recognized end of impermissible external controls",
            "[13] Logbook has been completely erased",
            "[14] Load profile memory has been completely erased",
            "[15] Save before clock adjust",
        };

        //protected string GetEventDescription(int iEventId)
        //{
        //    switch (iEventId)
        //    {
        //        //Valori presi dalla Guida Utente E650 Serie 3
        //        case 2:
        //            return "All energy registers cleared";
        //        case 3:
        //            return "Stored values and/or load profile cleared";
        //        case 4:
        //            return "Event log profile cleared";
        //        case 5:
        //            return "Battery voltage low";
        //        case 7:
        //            return "Battery ok";
        //        case 8:
        //            return "Billing period reset";
        //        case 9:
        //            return "Daylight saving time enabled or disabled";
        //        case 10:
        //            return "Clock adjusted (old time/date)";
        //        case 11:
        //            return "Clock adjusted (new time/date)";
        //        case 12:
        //            return "Status of control input changed to OFF";
        //        case 13:
        //            return "Status of control input changed to ON";
        //        case 17:
        //            return "Undervoltage L1";
        //        case 18:
        //            return "Undervoltage L2";
        //        case 19:
        //            return "Undervoltage L3";
        //        case 20:
        //            return "Overvoltage L1";
        //        case 21:
        //            return "Overvoltage L2";
        //        case 22:
        //            return "Overvoltage L3";
        //        case 23:
        //            return "Power down";
        //        case 24:
        //            return "Power up";
        //        case 25:
        //            return "Overcurrent L1";
        //        case 26:
        //            return "Overcurrent L2";
        //        case 27:
        //            return "Overcurrent L3";
        //        case 28:
        //            return "Overcurrent neutral";
        //        case 31:
        //            return "Power factor monitor 1";
        //        case 32:
        //            return "Power factor monitor 2";
        //        case 33:
        //            return "Demand monitor 1";
        //        case 34:
        //            return "Demand monitor 2";
        //        case 35:
        //            return "Demand monitor 3";
        //        case 36:
        //            return "Demand monitor 4";
        //        case 37:
        //            return "Demand monitor 5";
        //        case 38:
        //            return "Demand monitor 6";
        //        case 39:
        //            return "Demand monitor 7";
        //        case 40:
        //            return "Demand monitor 8";
        //        case 45:
        //            return "Error register cleared";
        //        case 49:
        //            return "Missing voltage L1";
        //        case 50:
        //            return "Missing voltage L2";
        //        case 51:
        //            return "Missing voltage L3";
        //        case 55:
        //            return "Current without voltage L1"; //fonte http://www.landisgyr.com/chde/de/pub/support/productfolder/docs/05.200%20Uebersicht_E650.pdf
        //        case 56:
        //            return "Current without voltage L2"; //fonte http://www.landisgyr.com/chde/de/pub/support/productfolder/docs/05.200%20Uebersicht_E650.pdf
        //        case 57:
        //            return "Current without voltage L3"; //fonte http://www.landisgyr.com/chde/de/pub/support/productfolder/docs/05.200%20Uebersicht_E650.pdf
        //        case 59:
        //            return "All registers and profiles cleared";
        //        case 66:
        //            return "Invalid clock";
        //        case 74:
        //            return "Backup memory access error";
        //        case 75:
        //            return "Measuring system access error";
        //        case 76:
        //            return "Time device access error";
        //        case 77:
        //            return "Load profile memory access error";
        //        case 79:
        //            return "Communication unit access error";
        //        case 80:
        //            return "Display board access error";
        //        case 81:
        //            return "Program checksum error";
        //        case 82:
        //            return "Backup data checksum error";
        //        case 83:
        //            return "Parameter checksum error";
        //        case 84:
        //            return "Load profile checksum error";
        //        case 85:
        //            return "Stored values checksum error";
        //        case 86:
        //            return "Event log checksum error";
        //        case 89:
        //            return "Invalid power down";
        //        case 93:
        //            return "Expired watchdog";
        //        case 94:
        //            return "Communication locked";
        //        case 96:
        //            return "Wrong extension board identification";
        //        case 104:
        //            return "Count registers cleared";
        //        case 106:
        //            return "Alert occurred";
        //        case 124:
        //            return "Compensation values changed";
        //        case 128:
        //            return "Energy total and rate register cleared";
        //        case 134:
        //            return "DC Field detected ON";
        //        case 188:
        //            return "DC Field detected OFF";

        //        default:
        //            return "[UNKNOWN EVENT]";
        //    }
        //}

        #endregion
    }
}
