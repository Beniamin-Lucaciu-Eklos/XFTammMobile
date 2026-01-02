using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;


namespace SACObjects.Communications.Strategies
{
    public class DlmsUniTsPp4MetersitCiUniTs13NbIoTStrategyTnv : DlmsUniTs13StrategyTnv
    {
        public DlmsUniTsPp4MetersitCiUniTs13NbIoTStrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands) : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new DlmsUniTs13Pp4MetersitCiUniTs13DataManagerTnv(TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)anagrafica.TMZ);

            //Gestione della versione FW
            DeviceFirmwareVersion = new MetersitNbiotFirmwareVersion(anagrafica.VF);
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Assuming VF is {DeviceFirmwareVersion}");

            //I METERSIT_CI_UNITS13_NBIOT mandano una ActionResponse malformata, con un byte in meno. Con questa nuance, il decoder 
            //la accetta lo stesso, senza generare eccezioni
            dlmsProtocolTnv.AddDecoderNuance(DlmsNuanceTsmMap.AcceptActionResponseIncompleted);

            //Il Metersit UNITS13 può inviare anche la CF48 e, in quel caso, significa che il cliente non vuole leggere le curve
            //quindi ci baseremo sul tipo di CF arrivata per decidere se leggerle o meno.
 
        }

        //Occorre limitare la comunicazione. Qui si impostano i parametri per farlo
        protected override void PreSetFirmwareUpdateParameters()
        {
            //Parameters For Supercap
            //Disabilitiamo per default la limitazione del numero di pacchetti, rimane solo quella sulla lunghezza della comunicazione 
            MaxConnectionLengthInSeconds = (int)(SacApplication.Current.Options.MaxConnectionLengthInSeconds ?? 115);
            MaxNumberOfMessagesPerDownloadSession = SacApplication.Current.Options.MaxBlocksDownloadSession ?? 2500;
        }

        #region Periodiche

        protected override void SetCustomEntitiesForPeriodicInformationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            base.SetCustomEntitiesForPeriodicInformationRead(EntitiesToRead);

            EntitiesToRead.Add((DlmsObjectId.LTE_MONITORING, DlmsAttributeId.Attr2));
        }

        #endregion Periodiche

        public override void PostExecutionActions(StrategyCommand Sc, ref StatoComando tmpEsito, ref string ErrorMsg)
        {
            //La struttura NBIoT_Setup non è possibile leggerla nella stessa comunicazione del comando che l'ha modificata
            //per cui non possiamo fare il controllo dei dati effettivamente scritti
            ;
        }

        protected override UniTsCommandsFromMdmTnv SpecificCommandHandler
        {
            get { return new UniTsMetersitCiUniTs13NbIoTCommandsFromMdmTnv(this, false, false, UNITSType.UDP_NBIOT); }
        }

        public class UniTsMetersitCiUniTs13NbIoTCommandsFromMdmTnv : UniTs13CommandsFromMdmTnv
        {
            
            public UniTsMetersitCiUniTs13NbIoTCommandsFromMdmTnv(DlmsBaseStrategyTnv strategy, bool Use_UNITS_Strategy, bool useCF41, UNITSType type) : base(strategy, Use_UNITS_Strategy , useCF41, type)
            { }

            /// <summary>
            /// Read the NBIoT setup and change the parameters
            /// </summary>
            /// <param name="plmn"></param>
            /// <param name="t_3412"></param>
            /// <param name="t_3324"></param>
            ///  <param name="StructureLenght"></param>
            /// <returns></returns>
            protected override DataParametersBuilder ReadAndChangeNbiotSetup(DlmsObjectId Obis, uint? plmn, ushort? earfcn, uint? t_3412, ushort? t_3324, byte? energy_strategy, int StructureLenght)
            {

                //Metersit ha cambiato il tipo del parametro t_3412 da long-unsigned a doublelong-unsigned

                //PLMN_setting: double-long - unsigned
                //PDP: visible - string(length 8 max)
                //EARFCN: long-unsigned
                //eDRX_cycle length: enum
                //t_3412 : Doublelong-unsigned – corrisponde al timer di tipo 3 3GPP 24.008 tabella 10.5.163
                //t_3324: long-unsigned – corrisponde al timer di tipo 2 3GPP 24.008 tabella 10.5.163
                //PTW: enum
                //energy_strategy : enum

                // La versione -13 ha un campo in più rispetto alla -12
                //band: enum identifica la banda su cui il GdM deve operare

                if (!currentStrategy.AskValue(Obis, DlmsAttributeId.Attr2, out object oResult))
                {
                    LoggerManager.Error("Error reading NBIoT_Setup");
                    return null;
                }
                DlmsValueAndType[] Vobject = (DlmsValueAndType[])oResult;
                if (Vobject.Length != StructureLenght)
                {
                    LoggerManager.Error($"The lenght of NBIoT_Setup structure is not correct: aspected 8, received {Vobject.Length}");
                    return null;
                }
                DataParametersBuilder dpb = new DataParametersBuilder();
                dpb.OpenStructure();
                dpb.AddDoubleLongUnsigned((plmn is null) ? (uint)Vobject[0].value : plmn.Value); //PLMN
                dpb.AddVisibleString((string)Vobject[1].value);    //PDP
                dpb.AddLongUnsigned((earfcn is null) ? (ushort)Vobject[2].value : earfcn.Value); //EARFCN
                dpb.AddEnum((byte)Vobject[3].value);               //eDRX_cycle
                dpb.AddDoubleLongUnsigned((t_3412 is null) ? (uint)Vobject[4].value : t_3412.Value); //t_3412
                dpb.AddLongUnsigned((t_3324 is null) ? (ushort)Vobject[5].value : t_3324.Value);  //t_3324
                dpb.AddEnum((byte)Vobject[6].value);               //PTW
                dpb.AddEnum((energy_strategy is null) ? (byte)Vobject[7].value : energy_strategy.Value); //energy_strategy
                if (StructureLenght > 8)
                    dpb.AddEnum((byte)Vobject[8].value);           //band
                dpb.CloseStructure();
                return dpb;
            }



        }


    }


}
