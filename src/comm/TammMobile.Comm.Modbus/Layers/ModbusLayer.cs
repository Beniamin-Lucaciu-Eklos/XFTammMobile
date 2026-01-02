using TammMobile.Comm.Modbus.Helpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using Tsm;
using TammMobile.Core.Comm;
using System.Threading.Tasks;

namespace TammMobile.Comm.Modbus.Layers
{
    public class ModbusLayer : ConnectableLayer<ModbusSettings>
    {
        private const int DisconnectionTimeoutMSecs = 3000;

        public Tsm.ModBus.ModBusSecureConnection Connection { get; private set; }

        public override bool IsConnected { get; protected set; }

        public override Task ConnectAsync(ModbusSettings settings, ILowerLayer lowerLayer)
        {
            throw new NotImplementedException();
        }

        public void Connect(ModbusSettings settings, ILowerLayer lowerLayer)
        {
           // Disconnect(settings);

            //IDisposable connection = ConnectRetry(settings.ConnectionRetries, () => CreateModbusConnection(settings, lowerLayer));
            //Connection = (Tsm.ModBus.ModBusSecureConnection)connection;

            IsConnected = true;
        }

        //private Tsm.ModBus.ModBusSecureConnection CreateModbusConnection(ModbusSettings settings, ILowerLayer lowerLayer)
        //{
        //    Tsm.ModBus.ModBusSecureConnection cnnModbus;
        //    try
        //    {
        //        cnnModbus = CreateModbusFIOClearConnection(settings, lowerLayer);

        //        return cnnModbus;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        //private Tsm.ModBus.ModBusSecureConnection CreateModbusFIOClearConnection(ModbusSettings settings, ILowerLayer lowerLayer)
        //{
        //    TammMobile.Contracts.TammMobileDebug.Log(TammMobile.Contracts.DebugLogSource.DeviceCommunication, "MODBUS LAYER - CreateModbusFIOClearConnection");

        //    var scClear = new ModBus.SecurityContext.NoCryptNoAuth(settings.ModbusMode);
        //    Tsm.ModBus.ModBusSecureConnection cnnModbus = ModBus.CreateConnection(lowerLayer, (byte)settings.Slave, scClear, settings.MaxPDU,
        //                                                 Convert.ToUInt32(settings.Timeout, CultureInfo.InvariantCulture),
        //                                                 Convert.ToUInt32(settings.ConnectionRetries, CultureInfo.InvariantCulture));

        //    settings.Identity.CommSessionData.CurrentCommunicationMode = CommunicationMode.Clear;

        //    return cnnModbus;
        //}

        //private bool TryModbusFIO2PublicIdentification(ModbusSettings settings, ILowerLayer lowerLayer)
        //{
        //    try
        //    {
        //        TammMobile.Contracts.TammMobileDebug.Log(TammMobile.Contracts.DebugLogSource.DeviceCommunication, "MODBUS LAYER - TryModbusFIO2PublicIdentification");

        //        var scClearTCP = new ModBus.SecurityContext.NoCryptNoAuth(Tsm.ModBus.ModBusMode.TCP);

        //        if (!TammMobile.Contracts..CommunicationDemo)
        //        {
        //            using (Tsm.ModBus.ModBusSecureConnection cnnModbus = ModBus.CreateConnection(lowerLayer, (byte)settings.Slave, scClearTCP, settings.MaxPDU,
        //                                                         Convert.ToUInt32(settings.Timeout, CultureInfo.InvariantCulture),
        //                                                         Convert.ToUInt32(settings.ConnectionRetries, CultureInfo.InvariantCulture)))
        //            {
        //                byte[] transID = new byte[] { 1, 0 };
        //                byte[] protocolID = new byte[] { 0, 0 };
        //                byte[] length = new byte[] { 2, 0 };
        //                byte slave = 0;
        //                byte functionCode = 0x41;
        //                byte[] byRequest;

        //                using (MemoryStream ms = new MemoryStream())
        //                {
        //                    ms.WriteBigEndian(transID);
        //                    ms.WriteBigEndian(protocolID);
        //                    ms.WriteBigEndian(length);
        //                    ms.WriteByte(slave);
        //                    ms.WriteByte(functionCode);
        //                    byRequest = ms.ToArray();
        //                }

        //                byte[] byResponse = await cnnModbus.GenericAsync(functionCode, byRequest);

        //                string productID, serialNumber;
        //                byte[] firmwareID, cryptedFrameCounter;

        //                ParseHelper.ParseFIO2IdentificationAnswer(byResponse, out productID, out firmwareID, out serialNumber, out cryptedFrameCounter);
        //                uint frameCounter = ModBus.SecurityContext.GCM.DecryptLocalFrameCounter(settings.Key.ToByteArrayWithZerosIfNull(), serialNumber, cryptedFrameCounter);

        //                settings.Identity.SerialNumber.SetValue(serialNumber);
        //                settings.Identity.FirmwareVersion.SetValue(firmwareID.ToASCIIDecodedStringNullIfEmpty());
        //                settings.Identity.IMFrameCounter.SetValue(frameCounter);
        //            }
        //        }

        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        Terranova.CrossPlatform.Core.Abstractions.TrnLogger.Instance.WriteError(ex);
        //        return false;
        //    }
        //}

        public override Task DisconnectAsync(ModbusSettings settings)
        {
            throw new NotImplementedException();
        }

        //public void Disconnect(ModbusSettings settings)
        //{
        //    if (Connection != null && !settings.With(x => x.KeepConnectionOpened))
        //    {
        //        try
        //        {
        //            SafeDisconnect(settings);
        //        }
        //        catch
        //        {
        //            //intentionally empty
        //        }
        //        finally
        //        {
        //            Connection = null;
        //            IsConnected = false;
        //        }
        //    }
        //}

        //private void SafeDisconnect(ModbusSettings settings)
        //{
        //    if (Connection == null)
        //        return;

        //    ManualResetEvent mreDisconnectionEnded = new ManualResetEvent(false);

        //    Thread thDisconnect = Thread.CurrentThread.CreateLocalizedBackgroundThread(() =>
        //    {
        //        try
        //        {
        //            //ModBus.SecurityContext.GCM gcm = Connection.SecurityContext as ModBus.SecurityContext.GCM;
        //            //if (gcm != null)
        //            //{
        //            //    settings.With(x => x.Identity).With(x => x.IMFrameCounter).With(x => x.SetValue(gcm.GetLocalFrameCounter(Connection)));
        //            //}
        //            //else
        //            //    settings.Identity.IMFrameCounter.SetValue(0);

        //            //Connection.With(x => x.Dispose());
        //        }
        //        catch (ThreadAbortException)
        //        {
        //            TrnLogger.Instance.WriteError("Modbus connection: Unable to safely disconnect");
        //            //intentionally not rethrown
        //        }
        //        catch (Exception ex)
        //        {
        //            TrnLogger.Instance.WriteError(ex);
        //            //intentionally not rethrown
        //        }
        //        finally
        //        {
        //            Connection = null;
        //            mreDisconnectionEnded.Set();
        //        }
        //    }
        //, ToString());

        //    thDisconnect.Start();
        //    if (!mreDisconnectionEnded.WaitOne(DisconnectionTimeoutMSecs))
        //        thDisconnect.Abort();
        //}

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);

            if (disposing)
            {
                try
                {
                    DisconnectAsync(null);
                }
                catch
                {
                    //nothing to do here
                }
            }
        }
    }
}