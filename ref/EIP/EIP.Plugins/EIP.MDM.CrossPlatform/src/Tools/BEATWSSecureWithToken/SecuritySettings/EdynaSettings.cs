namespace BEATWSSecure
{
    public class EdynaSettings : ISecuritySettings
    {
        public string CertificatePath => @"C:\Temp\MDM\GetToken\EDYNA";
        public string AccessTokenUserId => "TBD";
        public string TokenRequestServiceCertificateFileName => "aaa.p12";
        public string TokenRequestServiceCertificatePasswordEncrypted => "WHG/otxQfwqlv/bNH6vKTeo0AVxXnOGwXSXW1bZCpFI=";
        public string TokenRequestClientCertificateFileName => "NOTUSED?";
        public string TokenRequestClientCertificatePasswordEncrypted => "NFHaD+G/yeHEQ0h7v0I3qywRKpMb/kiL5VUEEJW2tS0=";
        public string AccessTokenUrlEncrypted => "+GiHBqOGPUXux61BVvDJ+18UrdiWZWwb8Ti05mn73cwNI3EV6ZUIM1kcjQNel9uH2MKPzt0r6FuOpdDW9ozqYDGazpcTk5vids25Bujr1FXZpEGBQUsTL/02gqruKudBnocFqRXG2igJev2NY9nKY0cQDGYg8lv9+1lu+TOWM9Kx/CmfnOrO7qvRbdl5VxO8/Ew2jHFewb1GZF9gUxrHyg==";
        public string ClientCertificateDnsIdentity => ".";

        public string QueryMeterKeyCompany => "EDYNA";
        public string QueryMeterSerialNumber => "19B4E5LA800001973";
        public string QueryMeterServiceCertificateFileName => "TwoBeatWScert.p12";
        public string QueryMeterServiceCertificatePasswordEncrypted => "P5/yhRN4VsgxFKnMTId7xTYom2TEltCfPCt7/mHUzYo=";
        public string QueryMeterClientCertificateFileName => "aaa.p12";
        public string QueryMeterClientCertificatePasswordEncrypted => "WHG/otxQfwqlv/bNH6vKTeo0AVxXnOGwXSXW1bZCpFI=";
        public string QueryMeterServiceUrlEncrypted => "+GiHBqOGPUXux61BVvDJ+18UrdiWZWwb8Ti05mn73cwNI3EV6ZUIM1kcjQNel9uHlva4I7vP1ftQkF9vLbWZaWl1Jg9zBb0FjUyJHqIjJ2gtxYQV9lPnfbO9uI/6jNU4/6vfcEXR/WqWSnLwvaVumc841xf4M46jS0gKk5498s9e9j1L//TR99Os01EoSwpNS/qlJySx7erD9hpWEDXnGQ==";
        public string ServiceCertificateDnsIdentity => ".";
    }

}
