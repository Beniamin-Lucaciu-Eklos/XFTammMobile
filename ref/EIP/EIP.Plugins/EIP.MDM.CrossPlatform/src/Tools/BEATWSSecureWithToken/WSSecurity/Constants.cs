namespace BEATWSSecure.WSSecurity
{
    internal static class Constants
    {
        internal const string CustomTokenType = "CustomToken";
        internal const string CustomTokenPrefix = "wsse";
        internal const string CustomTokenNamespace = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd";
        internal const string UsernameTokenName = "UsernameToken";
        internal const string CustomTokenName = "CustomToken";
        internal const string IdAttributeName = "Id";
        internal const string WsUtilityPrefix = "wsu";
        internal const string WsUtilityNamespace = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd";
        internal const string CreationElementName = "Created";
        internal const string ExpirationElementName = "Expires";

        internal const string UsernameElementName = "Username";
        internal const string PasswordElementName = "Password";
        internal const string NonceElementName = "Nonce";
        internal const string TypeAttributeName = "Type";
        internal const string EncodingTypeAttributeName = "EncodingType";
        internal const string FormatDateCreate = "yyyy-MM-ddTHH:mm:ss.fffZ";
        internal const string PasswordDigestType = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#PasswordDigest";
        internal const string Base64BinaryType = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-soap-message-security-1.0#Base64Binary";
    }
}
