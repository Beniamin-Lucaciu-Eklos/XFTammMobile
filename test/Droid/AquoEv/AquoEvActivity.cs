using Android.App;
using Android.Nfc;
using Android.OS;
using System;
using System.Collections;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Tsm;
using Tsm.Android.Comm.Nfc;
using Tsm.Comm;
using Tsm.St25Dv;
using Tsm.WaterPf;
using Xunit;

namespace TammMobile.Tests.Droid.AquoEv
{
    [Activity]
    public class AquoEvActivity : NfcActivity
    {
        public enum ValveStatus : int
        {
            Undefined = 0,
            Close = 1,
            Open = 2,
            ErrOpening = 3,
            ErrClosing = 4,
            ErrOpeningBlock = 5,
            ErrClosingBlock = 6,
            ErrOpenedBlock = 7,
            ErrClosedBlock = 8,
            ErrReopen = 9,
            Operating = 10
        }

        public Task nfcOperationsTask;

        /// <summary>
        /// Default PWD.
        /// </summary>
        private byte[] PF_SSM_PWD = new byte[] { 0x01, 0x00, 0x00, 0x00 };

        /// <summary>
        /// Open cmd MSB byte is 00000000.
        /// </summary>
        private byte[] VALVE_OPEN_CMD = new byte[] { 0x00, 0x00, 0x00, 0x00, 0x00 };
        /// <summary>
        /// Close cmd MSB byte is 00000001.
        /// </summary>
        private byte[] VALVE_CLOSE_CMD = new byte[] { 0x01, 0x00, 0x00, 0x00, 0x00 };

        private readonly TimeSpan _openTimeout = TimeSpan.FromSeconds(60);
        private readonly TimeSpan _closeTimeout = TimeSpan.FromSeconds(60);


        protected override async void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            Bundle bundleIncoming;
            bundleIncoming = Intent?.Extras;
            String testToPerform = bundleIncoming.GetString("test");

            switch (testToPerform)
            {
                case "TestApp":
                    nfcOperationsTask = NfcDevicesWatcher.DetectNfcDevice(this, TestApp, CancellationToken.None);
                    break;
                case "Connection":
                    nfcOperationsTask = NfcDevicesWatcher.DetectNfcDevice(this, Connection, CancellationToken.None);
                    break;
                case "St25Channel":
                    nfcOperationsTask = NfcDevicesWatcher.DetectNfcDevice(this, St25Channel, CancellationToken.None);
                    break;
                case "SsmChannel":
                    nfcOperationsTask = NfcDevicesWatcher.DetectNfcDevice(this, SsmChannel, CancellationToken.None);
                    break;
                case "SsmDiagnostic":
                    nfcOperationsTask = NfcDevicesWatcher.DetectNfcDevice(this, SsmDiagnostic, CancellationToken.None);
                    break;
                case "SsmValveCmd":
                    nfcOperationsTask = NfcDevicesWatcher.DetectNfcDevice(this, SsmValveCmd, CancellationToken.None);
                    break;
            }

            await nfcOperationsTask;
        }

