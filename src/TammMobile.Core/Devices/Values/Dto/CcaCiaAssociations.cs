namespace TammMobile.Core.Devices
{
    public class CcaCiaAssociations
    {
        public string Cca { get; private set; }
        public string[] CiaArray { get; private set; }

        public CcaCiaAssociations(string cca, string[] ciaArray)
        {
            Cca = cca;
            CiaArray = ciaArray;
        }
    }
}
