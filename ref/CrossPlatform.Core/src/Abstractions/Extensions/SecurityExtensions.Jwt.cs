#if NET472
using Jose;
using System;
using System.Collections.Generic;
using System.Text;

namespace Terranova.CrossPlatform.Core.Abstractions;

public static partial class SecurityExtensions
{
    public static DateTimeOffset GetTokenExpireDateTimeOffset(this string token)
    {
        var payloadData = JWT.Payload<Dictionary<string, object>>(token);
        object exp = payloadData["exp"];

        var expUnixSeconds = Convert.ToInt64(exp);
        var dtExpireDate = DateTimeOffset.FromUnixTimeSeconds(expUnixSeconds);
        return dtExpireDate;
    }

    //public static string ToTokenHS256(this string key, uint numberOfValidityDays, params KeyValuePair<string, object>[] payload)
    //{
    //    var byKey = Encoding.UTF8.GetBytes(key);

    //    string token = JWT.Encode(payload, key, JwsAlgorithm.HS256);
    //    return token;
    //}

    //        public static string ToTokenRSA256(string pemcert, uint numberOfValidityDays)
    //        {
    //            System.IdentityModel.Tokens.
    //            try
    //            {
    //                RSAParameters rsaParams;
    //                using (var tr = new StringReader(pemcert))
    //                {
    //                    var pemReader = new PemReader(tr);
    //                    var keyPair = pemReader.ReadObject() as AsymmetricCipherKeyPair;
    //                    if (keyPair is null)
    //                    {
    //                        throw new Exception("Could not read RSA private key");
    //                    }
    //                    var privateRsaParams = keyPair.Private as RsaPrivateCrtKeyParameters;
    //                    rsaParams = DotNetUtilities.ToRSAParameters(privateRsaParams);
    //                }
    //                using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider())
    //                {
    //                    rsa.ImportParameters(rsaParams);
    //                    var payload = new Dictionary<string, object>()
    //                    {
    //                        { "sub", 1},
    //                        { "name", "Test"},
    //#if DEBUG _ SKIP _ AUTH
    //                        { "exp", 1586341766 },
    //                        { "iat", 1554805766 },
    //#else
    //                        { "exp", (Int32)DateTime.Now.AddDays(numberOfValidityDays).Subtract(new DateTime(1970, 1, 1)).TotalSeconds},
    //                        { "iat", (Int32)DateTime.Now.Subtract(new DateTime(1970, 1, 1)).TotalSeconds},
    //#endif
    //                    };
    //                    string tokenString = JWT.Encode(payload, rsa, JwsAlgorithm.RS256);
    //                    return tokenString;
    //                }
    //            }
    //            catch (Exception ex)
    //            {
    //                UnitOfWork.Logger.WriteError(ex);
    //                throw;
    //            }
    //        }
}
#endif