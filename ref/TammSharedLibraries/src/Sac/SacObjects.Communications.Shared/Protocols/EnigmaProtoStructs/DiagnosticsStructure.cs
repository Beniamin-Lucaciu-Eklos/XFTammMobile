using SharedDataStore;
using System;
using System.IO;
using Tsm.TShield.DataType;

namespace SACObjects.Communications.Protocols
{
    //In una telefonata del 31-01-2018 Igor mi ha detto che questa, nel Drone, è la percentuale di batteria CONSUMATA.
    //Mi ha anche detto che una batteria due 8 anni, (in realtà sono 3) quindi, facendo la dovuta proporzione, posso 
    //ricavare il tempo di vita passato della batteria espresso in ore.
    //Invece nella struttura SyncroStruct 0x90 c'è il valore percentuale di batteria RIMANENTE.

    public class DiagnosticsStructure : EnigmaStructure
    {
        public readonly TShieldQualifiedByte QDeviceStatus = new TShieldQualifiedByte();
        public readonly TShieldQualifiedUShort QCurrentDeviceDiagnostics = new TShieldQualifiedUShort();
        public readonly TShieldQualifiedUShort QCumulativeDiagnosticsForCurrentMetrologicalDay = new TShieldQualifiedUShort();
        public readonly TShieldQualifiedString QExecLastID = new TShieldQualifiedString(8);
        public readonly TShieldQualifiedByte QLastPostCardReason = new TShieldQualifiedByte();
        public readonly TShieldQualifiedByte QBatteriesPercentage = new TShieldQualifiedByte();
        public readonly TShieldQualifiedByteArray QUnused = new TShieldQualifiedByteArray(4);

        public DiagnosticsStructure(EnigmaDeviceType devType) : base(EnigmaStructID.Diagnostic, devType) { }

        public override void ReadFrom(Stream src)
        {
            QDeviceStatus.ReadFrom(src);
            QCurrentDeviceDiagnostics.ReadFrom(src);
            QCumulativeDiagnosticsForCurrentMetrologicalDay.ReadFrom(src);
            QExecLastID.ReadFrom(src);
            QLastPostCardReason.ReadFrom(src);
            QBatteriesPercentage.ReadFrom(src);
            QUnused.ReadFrom(src);
        }

        public override void WriteTo(Stream dst)
        {
            QDeviceStatus.WriteTo(dst);
            QCurrentDeviceDiagnostics.WriteTo(dst);
            QCumulativeDiagnosticsForCurrentMetrologicalDay.WriteTo(dst);
            QExecLastID.WriteTo(dst);
            QLastPostCardReason.WriteTo(dst);
            QBatteriesPercentage.WriteTo(dst);
            QUnused.WriteTo(dst);
        }

        //Ha senso un metodo come questo nella diagnostica? 
        //Forse: potrei aver bisogno di modificare la percentuale di consumo della batteria quando la cambio
        //Potrei anche voler modificare lo stato.  Potrei commentare tutti gli altri.
        public override void SetValue(EnigmaObject dkObject, byte channel, object value)
        {
            switch (dkObject)
            {
                case EnigmaObject.CurrentStatus:
                    QDeviceStatus.Value = (byte)value;
                    break;

                case EnigmaObject.CurrentDiag:
                    QCurrentDeviceDiagnostics.Value = (ushort)value;
                    break;

                case EnigmaObject.DailyDiag:
                    QCumulativeDiagnosticsForCurrentMetrologicalDay.Value = (ushort)value;
                    break;

                case EnigmaObject.LastCID:
                    QExecLastID.Value = (string)value;
                    break;

                case EnigmaObject.LastSMSReason:
                    QLastPostCardReason.Value = (byte)value;
                    break;

                case EnigmaObject.BatteryPercentage:
                    QBatteriesPercentage.Value = (byte)value;
                    break;

            }
        }

        public override bool ExtractData(IStrategyResult sr)
        {
            sr.CurrentDeviceConfiguration.DeviceStatus = QDeviceStatus.Value;

            //Metto la diagnostica anche nel campo AUX in modo che poi, alla chiamata successiva, possa ritrovarmela nel campo AUX di anagrafica
            sr.CurrentDeviceConfiguration.Address = QCurrentDeviceDiagnostics.Value.ToString();
            sr.AUX = sr.CurrentDeviceConfiguration.Address;
            //La diagnostica è presente nella DiagnosticStruct e nella SyncroStruct ed in molte chiamate chiedo ed estraggo ambedue le strutture.
            //Per non fare una diagnostica doppia o degli eventi doppi estraggo la diagnostica e creo gli eventi solo se non sono già presenti nella StrategyResult
            if (sr.DiagnosticInformation.Count == 0)
                sr.DiagnosticInformation = DataManagers.EnigmaDataManager.ExtractDiag(QCurrentDeviceDiagnostics.Value, deviceType);
            if (sr.Events.Count == 0)
                DataManagers.EnigmaDataManager.ExtractEventsFromDiag(QCurrentDeviceDiagnostics.Value, sr.InternalInfo.DiagnosticaRidotta, sr.Events, deviceType);

            //QCurrentDeviceDiagnostics non estratto
            //QCumulativeDiagnosticsForCurrentMetrologicalDay non estratto
            //QExecLastID non estratto
            //QLastPostCardReason non estratto
            //QBatteriesPercentage non estratto

            if (deviceType == EnigmaDeviceType.DK)
            {
                uint totalHours = 26280;  //3 anni

                if (QBatteriesPercentage.Value > 100)
                    throw new Exception("Invalid value {0} for battery consumption percentage");

                byte remainingBatt = (byte)(100 - QBatteriesPercentage.Value);

                //Prima moltiplico e poi divido: in questo modo riduco le approssimazioni dovute alla divisione.
                //Posso farlo perchè il massimo numero di ore rimanenti, quello che ho quando la batteria è 
                //totalmente carica, moltiplicato per 100 rientra abbondantemente nel range degli uint e dei double.
                sr.MeterInfo.BatteryCorrector = (uint)(((double)totalHours * 100) / (double)remainingBatt);
            }

            return true;
        }
    }
}
