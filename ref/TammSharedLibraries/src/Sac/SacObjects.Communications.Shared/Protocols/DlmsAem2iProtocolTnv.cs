using SACObjects.Communications.Devices;

namespace SACObjects.Communications.Protocols
{
    public class DlmsAem2IProtocolTnv : DlmsUniTsProtocolTnv
    {
        public DlmsAem2IProtocolTnv(IBaseDevice device)
            : base(device)
        {
            // Gli AEM che usano questo protocollo non sono UNITS_PP perchè spediscono la push 24 
            // e non hanno le Push47-51 Quindi l'IDTLT viene estratto dalla push ma poi non facciamo altro 
            // e continuiamo come fosse un normale PP non UNITS. 
            IsUNITSPP = false; 
        }      
    }
}
