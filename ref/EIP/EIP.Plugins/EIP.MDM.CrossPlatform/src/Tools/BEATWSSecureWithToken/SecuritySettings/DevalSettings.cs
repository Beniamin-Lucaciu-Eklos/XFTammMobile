namespace BEATWSSecure
{
    public class DevalSettingsTest : ISecuritySettings
    {
        /*
         * getSecurityToken usa Asymmetrico
         */

        public string CertificatePath => @"C:\Temp\MDM\GetToken\DEVAL\Test";
        public string AccessTokenUserId => "VUGcT3ksUIn3+IpjfoGFp3w8Ib8Jb6JOb+aS6iKy6rjtis9PqXog41zuFDING9pD";
        public string TokenRequestServiceCertificateFileName => "SBBWScert.p12";
        public string TokenRequestServiceCertificatePasswordEncrypted => "P5/yhRN4VsgxFKnMTId7xTYom2TEltCfPCt7/mHUzYo=";
        public string TokenRequestClientCertificateFileName => "SBBWScert.p12";
        public string TokenRequestClientCertificatePasswordEncrypted => "P5/yhRN4VsgxFKnMTId7xTYom2TEltCfPCt7/mHUzYo=";
        public string AccessTokenUrlEncrypted => "hx4ON4qS73ff+RMm/raoALROEnhrHtUcOiFEdzpwhd3fkWF84emSC4d1DhECiRWmJNmmv/7olR9HV2ZeQqwEu4O4D76aVkzZhc582skLlLDhr8wyTQjmegCXoFT6oLsbsfqP0euMrBwT1ct76R7EcWuVGNGCHtSBAYwdnUnE8wWZQVRavMAr773yzd0rppQQgpe2aIrMM21dhX6tCjImQRsNh9uq+OuI5se2gbVj7CU=";
        public string ClientCertificateDnsIdentity => ".";

        public string QueryMeterKeyCompany => "DEVAL";
        public string QueryMeterSerialNumber => "17E4E5B2100001507";
        public string QueryMeterServiceCertificateFileName => "TwoBeatWScert.p12";
        public string QueryMeterServiceCertificatePasswordEncrypted => "P5/yhRN4VsgxFKnMTId7xTYom2TEltCfPCt7/mHUzYo=";
        public string QueryMeterClientCertificateFileName => "TwoBeatWScert.p12";
        public string QueryMeterClientCertificatePasswordEncrypted => "P5/yhRN4VsgxFKnMTId7xTYom2TEltCfPCt7/mHUzYo=";
        public string QueryMeterServiceUrlEncrypted => "hx4ON4qS73ff+RMm/raoACqskgVou7d6MTLlRfAtmSP5G82Vi8qlh5Ryxl93F9hpkVe5PmowDXVnBxn9XkOwQQhYi53/bYA3uK2Bhe51IR4ucwExrgBEzzULX20p8tivYZiOxxRsTNF56eRb/OSJOtM7HWKpntxjxRB15e6/wHOP10Sx2LINUzhXIy7OTx1xSc4WmQn6FxEuGe/gx7qJE2fqKP7xc30xLGC5Vs5XDj8=";
        public string ServiceCertificateDnsIdentity => ".";
    }

    public class DevalSettingsProd : ISecuritySettings
    {
        public string CertificatePath => @"C:\Temp\MDM\GetToken\DEVAL\prod";
        public string AccessTokenUserId => "ri7vAraiDOwOVlhlLCZGjogT9s1pA5Yt9v1+ANkqYz67Uw9+nCU7lbK7wV0IwQ6/S2auwEvGJgyPp+uUNGxeMg==";
        public string TokenRequestServiceCertificateFileName => "SBB-TwoBeatWScert.p12";
        public string TokenRequestServiceCertificatePasswordEncrypted => "o0hs+oOZBDxFBQKENgASDjaUOkQIKly86K/+VPoPAgs=";
        public string TokenRequestClientCertificateFileName => "SBB-TwoBeatWScert.p12";
        public string TokenRequestClientCertificatePasswordEncrypted => "o0hs+oOZBDxFBQKENgASDjaUOkQIKly86K/+VPoPAgs=";
        public string AccessTokenUrlEncrypted => "hx4ON4qS73ff+RMm/raoALROEnhrHtUcOiFEdzpwhd1QB89UYhZEa6s/a8JWQ+2a45XboB30PUefee42Mw7hEDRIGmcsJWoGvoZVXLjg3e8qJWqP73jJa+uswCNV636MO1Vrtlr8YIpeDFN2a0r+lGKxIDmLwEpVwlPpv5mue1qjYOrq/Wlp9lqhpJ5ovUKwKRMswVxJofbxqhKetTSPuw==";
        public string ClientCertificateDnsIdentity => ".";

        public string QueryMeterKeyCompany => "DEVAL";
        public string QueryMeterSerialNumber => "17E4E5B2100001507";
        public string QueryMeterServiceCertificateFileName => "TB-TwoBeatWScert.p12";
        public string QueryMeterServiceCertificatePasswordEncrypted => "o0hs+oOZBDxFBQKENgASDiailUORmYIKjz0ILtDO+CA=";
        public string QueryMeterClientCertificateFileName => "TB-TwoBeatWScert.p12";
        public string QueryMeterClientCertificatePasswordEncrypted => "o0hs+oOZBDxFBQKENgASDiailUORmYIKjz0ILtDO+CA=";
        public string QueryMeterServiceUrlEncrypted => "hx4ON4qS73ff+RMm/raoALROEnhrHtUcOiFEdzpwhd1QB89UYhZEa6s/a8JWQ+2a45XboB30PUefee42Mw7hENKVUM/x48knHwQSczEl5m54QN2NiTA2EgZqW1/Q8LoGfwOKsrU6BC8ueidbVT3fqC+/DzH56rxAWbjbhBj6n+F1qO4qWYO+lhGfAHvAcPnF/cNGYrdje2+zOvyHOEE6jQ==";
        public string ServiceCertificateDnsIdentity => ".";
    }
}
