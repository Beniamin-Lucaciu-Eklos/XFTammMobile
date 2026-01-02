namespace TammMobile.Comm.IEC21.Types
{
    public class ElsterLoadProfileRegister
    {
        private const int ND = 40;
        public static string NDHex = "28";

        public int NumberOfDaysToBeRetrieved;
        public int NumberOfPacketToBeRead;

        public ElsterLoadProfileRegister()
        {
            NumberOfDaysToBeRetrieved = ND;
            NumberOfPacketToBeRead = -1;
        }
    }
}
