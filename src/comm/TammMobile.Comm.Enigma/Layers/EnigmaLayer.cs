using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.Comm;
using Terranova.CrossPlatform.Core.Abstractions;
using Tsm;

namespace TammMobile.Comm.Enigma.Layers
{
    public class EnigmaLayer : ConnectableLayer<EnigmaSettings>
    {
        private const int DisconnectionTimeoutMSecs = 3000;

        public EnigmaConnection Connection { get; private set; }

        public override bool IsConnected { get; protected set; }

        public override async Task ConnectAsync(EnigmaSettings settings, ILowerLayer lowerLayer)
        {
            await DisconnectAsync(settings);

            if (Connection == null)
            {
                //IDisposable connection = ConnectRetry(settings.ConnectionRetries, () =>
                //{
                //    try
                //    {
                //        EnigmaConnection ch = new EnigmaConnection(lowerLayer, settings.MaxPDU, settings.Timeout, Convert.ToUInt32(settings.ConnectionRetries, CultureInfo.InvariantCulture));
                //        return ch;
                //    }
                //    catch (Exception ex)
                //    {
                //        throw ex;
                //    }
                //});

                //Connection = (EnigmaConnection)connection;
            }

            IsConnected = true;
        }

        public override Task DisconnectAsync(EnigmaSettings settings)
        {
            throw new NotImplementedException();
            //if (Connection != null && !settings.With(x => x.KeepConnectionOpened))
            //{
            //    try
            //    {
            //        SafeDisconnect();
            //    }
            //    catch
            //    {
            //        //intentionally empty
            //    }
            //    finally
            //    {
            //        Connection = null;
            //        IsConnected = false;
            //    }
            //}
        }

        //private void SafeDisconnect()
        //{
        //    if (Connection == null)
        //        return;


        //    ManualResetEvent mreDisconnectionEnded = new ManualResetEvent(false);

        //    Thread thDisconnect = this.CreateLocalizedBackgroundThread(() =>
        //    {
        //        try
        //        {
        //            if (Connection != null)
        //            {
        //                Connection.Dispose();
        //            }
        //        }
        //        catch (ThreadAbortException)
        //        {
        //            TrnLogger.Instance.WriteError("Enigma connection: Unable to safely disconnect");
        //            //intentionally empty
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
        //    }, ToString());

        //    thDisconnect.Start();

        //    if (!mreDisconnectionEnded.WaitOne(DisconnectionTimeoutMSecs))
        //        thDisconnect.Abort();

        //    mreDisconnectionEnded.WaitOne();
        //}

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);

            try
            {
                DisconnectAsync(null);
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                //intentionally not rethrown
            }
        }
    }
}