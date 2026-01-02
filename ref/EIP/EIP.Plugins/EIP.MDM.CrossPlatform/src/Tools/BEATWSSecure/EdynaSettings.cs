namespace BEATWSSecure
{
    public class EdynaSettings : ICertificateSettings
    {
        public string CompanyName => "EDYNA";
        public string SerialNumber => "19B4E5LA800001973";
        public string CertificateDnsIdentity => "."; //"AMMSuite";
        public string CERT_PATH => @"C:\Temp\MDM\GetToken\EDYNA\Test";
        public string SERVER_CERT_PASSWORD_ENCRYPTED => "P5/yhRN4VsgxFKnMTId7xTYom2TEltCfPCt7/mHUzYo=";
        public string TOKEN_CERT_PASSWORD_ENCRYPTED => "WHG/otxQfwqlv/bNH6vKTeo0AVxXnOGwXSXW1bZCpFI=";
        public string URL_QUERY_METER_KEY_ENCRYPTED => "+GiHBqOGPUXux61BVvDJ+zOZp30fZ9zRcWo6QUgJBMTcVJP1sq129fJMNM+erz1BjZiGxzD6rGZYzPCIg3BAdad3H4MDm6JNSoI/mw2R/FGi/zDZ72ifXm3Vy3puuvGmEcuTRF9ZZA820ULyW1K352gC5DaIty3CjJUlyFe8i0gVRfjwJZ8AWnCC7q3DUfW+c6hE4jID6TFEnusvOhVpG4Kg+zu/jAHIQTIj3JER+7k=";
        public string CLI_CERT => "cercliEDYNA.p12";
        public string SERVER_CERT => "cerserEDYNA.p12";
    }
}
