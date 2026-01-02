using SACObjects.Communications.Devices;
using SACObjects.Communications.Protocols.ModbusWrappers;
using SharedDataStore;

namespace SACObjects.Communications.Protocols
{
    public class FIO_Secure_Protocol : FIO_ECUProtocol
    {
        public FIO_Secure_Protocol(IBaseDevice socketDev)
            : base(socketDev, ModbusProtocolWrapper.TCP)    //All'avvio è un TCP, dopo diventerà un SAFE
        {
            RX_TIMEOUT_MS = 20000;
        }

        public override MeterCommunicationResult Identification(out IdentifyData identifData)
        {
            MeterCommunicationResult result = base.Identification(out identifData);
            if (result == MeterCommunicationResult.OK_OK)
            {
                switch (identifData.cost)
                {
                    case Costruttore.FIORENTINI_FIO:
                        base.fioInterpreter = new Fio1_Interpreter();
                        break;
                    case Costruttore.FIORENTINI_FIO2:
                        base.fioInterpreter = new Fio2_Interpreter();
                        break;
                    case Costruttore.FIORENTINI_DL:
                        base.fioInterpreter = new ExplorerDL_Interpreter();
                        break;
                    case Costruttore.FIORENTINI_MINIDL:
                        base.fioInterpreter = new ExplorerMiniDL_Interpreter();
                        break;
                    default:
                        break;
                }
            }
            return result;
        }

        public override LoginResult Login(byte[] username, byte[] password)
        {
            if (ProtocolWrapper is ModbusSafeWrapper)
            {
                (ProtocolWrapper as ModbusSafeWrapper).Update(password);
                return base.Login(username);
            }
            return LoginResult.LoginOk;
        }
        public override LoginResult Logout(byte[] username)
        {
            if (ProtocolWrapper is ModbusSafeWrapper)
            {
                return base.Logout(username);
            }
            return LoginResult.ProtocolError;
        }
        public override bool IsSecure { get { return (ProtocolWrapper is ModbusSafeWrapper); } }
    }
}