        /// <summary>
        /// Task identical to NfcSampleUsingWrapper TestApp (Tommaso).
        /// </summary>
        /// <param name="nfcDevice"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task TestApp(ICommDevice nfcDevice, CancellationToken token)
        {
            /* Questo metodo funziona quasi sempre, ovvero te ti connetti e poi mandi tutta la serie di comandi, se solo uno non riesce ad essere inviato, ricomincia da capo.
             * Se ad esempio si pianta sempre al primo comando (ovvero la createChannel) basterà allontanare il telefono e poi riavvicinarlo.
               Ovviamente deve essere migliorato, è solo un sample.*/
            IUartConnection nfcConnection;
            string LDN = null;

            while (true)
            {
                nfcConnection = await nfcDevice.OpenAsync(this._openTimeout, this._closeTimeout, CancellationToken.None).ConfigureAwait(false);
                Console.WriteLine("NfcCommConnection created");
                await using (nfcConnection)
                {
                    St25DvChannel st25Channel = new St25DvBuilder().CreateChannel(nfcConnection);
                    try
                    {
                        /* Qui i comandi li puoi mandare a ruota, se allontani il telefono qui puoi riprovare all'infinito finché non ti esce con successo un channel.
                         * Esempio: te comunichi, ti connetti alla tag e poi vuoi creare il channel (che implica inviare un comando tramite nfc), se a quel punto te
                                    allontani il telefono puoi mettere un loop che fa questo CreateChannel e riprovare finché il telefono non viene riavvicinato.
                                    Funziona, perché nonostante tu sia lontano dalla tag essa viene comunque mantenuta nel NFCV sotto e quindi poi riprovando
                                    e riprovando prima o poi andrà (ammesso che il telefono si sia a questo punto avvicinato alla tag)*/
                        WaterPfChannel channel = await new WaterPfBuilder().CreateChannel(st25Channel, PF_SSM_PWD, CancellationToken.None);
                        if (channel is not null)
                            Console.WriteLine("WaterPfChannel created");
                        else
                            continue;
                        // Read LDN
                        var res = await channel.SendCommandAsync(0x3F, null, CancellationToken.None);

                        if (res is not null)
                        {
                            TsmFactory.Logger.Debug("LDN: {0}", res.Data.ToHexString());

                            LDN = Encoding.ASCII.GetString(res.Data);
                            TsmFactory.Logger.Debug("LDN (string): {0}", LDN);

                            /*solo per test proviamo a mandare questi comandi a ruota*/
                            break;
                        }
                    }
                    catch (Exception ex)
                    {
                        /* Retry */
                        Console.WriteLine($"ERRORE: {ex.Message}");
                        Console.WriteLine("Retry everything");
                        _ = ex;
                        continue;
                    }
                }
            }
            Assert.NotNull(LDN);
            Finish();
        }

        /// <summary>
        /// Make a NFC connection.
        /// </summary>
        /// <param name="nfcDevice"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task Connection(ICommDevice nfcDevice, CancellationToken token)
        {
            IUartConnection nfcConnection = null;
            nfcConnection = await nfcDevice.OpenAsync(this._openTimeout, this._closeTimeout, CancellationToken.None).ConfigureAwait(false);
            Console.WriteLine("NfcCommConnection created");

            Assert.NotNull(nfcConnection);
            Finish();
        }

        /// <summary>\
        /// Create St25Channel after NFC connection.
        /// </summary>
        /// <param name="nfcDevice"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task St25Channel(ICommDevice nfcDevice, CancellationToken token)
        {
            IUartConnection nfcConnection;
            nfcConnection = await nfcDevice.OpenAsync(this._openTimeout, this._closeTimeout, CancellationToken.None).ConfigureAwait(false);

            if (nfcConnection is not null)
            {
                Console.WriteLine("NfcCommConnection created");

                St25DvChannel st25Channel = new St25DvBuilder().CreateChannel(nfcConnection);

                if (st25Channel is not null)
                    Console.WriteLine("St25DvChannel created");

                Assert.NotNull(st25Channel);
            }

            Finish();
        }

