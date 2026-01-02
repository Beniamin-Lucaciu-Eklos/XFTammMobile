using SACObjects.Communications.Devices;
using System;
using System.Collections.Generic;
using System.Threading;
using TammMobile.Comm.Shared.Helpers;
using TammMobile.Core.Comm;
using Tsm;

namespace TammMobile.Comm.Shared.App.Sac.Communications;

public class TMSacSerialDevice : BaseDevice
{
    protected readonly IPhysicalLayer _physicalLayer;
    protected readonly ICommLayerSettings _settings;

    public override string LocalAddress => _physicalLayer?.CommDevice?.Name;

    public bool isReady { get { return deviceready; } }
    protected bool deviceready;

    protected readonly ManualResetEvent _mreHandshaked;
    protected int _receivedBytesCount;
    protected byte[] _receivedBuffer;

    public TMSacSerialDevice(IPhysicalLayer physicalLayer, ICommLayerSettings settings)
    {
        _physicalLayer = physicalLayer;

        _mreHandshaked = new ManualResetEvent(false);
        _settings = settings;
    }

    private void ResetBuffer()
    {
        _receivedBytesCount = 0;
        _receivedBuffer = new byte[SacHelper.DefaultCtrPacketSize];
        _mreHandshaked.Reset();
    }

    public override void Send(byte[] data)
    {
        try
        {
            string dataText = data.ValueToString();

            ResetBuffer();

            _physicalLayer.Logger.WriteTrace($"ID {sHeaderLog} - Sent {data.Length} byte of packet: {data.ToHexString()}");

            var buffer = new Tsm.Buffer((uint)data.Length);
            buffer.Write(data, 0, data.Length);
            buffer.Flip();
            _physicalLayer.SendAsync(buffer, CancellationToken.None).Wait();
        }
        catch (Exception ex)
        {
            _ = ex;
            throw;
        }
    }

    public override bool Receive(out byte[] data, byte byStartDelimiter, byte byEndDelimiter, int timeout)
    {
        data = null;
        return false;
    }

    public override int Receive(out byte[] data, int expectedLen, int timeout)
    {
        data = new byte[expectedLen];

        if (!_mreHandshaked.WaitOne(_settings.ResponseTimeout))
        {
            _physicalLayer.Logger.WriteTrace($"RECEIVE TIMEOUT");

            return 0;
        }

        data = new List<byte>(_receivedBuffer).ToArray();

        var dataTest = data.ToHexString();

        _physicalLayer.Logger.WriteTrace($"RECEIVED TOTAL {data.Length} bytes of packet: {data.ToHexString()}");

        int len = data.Length;

        if (len != expectedLen)
            len = -len;

        return len;
    }

    private void _physicalLayer_DataReceived(object sender, DataEventArgs e)
    {
        byte[] data = new byte[e.Buffer.Length];

        try
        {
            var receivedBytesCount = e.Buffer.Read(data, 0, data.Length);

            _physicalLayer.Logger.WriteTrace($"RECEIVED {data.Length} bytes of packet: {data.ToHexString()}");

            Array.Copy(data, 0, _receivedBuffer, _receivedBytesCount, receivedBytesCount);

            _receivedBytesCount += receivedBytesCount;

            if (_receivedBytesCount == SacHelper.DefaultCtrPacketSize)
            {
                _mreHandshaked.Set();
            }
        }
        catch (Exception ex)
        {
            _ = ex;
            _mreHandshaked.Set();
        }
    }

    public void OpenComm()
    {
        _physicalLayer.DataReceived += _physicalLayer_DataReceived;
    }

    public override void CloseComm()
    {
        _physicalLayer.DataReceived -= _physicalLayer_DataReceived;
        ResetBuffer();
    }
}