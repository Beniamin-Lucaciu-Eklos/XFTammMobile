using System;
using System.Collections.Generic;
using SharedDataStore;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using PersistentStore;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;
using SACObjects.Abstractions.SharedHelpers;



namespace SACObjects.Communications.Strategies
{
    abstract public class DlmsGmeStrategyTnv : DlmsBaseStrategyTnv
    {
        DlmsDataManagerTnv DataMan { get { return BaseDataMan as DlmsDataManagerTnv; } }
        protected DlmsGmeStrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            MAX_MONTHS_STORED = 2;
            PUBLIC_ASSOCIATION_ACTIVE_DURING_PRESTABILISHED = false;
            TimeLimitToSkipSetClock.Lower = TimeSpan.FromMinutes(1);
            TimeLimitToSkipSetClock.Upper = TimeSpan.MaxValue;
            if (ExecuteNormalStrategy)
                GestoreClock = new ClockHandlerDateTimeLimitedTnv(this, TimeSpan.FromMinutes(10));
            else
                GestoreClock = new ClockHandlerDateTimeTnv(this);
            Policy = FindPolicy(true);
            BaseDataMan = new DlmsDataManagerTnv();
            CreateDlmsBlockRequestHelper(DataMan);
        }

        public bool ExecuteNormalStrategy { get { return !string.IsNullOrEmpty(anagrafica.KPDR); } }


        /// <summary>
        /// Se ritorna True la strategia termina e la comunicazione è OK 
        /// </summary>
        /// <param name="nclk">X se il set del clock è inibito</param>
        /// <param name="password">Per la login</param>
        /// <returns>True se nclk="X" oppure la password è vuota</returns>
        protected bool ImmediateExit(string nclk, string password)
        {
            if (ExecuteNormalStrategy)
                return false;
            else
            {
                //Sono qui se è un Test di comunicazione
                //torno true se nclk="X" oppure la password è vuota
                if (nclk == "X" || string.IsNullOrEmpty(password))
                    return true;
                else
                    return false;
            }
        }


        protected bool AskScaler(DlmsObjectId Demand, DlmsAttributeId Demand_attr, DlmsObjectId Tot, DlmsAttributeId Tot_attr, DlmsObjectId Max, DlmsAttributeId Max_attr)
        {
            try
            {
                sbyte ScalerLoadProfile = AskScaler(Demand, Demand_attr);
                sbyte ScalerTotalizer = AskScaler(Tot, Tot_attr);
                sbyte ScalerMaxDemand = AskScaler(Max, Max_attr);

                DataMan.SetScaler(ScalerLoadProfile, ScalerTotalizer, ScalerMaxDemand);

                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {anagrafica.IDTLT} - Error reading scaler from the device: {ex.Message}");
                return false;
            }
        }

        private sbyte AskScaler(DlmsObjectId obis, DlmsAttributeId attr)
        {
            bool Result = AskValue(obis, attr, out object obj);

            if (!Result || obj is null)
                throw new FormatException($"ID {anagrafica.IDTLT} - could not obtain {obis}/{attr}. ExecuteResult state is {executeResult}");

            object[] oVector = (object[])obj;
            if (oVector.Length != 2)
                throw new FormatException($"ID {anagrafica.IDTLT} - could not obtain {obis}/{attr}. Retrieved object must be an [] of two elements");
            return (sbyte)((DlmsValueAndType)oVector[0]).value;
        }

        /// <summary>
        /// Usato solo nei test 
        /// </summary>
        /// <param name="LP"></param>
        /// <param name="Tot"></param>
        /// <param name="Max"></param>
        public void SetScaler(sbyte LP, sbyte Tot, sbyte Max)
        {
            DataMan.SetScaler(LP, Tot, Max);
        }

        /// <summary>
        /// Applica lo scaler corretto, non cambia il Timestamp
        /// </summary>
        /// <param name="list"></param>
        protected void ApplyScaler(List<MeterReading> list)
        {
            foreach (MeterReading m in list)
            {
                if ((m.PhysicalQuantity == OutType.PiccoPotAtt) || (m.PhysicalQuantity == OutType.PiccoPotAttExp))
                    m.Value = (double)DataMan.ApplyMassimi(m.Value);
                else
                    m.Value = (double)DataMan.ApplyTotalizzatori(m.Value);
            }
        }

        protected override List<OutType> FindGrandezzeLoggate(DlmsDataManagerHelper.DlmsProfileElement profileElement)
        {
            if (profileElement.Periodo == DataHelper.Period.QuarterHour)
                return new List<OutType>() { OutType.EP_15 };
            else
                return new List<OutType>() { OutType.DFA };
        }