        /// <summary>
        /// Connection to PF SSM channel using default PWD, testing full protocol stack.
        /// </summary>
        /// <param name="nfcDevice"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task SsmChannel(ICommDevice nfcDevice, CancellationToken token)
        {
            IUartConnection nfcConnection = null;
            St25DvChannel st25Channel = null;
            WaterPfChannel SsmChannel = null;

            while (true)
            {
                nfcConnection = await nfcDevice.OpenAsync(this._openTimeout, this._closeTimeout, CancellationToken.None).ConfigureAwait(false);

                await using (nfcConnection)
                {
                    Console.WriteLine("NfcCommConnection created");

                    st25Channel = new St25DvBuilder().CreateChannel(nfcConnection);

                    if (st25Channel is not null)
                    {
                        Console.WriteLine("St25DvChannel created");

                        try
                        {
                            SsmChannel = await new WaterPfBuilder().CreateChannel(st25Channel, PF_SSM_PWD, CancellationToken.None);

                            if (SsmChannel is not null)
                            {
                                Console.WriteLine("SsmChannel created");
                                break;
                            }
                            else
                            {
                                Console.WriteLine("SsmChannel connection failed!");
                                continue;
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"ERRORE: {ex.Message}");
                            Console.WriteLine("Retry Create SSM Channel");
                            continue;
                        }
                    }
                }
            }

            Assert.NotNull(nfcConnection);
            Assert.NotNull(st25Channel);
            Assert.NotNull(SsmChannel);

            Finish();
        }

        /// <summary>
        /// Create WaterPfChannel and send diagnostic read commands to device.
        /// </summary>
        /// <param name="nfcDevice"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task SsmDiagnostic(ICommDevice nfcDevice, CancellationToken token)
        {
            string LDN = null;
            string Datetime = null;
            string FWVersion = null;
            ushort? InstantFlow = null;
            int? AirTemperature = null;
            int? WaterTemperature = null;
            uint? MetrologicalVol = null;
            uint? MetrologicalBackVol = null;
            byte? LeakageThreshold = null;
            byte? LeakegeBackThreshold = null;

            ValveStatus PreviousValveStatus = ValveStatus.Undefined;
            ValveStatus CurrentValveStatus = ValveStatus.Undefined;

            while (true)
            {
                var nfcConnection = await nfcDevice.OpenAsync(this._openTimeout, this._closeTimeout, CancellationToken.None).ConfigureAwait(false);

                await using (nfcConnection)
                {
                    Console.WriteLine("NfcCommConnection created");

                    var st25Channel = new St25DvBuilder().CreateChannel(nfcConnection);

                    if (st25Channel is not null)
                    {
                        Console.WriteLine("St25DvChannel created");

                        try
                        {
                            var SsmChannel = await new WaterPfBuilder().CreateChannel(st25Channel, PF_SSM_PWD, CancellationToken.None);

                            if (SsmChannel is null)
                            {
                                Console.WriteLine("SsmChannel connection failed! Retry all...");
                                continue;
                            }

                            // Read diagnostic values...
                            var ldn = await SsmChannel.SendCommandAsync(0x3F, null, CancellationToken.None);
                            var datetime = await SsmChannel.SendCommandAsync(0x05, null, CancellationToken.None);
                            var fwversion = await SsmChannel.SendCommandAsync(0x08, null, CancellationToken.None);
                            var instantflow = await SsmChannel.SendCommandAsync(0x0F, null, CancellationToken.None);
                            var temperature = await SsmChannel.SendCommandAsync(0x10, null, CancellationToken.None);
                            var metrologicalvol = await SsmChannel.SendCommandAsync(0x0C, null, CancellationToken.None);
                            var metrologicalbackvol = await SsmChannel.SendCommandAsync(0x0D, null, CancellationToken.None);
                            var leakagethreshold = await SsmChannel.SendCommandAsync(0x20, null, CancellationToken.None);
                            var valvestatus = await SsmChannel.SendCommandAsync(0x6E, null, CancellationToken.None);

                            if (ldn.Result == WaterPfResult.Ack &&
                                datetime.Result == WaterPfResult.Ack &&
                                fwversion.Result == WaterPfResult.Ack &&
                                instantflow.Result == WaterPfResult.Ack &&
                                temperature.Result == WaterPfResult.Ack &&
                                metrologicalvol.Result == WaterPfResult.Ack &&
                                metrologicalbackvol.Result == WaterPfResult.Ack &&
                                leakagethreshold.Result == WaterPfResult.Ack &&
                                valvestatus.Result == WaterPfResult.Ack)
                            {
                                LDN = Encoding.ASCII.GetString(ldn.Data);
                                TsmFactory.Logger.Debug("LDN: {0}", LDN);

                                Datetime = $"{datetime.Data[2]}\\{datetime.Data[1]}\\20{datetime.Data[0]}, {datetime.Data[3]}:{datetime.Data[4]}";
                                TsmFactory.Logger.Debug("Datetime: {0}", Datetime);

                                FWVersion = $"UI: {fwversion.Data[0]}{fwversion.Data[1]}, IR: {fwversion.Data[2]}{fwversion.Data[3]}";
                                TsmFactory.Logger.Debug("FW version: {0}", FWVersion);

                                InstantFlow = BitConverter.ToUInt16(instantflow.Data, 0);
                                TsmFactory.Logger.Debug("Instant flow: {0} l/h", InstantFlow.ToString());

                                AirTemperature = BitConverter.ToInt16(temperature.Data, 0) / 100;
                                WaterTemperature = BitConverter.ToInt16(temperature.Data, 2) / 100;
                                TsmFactory.Logger.Debug("Air temperature: {0} C°, Water temperature: {1} C°", AirTemperature.ToString(), WaterTemperature.ToString());

                                MetrologicalVol = BitConverter.ToUInt32(metrologicalvol.Data, 0);
                                TsmFactory.Logger.Debug("Metrological volume: {0} l = {1} m³", MetrologicalVol.ToString(), ((float)MetrologicalVol / 1000).ToString());

                                MetrologicalBackVol = BitConverter.ToUInt32(metrologicalbackvol.Data, 0);
                                TsmFactory.Logger.Debug("Metrological backward volume: {0} l", MetrologicalBackVol.ToString());

                                LeakageThreshold = leakagethreshold.Data[0];
                                LeakegeBackThreshold = leakagethreshold.Data[1];
                                TsmFactory.Logger.Debug("Leakege threshold: {0} l, Leakege backward threshold: {1} l", LeakageThreshold.ToString(), LeakegeBackThreshold.ToString());

                                byte valveStatus = valvestatus.Data[0];
                                var bitArray = convertByteValueToBitArray(valveStatus);
                                PreviousValveStatus = getValveStatusFromNibbleBitArray(bitArray, 4, 7);
                                CurrentValveStatus = getValveStatusFromNibbleBitArray(bitArray, 0, 3);
                                TsmFactory.Logger.Debug("Previous valve status: {0}", PreviousValveStatus.ToString());
                                TsmFactory.Logger.Debug("Current valve status: {0}", CurrentValveStatus.ToString());

                                break;
                            }
                            else
                                continue;
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"ERRORE: {ex.Message}");
                            Console.WriteLine("Retry all...");
                            continue;
                        }
                    }
                }
            }

