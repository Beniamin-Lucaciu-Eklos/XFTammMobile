using PersistentStore;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManager;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class DlmsUniTspp4SamgasNbIoTStrategyTnv : DlmsUniTspp4SamgasStrategyTnv
    {
        public DlmsUniTspp4SamgasNbIoTStrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            IsGetWithListSupported = (anagrafica.COST != Costruttore.FIORENTINI_RSE_NBIOT || DeviceFirmwareVersion.IsAtLeast(10, 4));
            ConfigurationRequired = false;

            BaseDataMan = new DlmsUniTspp4SamgasNbiotDataManagerTnv(TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)anagrafica.TMZ, DeviceFirmwareVersion);
            BaseDataMan.EventsInfoMapper = EventInfoMapper;

            //Con la seguente istruzione vengono disabilitati i retry della send a seguito di un timeout sulla receive.
            //Questa scelta è dovuta al fatto che il meter Fiorentini ha una durata della connessione stimata in circa 20-30 secondi
            //in quanto non è dato sapere se ha fatto l'aggancio alla rete. Il nostro tempo di timeout è 20 secondi quindi sarebbe inutile aspettarsi una risposta 
            //dopo tale lasso di tempo
            SetProtocolBehaviourForNbiotDevice();

            GestoreClock = new ClockHandlerUnixShiftTnv(this);
        }

        protected override double MaxDefaultConnectionLenghtInSecondsWithSuperCap { get { return 115; } }  //Da mail di Federico Bruni del lunedì 27/02/2023 11:30 (e successivo colloquio telefonico)

        protected override void PreSetFirmwareUpdateParameters()
        {
            //Strategia a comune tra FIORENTINI_RSE_NBIOT e FIORENTINI_SSM_ICON_NBIOT

            //Supponiamo che la versione firmware sia stata chiesta in una comunicazione precedente perchè qui siamo nel costruttore
            if ((anagrafica.COST == Costruttore.FIORENTINI_RSE_NBIOT && DeviceFirmwareVersion.IsAtLeast(10, 4)) ||
                (anagrafica.COST == Costruttore.FIORENTINI_SSM_ICON_NBIOT && DeviceFirmwareVersion.IsAtLeast(4, 2)))
            {
                CreateParametersForSupercap();
            }
            else
            {   //Vecchie versioni, nessuna limitazione, pacchetto da 198
                CreateStandardParameters();
            }
        }


        protected override UniTsCommandsFromMdmTnv SpecificCommandHandler
        {
            get
            {
                //Rispetto alla UniTs_SAMGAS_CommandsFromMDM ci sono cose che servivano
                //a gestire vecchie versioni di Fiorentini che gli NBIOT hanno certamente superato
                return new UniTsSamgasNbIoTCommandsFromMdmTnv(this);
            }
        }

        protected override CipheringType GetCipheringType
        {
            get
            {
                return CipheringType.GloGeneral;
            }
        }

        protected override DlmsObjectId GetCFToReadSnapshot()
        {
            if (DeviceFirmwareVersion.IsAtLeast(10, 4))
                return DlmsObjectId.CompactFrame49;
            else
                return DlmsObjectId.CompactFrame20;
        }


        #region Firmware update

        protected override StatoComando ImageVerify()
        {
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Explicit verification not available on {anagrafica.COST}");
            return StatoComando.InProgress;
        }

        protected override StatoComando ImageActivate()
        {
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Explicit activation not available on {anagrafica.COST}");
            return StatoComando.Ok;
        }

        #endregion Firmware update


        #region Periodiche

        /// <summary>
        /// Metodo per la selezione degli OBIS da leggere con la periodica.
        /// </summary>
        /// <param name="EntitiesToRead"></param>
        protected override void SetCustomEntitiesForPeriodicInformationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            EntitiesToRead.AddRange(BatteriesResidualInfoGroup);
            EntitiesToRead.Add((DlmsObjectId.GSM_Diagnostic, DlmsAttributeId.Attr6));
            EntitiesToRead.Add((DlmsObjectId.LTE_MONITORING, DlmsAttributeId.Attr2));
            if (DeviceFirmwareVersion.IsAtLeast(10, 4))
                EntitiesToRead.Add((DlmsObjectId.LTE_MONITORING, DlmsAttributeId.AttrMinus3));
            else
                EntitiesToRead.Add((DlmsObjectId.LTE_MONITORING, DlmsAttributeId.Attr3));
        }

        //Parametri di configurazione da leggere ogni PUPP giorni con le periodiche (lunghe)
        protected override void SetCustomEntitiesForPeriodicConfigurationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            EntitiesToRead.Add((DlmsObjectId.Firmware_version, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.FirmwareVersionNonMetrological, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.Pdr, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.IM_Setup, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.ConventionalGasDayStart, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.ValveConfigurationPGV, DlmsAttributeId.Attr2));

            //L'autoconnect esiste solo negli NB-IoT vecchi
            if (DeviceFirmwareVersion.IsAtMax(10, 3))
                EntitiesToRead.Add((DlmsObjectId.AutoConnect, DlmsAttributeId.Attr5));
        }

        #endregion Periodiche

        public override void End()
        {
            //Per i meter Connection-less (UDP) la trasmissione non deve terminare con il Global Script 22
            //In questo caso viene fatta la chiusura del socket TCP di collegamento tra Receiving e NMRT
            //Valutare se può creare problemi al NMRT
            dlmsProtocolTnv.EndSession(false);
        }
    }

    // ==========================================================================================================================
    // ===                                                                                                                    ===
    // ===                                                   C O M M A N D S                                                  ===
    // ===                                                                                                                    ===
    // ==========================================================================================================================
    public class UniTsSamgasNbIoTCommandsFromMdmTnv : UniTs12CommandsFromMdmTnv
    {
        public UniTsSamgasNbIoTCommandsFromMdmTnv(DlmsBaseStrategyTnv strategy) : base(strategy, strategy.DeviceFirmwareVersion.IsAtLeast(10, 4), false, UNITSType.UDP_NBIOT)
        { }

        /// <summary>
        /// Controlla se, sulla base dei dati in anagrafica, il comando può essere eseguito
        /// </summary>
        /// <returns></returns>
        protected override bool IsAllowed()
        {
            //Per il FIORENTINI_RSE_NBIOT e' necessario conoscere la VF prima di eseguire il comando
            return !currentStrategy.DeviceFirmwareVersion.IsUnknown;
        }

        protected override byte GetTransport_service(UNITSType type)
        {
            //Mi aspetto di arrivare qua con UNITSType.UDP_NBIOT, non faccio controlli
            if (currentStrategy.DeviceFirmwareVersion.IsAtLeast(10, 4))
            {
                return 0xFF;  //UDP su rete NB-IoT
            }
            else
            {
                return 0x01; //UDP su rete GPRS, LTE/ UMTS             
            }
        }

        protected override byte[] GetDestination_for_SendDestinationAndMethod(string address, UInt16 port)
        {
            if (currentStrategy.DeviceFirmwareVersion.IsAtLeast(10, 4))
            {
                return base.GetDestination_for_SendDestinationAndMethod(address, port);
            }
            else
            {
                System.Net.IPAddress ipaddress = System.Net.IPAddress.Parse(address);

                List<byte> destination = new List<byte>(9);
                //Management Client
                destination.Add(0x01);
                destination.Add(0x01);
                //IPv4 
                destination.Add(0x00);
                //IPv4 address in network-byte-order 
                destination.AddRange(ipaddress.GetAddressBytes());
                //UDP port in network byte order
                destination.AddRange(BitConverter.GetBytes(port).Reverse());
                return destination.ToArray();
            }
        }

        protected override void NullifyAuthenticationCredentials(DataParametersBuilder data) // Ovveride per Username e Password con lunghezza 0
        {
            data.OpenStructure();
            data.AddOctetString(string.Empty);
            data.AddOctetString(string.Empty);
            data.CloseStructure();
        }
    }

    /// <summary>
    // Usare questa classe per i nuovi costruttori FIORENTINI_XXX_NBIOT (non RSE) che sicuramente non hanno legami con il vecchio NB-IoT e per i
    // quali non è necessario controllare la versione firmware per identificarli correttamente
    /// </summary>
    public class UniTsSamgasxxxNbIoTCommandsFromMdmTnv : UniTs12CommandsFromMdmTnv
    {
        public UniTsSamgasxxxNbIoTCommandsFromMdmTnv(DlmsBaseStrategyTnv strategy) : base(strategy, false, false, UNITSType.UDP_NBIOT)
        { }

        protected override void NullifyAuthenticationCredentials(DataParametersBuilder data) // Ovveride per Username e Password con lunghezza 0
        {
            data.OpenStructure();
            data.AddOctetString(string.Empty);
            data.AddOctetString(string.Empty);
            data.CloseStructure();
        }

    }
}