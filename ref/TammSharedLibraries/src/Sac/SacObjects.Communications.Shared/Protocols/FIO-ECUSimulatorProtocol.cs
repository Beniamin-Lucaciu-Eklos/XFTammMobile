using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using SACObjects.Communications.Devices;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;


namespace SACObjects.Communications.Protocols
{
    public class FIO_ECUSimulatorProtocol : FIO_ECUProtocol
    {
        public FIO_ECUSimulatorProtocol(IBaseDevice socketDev)
            : base(socketDev, ModbusProtocolWrapper.ASCII)
        {
        }

        public QueryData parseReceived()
        {
            QueryData retVal = null;
            byte[] byQuery;
            int nRx;

            nRx = ReceiveBytes(out byQuery, 0, RX_TIMEOUT_MS);

            if (byQuery != null)
            {
                LoggerManager.Debug("ID {0} - Received bytes: {1}", _device.sHeaderLog, HexFormat(byQuery));
                if (nRx > 0)
                {
                    if ((byQuery[1] == 3) || (byQuery[1] == 6) || (byQuery[1] == 16))
                    {
                        retVal = new QueryData(byQuery);
                    }
                    else
                    {
                        LoggerManager.Debug("ID {0} funzione {1} non gestita.", _device.sHeaderLog, byQuery[0]);
                    }
                }
                else
                {
                    //resta fuori solo nRx = 0 che non ha senso
                    if (nRx < 0)
                    {
                        ErrorCode = -nRx;
                        LoggerManager.Debug("ID {0} - Receiving error: {1}", _device.sHeaderLog, MapErrorCode());
                    }
                }
            }
            else
            {
                LoggerManager.Debug("ID {0} - Ricevuta una query nulla. Termino la simulazione", _device.sHeaderLog);
                retVal = new QueryData();
                retVal.function = 0xFF;
            }
            return retVal;
        }

        public void sendResponse(byte[] answer)
        {
            SendBytes(answer);
        }
    }

    public class QueryData
    {
        public byte slaveAddress;
        public byte function;
        public ushort startingAddress;
        public ushort numbOfRegisters;
        public ushort[] values;

        public QueryData()
        {
        }

        public QueryData(byte[] message)
        {
            slaveAddress = message[0];
            function = message[1];
            startingAddress = (ushort)((message[2] << 8) | message[3]);
            numbOfRegisters = (ushort)((message[4] << 8) | message[5]);

            if (function == 6)
            {
                values = new ushort[1];
                values[0] = numbOfRegisters;
                numbOfRegisters = 0;
            }

            if (function == 16)
            {
                byte byteCount = message[6];
                if (byteCount % 2 == 0)
                {
                    values = new ushort[byteCount / 2];
                    for (int i = 0; i < byteCount; i++)
                    {
                        if (i % 2 == 0)
                        {
                            values[i / 2] = (ushort)((message[i + 7] << 8) | (message[i + 8]));
                        }
                    }
                }
                else
                {
                    LoggerManager.Debug("invalid byteCount: {0}", byteCount);
                }
            }
        }

        public void dump()
        {
            int i = 0;
            LoggerManager.Debug("slaveAddress = {0}", slaveAddress);
            LoggerManager.Debug("function = {0}", function);
            LoggerManager.Debug("startingAddress = {0}", startingAddress);
            LoggerManager.Debug("numbOfRegisters = {0}", numbOfRegisters);

            if (values != null)
            {
                for (i = 0; i < values.Length; i++)
                {
                    LoggerManager.Debug("values[{0}] = {1}", i, values[i]);
                }
            }
            LoggerManager.Debug("");
        }
    }

}