            Assert.NotNull(LDN);
            Assert.NotNull(Datetime);
            Assert.NotNull(FWVersion);
            Assert.NotNull(InstantFlow);
            Assert.NotNull(AirTemperature);
            Assert.NotNull(WaterTemperature);
            Assert.NotNull(MetrologicalVol);
            Assert.NotNull(MetrologicalBackVol);
            Assert.NotNull(LeakageThreshold);
            Assert.NotNull(LeakegeBackThreshold);
            Assert.NotEqual(ValveStatus.Undefined, PreviousValveStatus);
            Assert.NotEqual(ValveStatus.Undefined, CurrentValveStatus);

            Finish();
        }

        /// <summary>
        /// Send valve 'Open' or 'Close' movimentation CMD.
        /// </summary>
        /// <param name="nfcDevice"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task SsmValveCmd(ICommDevice nfcDevice, CancellationToken token)
        {
            while (true)
            {
                var nfcConnection = await nfcDevice.OpenAsync(this._openTimeout, this._closeTimeout, CancellationToken.None).ConfigureAwait(false);

                await using (nfcConnection)
                {
                    Console.WriteLine("NfcCommConnection created");

                    var st25Channel = new St25DvBuilder().CreateChannel(nfcConnection);

                    if (st25Channel is not null)
                    {
                        Console.WriteLine("St25DvChannel created");

                        try
                        {
                            var SsmChannel = await new WaterPfBuilder().CreateChannel(st25Channel, PF_SSM_PWD, CancellationToken.None);

                            if (SsmChannel is null)
                            {
                                Console.WriteLine("SsmChannel connection failed! Retry all...");
                                continue;
                            }

                            //Read current valve status...
                            var valvestatus = await SsmChannel.SendCommandAsync(0x6E, null, CancellationToken.None);
                            byte valveStatus = valvestatus.Data[0];
                            var bitArray = convertByteValueToBitArray(valveStatus);
                            var CurrentValveStatus = getValveStatusFromNibbleBitArray(bitArray, 0, 3);

                            //Close or Open Valve...
                            if (CurrentValveStatus == ValveStatus.Open)
                            {
                                //Close..
                                var res = await SsmChannel.SendCommandAsync(0x6D, VALVE_CLOSE_CMD, CancellationToken.None);
                                TsmFactory.Logger.Debug("Closing valve...");
                                Assert.Equal(WaterPfResult.Ack, res.Result);
                            }
                            else
                            {
                                //Open..
                                var res = await SsmChannel.SendCommandAsync(0x6D, VALVE_OPEN_CMD, CancellationToken.None);
                                TsmFactory.Logger.Debug("Opening valve...");
                                Assert.Equal(WaterPfResult.Ack, res.Result);
                            }

                            break;
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"ERRORE: {ex.Message}");
                            Console.WriteLine("Retry all...");
                            continue;
                        }
                    }
                }
            }

            Finish();
        }

        /// <summary>
        /// Convert a Byte DEC value in BIN BitArray.
        /// </summary>
        /// <param name="x"></param>
        /// <returns></returns>
        private BitArray convertByteValueToBitArray(byte x)
        {
            bool[] bits = new bool[8];

            for (int i = 0; i < 8; i++)
            {
                var bit = x % 2;
                x /= 2;

                if (bit == 1)
                    bits[i] = true;
                else
                    bits[i] = false;
            }

            return new BitArray(bits);
        }

        /// <summary>
        /// Get valve status from input bit array (only nibble).
        /// </summary>
        /// <param name="bitArray"></param>
        /// <param name="from">Nibble bit start.</param>
        /// <param name="to">Nibble bit end.</param>
        /// <returns></returns>
        private ValveStatus getValveStatusFromNibbleBitArray(BitArray bitArray, int from, int to)
        {
            ValveStatus status;

            //Check if is a nibble...
            if (to - from + 1 == 4)
            {
                int statusValue = 0;
                int exp = 0;

                for (int i = from; i <= to; i++)
                {
                    if (bitArray[i])
                        statusValue += Convert.ToInt16(Math.Pow(2, exp));

                    exp++;
                }

                switch (statusValue)
                {
                    case 0:
                        status = ValveStatus.Undefined;
                        break;
                    case 1:
                        status = ValveStatus.Close;
                        break;
                    case 2:
                        status = ValveStatus.Open;
                        break;
                    case 3:
                        status = ValveStatus.ErrOpening;
                        break;
                    case 4:
                        status = ValveStatus.ErrClosing;
                        break;
                    case 5:
                        status = ValveStatus.ErrOpeningBlock;
                        break;
                    case 6:
                        status = ValveStatus.ErrClosingBlock;
                        break;
                    case 7:
                        status = ValveStatus.ErrOpenedBlock;
                        break;
                    case 8:
                        status = ValveStatus.ErrClosedBlock;
                        break;
                    case 9:
                        status = ValveStatus.ErrReopen;
                        break;
                    case 10:
                        status = ValveStatus.Operating;
                        break;
                    default:
                        status = ValveStatus.Undefined;
                        break;
                }
            }
            else
                status = ValveStatus.Undefined;

            return status;
        }
    }
}