        protected override StatoComando SendSingleTicketCommands(IStrategyResult sr, DLMSCommandsFromMDMTnv CommandEncoder, TicketStrategyCommandsCouple commandsGroup, out string ErrorMsg)
        {
            if (commandsGroup.Commands.Count == 0)
            {
                ErrorMsg = "No commands to execute";
                return StatoComando.Ko;
            }
            ErrorMsg = string.Empty;

            // Mi aspetto un solo cmdd per ogni comando (quindi CommandsGroup ha solo 1 comando)
            if (commandsGroup.Commands.Count == 1)
            {
                MdmCommand CommandCode;
                try
                {
                    CommandCode = (MdmCommand)Enum.Parse(typeof(MdmCommand), commandsGroup.Commands[0].Key, true);
                }
                catch
                {
                    ErrorMsg = "Unknown command";
                    return StatoComando.Ko;
                }
                if (CommandCode == MdmCommand.TODAY_LOAD_PROFILE)
                {
                    // Leggo di nuovo tutto ma siccome i giorni precedenti li ho già letti (ed ho già aggiornato la TraceMeasureRange)
                    // Sono sicuro di leggere solo il giorno corrente
                    // Nota: se arriva questo comando il giorno successivo non lo legge più perchè ho aggiornato il TraceMeasureRange (bisogna risolvere)
                    if (executeResult == MeterCommunicationResult.OK_OK)
                    {
                        //Chiedo il giorno attuale
                        LOAD_TODAY_UNCOMPLETE_TRACES = true;

                        //Prendo per buono che se ho letto qualcosa è sicuramente il giorno attuale e quindi il comando è OK
                        if (AskDbases(sr))
                            return StatoComando.Ok;
                        else
                        {
                            ErrorMsg = "No data read for present day";
                            return StatoComando.Ko;
                        }
                    }
                    //Se la comunicazione non è OK allora il comando lo metto in KO. Del resto la direttiva è stata eseguita e se devo richiamare ne devo creare un'altra con relativo comando
                    ErrorMsg = "Communication error";
                    return StatoComando.Ko;
                }
                else
                    return base.SendSingleTicketCommands(sr, CommandEncoder, commandsGroup, out ErrorMsg);
            }
            else
            {
                ErrorMsg = "There are more commands with the same ticket";
                return StatoComando.Ko;
            }
        }

        public override void OffLineExecute(IStrategyResult sr) //Inserita per non dover chiamare le funzioni di Post Process del Datamanger
        {
            sr.Tkt = StrategyHelper.ExtraInfoForMDM(StrategyHelper.GetCommunicationTkt(anagrafica), string.Empty);
            base.OffLineExecute(sr);
        }

        // ==========================================================================================================================
        // ===                                                                                                                    ===
        // ===                                                   C O M M A N D S                                                  ===
        // ===                                                                                                                    ===
        // ==========================================================================================================================
        public class GmeDlmsCommandsFromMdmTnv : DLMSCommandsFromMDMTnv
        {
            public GmeDlmsCommandsFromMdmTnv(DlmsGmeStrategyTnv strategy)
                : base(strategy)
            {
            }

            protected override List<DlmsRequestData> Encode(MdmCommand CommandCode, string value)
            {
                switch (CommandCode)
                {
                    case MdmCommand.SET_CLOCK:
                        {
                            if (!currentStrategy.IsSetClockEnabled())
                            {
                                ErrorMessage = "SET CLOCK not allowed for this meter";
                                LoggerManager.Info($"ID {currentStrategy.IDTLT} - {ErrorMessage}");
                                return null;
                            }
                            else
                            {
                                DateTime Oggi = DateTime.Now;
                                if ((Oggi.Date == CalendarHelper.GetEndOfDaylightSaving(Oggi.Year).Date) || (Oggi.Date == CalendarHelper.GetStartOfDaylightSaving(Oggi.Year).Date))
                                {
                                    ErrorMessage = "SET CLOCK not allowed today for change DST";
                                    LoggerManager.Info($"ID {currentStrategy.IDTLT} - {ErrorMessage}");
                                    return null;
                                }
                            }
                            return base.Encode(CommandCode, value);
                        }
                    default:
                        {
                            ErrorMessage = "Command not implemented";
                            LoggerManager.Info($"ID {currentStrategy.IDTLT} - {ErrorMessage}");
                            return null;
                        }
                }

            }



        }

    }
}
