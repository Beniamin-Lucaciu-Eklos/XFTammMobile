using PersistentStore;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class DlmsUniTspp4SmartMeterQStrategyTnv : DlmsUniTspp4StrategyTnv
    {
        public DlmsUniTspp4SmartMeterQStrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new DlmsUniTspp4SmartMeterQDataManagerTnv();
            BaseDataMan.EventsInfoMapper = EventInfoMapper;
            base.MAX_DAYS_NUMBER_PER_REQUEST_OF_DAY = 10;
            //base.MAX_NUMBER_Of_BLOCKS_PER_DOWNLOAD_SESSION = 2500; //esteso per download firmware su richiesta Vincenzi Luca in telefonata del 18/02/2016 16:10
            //protocol.InactivityTimeouts.WaitingHeader = TimeSpan.FromSeconds(20); //incremento tempo di timeout in attesa richieste su richiesta di Francesco Forapani del 01/04/2016 15:26
            base.IsGetWithListSupported = true;
            //GetDlmsFullObjectForActualDevice = GetDlmsFullObject_MeterItalia;
            PUBLIC_ASSOCIATION_ACTIVE_DURING_PRESTABILISHED = false;
            ConfigurationRequired = false;

            blockRequestHelper.maxDaysNumberPerRequestOfDay = MAX_DAYS_NUMBER_PER_REQUEST_OF_DAY;
            ForceAskStatusValve = true;
        }

        protected override UniTsCommandsFromMdmTnv SpecificCommandHandler
        {
            get
            {
                return new SmartMeterQUniTsCommandsFromMdmTnv(this);
            }
        }

        #region Firmware

        protected override byte[] BuildImageIdentifier(string KDL, string Hash, string ActivationDate)
        {
            return BuildImageIdentifierStd5(KDL, Hash, ActivationDate);
        }

        protected override string FirmwareActivationDate(DateTime ActivationDate)
        {
            byte UNITS_day_of_week = DlmsDataManagerTnv.GetUniTsDayOfWeek(ActivationDate.DayOfWeek);
            return DlmsDataManagerTnv.DateToCosemString(ActivationDate.Year, ActivationDate.Month, ActivationDate.Day, UNITS_day_of_week);
        }

        #endregion
    }


    /*+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
     * |
     * |                                        COMMANDS
     * |
     * +++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++*/
    public class SmartMeterQUniTsCommandsFromMdmTnv : UniTsCommandsFromMdmTnv
    {

        public SmartMeterQUniTsCommandsFromMdmTnv(DlmsBaseStrategyTnv strategy) : base(strategy) { }

        #region Autoconnect

        protected override List<DlmsRequestData> CommandAutoConnect(CallingWindow[] cwArray)
        {
            DataParametersBuilder listaParametri = composeAutoConnectParametersList(cwArray);
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.CallingPeriod, DlmsAttributeId.Attr2, listaParametri.Lista));
            return lRequests;
        }

        protected override DataParametersBuilder composeAutoConnectParametersList(CallingWindow[] cwArray)
        {
            // Solo il parametro start_hour della prima finestra viene considerato e 
            // rappresenta la grandezza della finestra random a partire dalle 6:00 in cui il meter chiama 

            // Un po' di controlli
            if (cwArray == null)
            {
                return null;
            }
            if (cwArray.Length != 1)
            {   //Accetta solo una finestra
                return null;
            }
            if ((cwArray[0].start_hour > 17) || (cwArray[0].start_hour == 0))
            {  //Per ora non sappiamo cosa succede se scegliamo un random = 0, lo accetta? e quindi chiama alle 6 esatte?
                return null;
            }

            DataParametersBuilder listaParametri = new DataParametersBuilder();
            FillCallingWindowParamList(listaParametri, cwArray[0]);

            return listaParametri;
        }


        protected override void FillCallingWindowParamList(DataParametersBuilder listaParametri, CallingWindow cw)
        {
            listaParametri.OpenStructure();
            listaParametri.AddLongUnsigned(1440); //Per farlo chiamare tutti i giorni, per ora non si prevedono altre combinazioni                
            ushort Max_offset = (ushort)(cw.start_hour * 60);
            listaParametri.AddLongUnsigned(Max_offset);
            listaParametri.CloseStructure();
        }

        #endregion
    }



}