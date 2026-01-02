
namespace SlimCryptoLib2.CipherObjects.Gcm
{
    public class BasicGcmMultiplier : CipherInterfaces.Gcm.IGcmMultiplier
    {
        internal static bool IsHardwareAccelerated => false;

        private GcmUtilities.FieldElement H;

        public void Init(byte[] H)
        {
            GcmUtilities.AsFieldElement(H, out this.H);
        }

        public void MultiplyH(byte[] x)
        {
            GcmUtilities.AsFieldElement(x, out var T);
            GcmUtilities.Multiply(ref T, ref H);
            GcmUtilities.AsBytes(ref T, x);
        }
    }
}
