using Jose;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.OpenSsl;
using Org.BouncyCastle.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Security;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat
{
    public class EnelTwoBeatV1SecurityMaterialRepository : MdmV1Repository<IMdmUnitOfWork>, IEnelTwoBeatSecurityMaterialV1Repository
    {
        public SecurityKeyV1 GetToken(MdmJwtTokenAlgorithm algorithm, uint numberOfValidityDays)
        {
            SecurityKeyV1 ret = new SecurityKeyV1();
            ret.Kind = MdmSecurityKeyKind.Token;

            switch (algorithm)
            {
                case MdmJwtTokenAlgorithm.HS256:
                    // Define const Key this should be private secret key  stored in some safe place
                    string secret = @"Yn2kjibddFAWtnPJ2AFlL8WXmohJMCvigQggaEypa5E=";
                    ret.Value = ComputeTokenHS256(secret, numberOfValidityDays);
                    break;

                default:
                    //TODO: Prendere il path dal config o farlo prendere da EIP_CFG
                    string pemCert = @"Private-Key: (4096 bit)
modulus:
    00:dc:3e:b6:86:16:9c:3f:df:7b:b6:af:ec:0f:d5:
    5c:2a:5a:13:21:6c:49:63:2e:1c:9e:b7:08:0b:f8:
    20:f3:e3:7b:b6:54:6a:eb:da:a7:72:0e:55:32:6d:
    c5:09:6e:6a:01:e3:54:3b:23:ff:34:6f:ac:f6:69:
    74:7d:a0:f9:fd:3d:f7:9d:45:33:04:dc:ab:2d:f8:
    a4:c8:97:44:38:0b:f9:62:cd:15:4a:9a:fa:49:cc:
    59:1e:4f:50:81:bb:85:4a:33:d7:ca:fa:69:c7:05:
    61:8b:62:64:5a:dc:95:29:c4:e5:42:e6:20:99:9e:
    2c:04:08:75:c5:16:47:c9:50:66:aa:30:a7:22:73:
    3b:73:93:ed:de:ec:1c:9d:11:69:a5:ed:6c:24:7b:
    b3:3d:a9:8c:94:c8:ed:97:ea:fe:08:74:c7:56:79:
    59:6a:75:67:e0:b4:a4:b5:9f:ba:3d:78:aa:a3:40:
    8d:b4:3a:1f:c2:a3:f6:32:b8:c1:de:a2:d6:e7:62:
    44:9f:ac:d8:66:81:79:2d:a5:0f:a5:57:93:14:87:
    ed:62:ea:6b:d6:50:9c:10:da:c7:e0:31:a1:88:d9:
    26:ab:c7:e0:55:c7:25:f3:c7:81:cc:df:97:9b:52:
    19:96:c6:5b:05:2a:7a:df:08:51:d0:75:52:76:78:
    48:58:d7:7b:de:ac:bf:36:52:05:00:e4:39:cc:3a:
    2e:f1:45:3c:dc:96:30:e8:c1:88:37:e6:db:39:88:
    ec:81:72:b0:cc:e2:a3:e1:d4:ae:cd:1a:9f:d0:b4:
    22:17:b3:69:06:39:3b:24:c7:47:13:d2:8a:9d:ad:
    85:83:a1:fb:d1:0f:8f:8c:c7:6b:f5:ce:0c:9f:7f:
    e5:18:a4:04:da:06:2d:91:f9:42:56:58:f7:60:1f:
    76:91:63:b9:b3:73:6c:22:e4:47:39:89:42:cc:75:
    20:73:60:1f:96:b9:4b:f4:8e:35:e3:3c:37:e9:b6:
    eb:e1:5d:fe:6d:f0:3d:80:97:ae:cb:1d:a6:4b:ff:
    a5:b2:b5:ce:df:fe:94:11:ef:94:b1:04:0a:e9:4c:
    3a:1d:24:f9:e7:2c:76:e2:2a:f3:bd:1a:e4:21:fa:
    26:c9:df:2b:4c:89:20:7c:cc:b7:29:a5:32:a0:bd:
    bd:6c:bf:68:1a:0e:fa:38:eb:db:ce:77:0f:82:68:
    5c:b9:2d:df:2b:38:5a:90:bc:50:c9:81:c3:b5:f7:
    10:52:3c:fb:ee:10:dd:d2:38:39:30:c6:5e:be:c2:
    5b:1a:0c:a0:85:f8:82:7f:42:05:65:da:82:dd:aa:
    1f:fd:d8:32:da:e6:25:f6:aa:18:82:57:d2:54:8f:
    79:6c:f7
publicExponent: 65537 (0x10001)
privateExponent:
    73:42:5a:90:d7:9a:53:8e:e8:16:56:00:6a:d4:d4:
    93:d1:69:bb:8f:08:e4:df:87:d8:c3:9e:71:6d:1c:
    09:a6:5d:e2:b0:50:f8:37:08:74:16:ee:1d:22:f6:
    ff:95:89:e2:8d:0e:52:98:e7:00:91:04:ea:3b:8b:
    dc:06:f7:6c:c1:16:29:76:c2:59:64:06:2d:5b:b7:
    18:c6:98:cb:df:f0:55:f5:4f:94:28:80:9d:48:54:
    c7:18:e8:df:cb:bb:d8:76:43:13:15:73:6f:d4:f0:
    14:5a:9c:7c:34:7d:d7:4b:14:53:ab:4d:1a:37:7d:
    7f:6a:d1:ff:1f:46:d8:22:bc:67:8a:68:9d:0d:c2:
    ea:1c:5b:5a:d3:23:b2:4b:1f:87:d7:35:45:ee:7a:
    81:e5:8e:0d:7b:0d:63:f8:75:93:05:52:20:7e:06:
    fe:40:8c:e9:3a:80:0c:10:98:0d:7d:6d:87:5b:cc:
    0c:aa:72:5e:91:21:d1:af:80:bd:bb:68:4d:d4:ce:
    66:e5:b4:a6:08:51:db:42:4b:6a:d2:e6:c4:d2:d1:
    b7:77:48:91:f2:c3:89:ca:84:d9:5d:ff:d4:37:18:
    16:c3:d6:31:ed:b3:7d:dd:45:9f:6a:cf:d3:57:e6:
    ce:51:e5:e6:51:31:d6:30:6b:68:75:4d:7f:74:39:
    1f:54:b2:ed:11:a8:75:2d:be:ad:25:ca:5c:e5:ea:
    55:8c:f0:d3:33:07:b5:bc:a6:49:2e:a4:46:a7:fb:
    2e:d3:8b:54:a8:71:33:4a:18:55:f4:97:6c:aa:f4:
    b4:df:47:34:96:60:51:5c:b2:c3:b0:f4:14:b4:5b:
    bd:10:40:10:80:dd:e5:29:14:a5:cd:51:21:c1:d9:
    17:29:6b:51:eb:5a:ac:98:0e:1e:69:3f:c7:ac:1f:
    90:66:ea:b9:05:1a:f8:c5:a8:76:05:ba:a2:0d:a6:
    d8:a3:20:1d:23:d4:ce:d5:49:d2:fd:be:49:b4:9a:
    98:c9:31:95:7b:cd:ee:35:52:3c:4a:10:69:93:8e:
    ea:87:d4:77:aa:0c:3c:68:91:93:c2:d8:8e:63:f9:
    91:b3:82:87:f0:f0:03:30:a2:16:0f:e0:1b:87:83:
    43:09:0a:9b:ba:d8:4c:ed:1c:83:83:42:de:21:64:
    c9:6a:5f:58:1c:ef:b5:6b:1e:58:c4:af:11:66:09:
    7d:a2:de:d1:e1:21:fe:f6:6e:63:51:e5:3f:a5:cd:
    99:d1:0f:5c:59:e7:66:e9:96:da:5c:0e:db:61:82:
    14:eb:17:df:3f:40:04:c3:31:12:5c:05:81:ad:8f:
    ae:9f:67:a1:f1:e5:f6:55:4c:4b:8a:77:68:27:17:
    0b:29
prime1:
    00:ef:c0:17:fd:81:5e:93:0e:38:ac:c7:d8:95:15:
    87:74:74:e1:cf:3c:83:2a:97:df:55:26:da:f6:dc:
    c0:cb:7e:77:f1:db:a2:b0:14:4d:78:5b:be:fb:c4:
    6d:91:c3:ee:36:c6:5f:c0:83:76:26:df:68:3f:3c:
    7e:c7:03:f1:f4:ed:66:ad:48:9f:75:20:d2:42:d7:
    67:e1:87:99:1d:ad:c6:99:75:42:6e:1c:6a:70:af:
    66:35:23:bc:e1:0f:c4:89:48:f9:b3:eb:c3:3f:57:
    03:fe:10:68:d0:44:0f:d5:bb:79:2b:5f:59:57:a9:
    5b:71:5e:44:79:a3:1c:fd:8d:28:3f:64:99:1a:ef:
    11:9d:30:ad:f5:7b:7a:2c:bd:6d:1d:d2:93:60:72:
    a5:6f:d6:ba:98:ae:84:37:59:6e:de:8d:e0:32:a0:
    e1:91:c0:8a:4a:c3:65:9a:2f:f5:80:6b:86:81:f6:
    cc:0e:16:0f:91:7d:55:11:0b:1f:eb:3c:93:e4:05:
    28:4d:91:cd:ec:93:ae:bf:be:6d:44:32:53:1f:f0:
    e2:db:77:c2:3d:4e:12:3c:98:0a:3d:e4:a8:0e:ad:
    a7:07:7b:9c:e1:77:09:dd:50:f7:6a:7d:07:ce:9f:
    c5:91:ed:0d:9b:18:b3:af:b4:c1:81:72:14:75:4c:
    9d:2b
prime2:
    00:eb:2c:2e:6e:c4:ee:65:f8:24:31:ce:4b:36:83:
    e8:c1:df:51:b2:ef:b4:1e:2c:dc:0d:3f:ad:e0:38:
    70:ff:42:18:3e:48:be:b9:fc:cf:2e:33:ba:66:a8:
    eb:86:85:ea:b2:8f:58:1b:ca:34:32:29:1e:18:2a:
    d6:88:54:be:37:9d:2b:85:73:d1:39:32:de:2e:b1:
    87:a0:cc:b8:f3:36:9f:88:0e:c6:38:3e:28:dd:93:
    ab:4f:1b:3e:9c:2f:0b:fb:b2:23:a1:d5:00:ec:36:
    7f:fd:ba:2c:c8:99:67:3b:4a:7f:dd:51:84:a3:a1:
    37:fa:25:e4:a5:d9:33:46:e3:20:58:c6:c2:2c:41:
    11:3b:9e:1d:fb:99:fd:2b:da:de:34:28:b2:43:a5:
    ed:05:9f:4b:09:04:12:7f:9f:2e:98:5e:8f:c4:ae:
    46:f9:e7:13:ae:a5:c3:8c:e4:df:f6:c7:cb:31:6a:
    8b:0d:7f:6f:46:fe:34:70:8c:88:d0:7b:21:2c:ff:
    27:a0:cc:ff:30:06:a0:5b:ab:ac:5d:de:67:bc:88:
    8e:6f:3f:c6:08:f6:5a:b5:66:86:e9:62:14:9b:f2:
    03:28:ff:10:7e:1f:9e:8a:c0:49:b4:9c:c7:64:2a:
    f8:3e:f0:df:1d:1e:24:d9:c0:5e:d1:b6:13:a4:46:
    c1:65
exponent1:
    03:4c:bb:87:cb:ae:07:8c:1c:8f:94:38:90:e4:b8:
    f6:8b:5d:48:42:e6:f3:41:1f:db:c6:2b:21:56:ac:
    78:a0:86:fa:17:31:c8:06:9f:82:56:90:ec:5a:29:
    bf:e5:d8:73:7c:8b:78:d4:d6:5d:76:99:b2:b5:1c:
    71:94:c6:51:be:aa:b9:1b:d4:c6:01:eb:a2:eb:e0:
    0c:24:97:a0:e6:f1:62:cf:50:58:bf:9f:5f:69:aa:
    98:74:a3:76:dd:86:b0:f5:06:2a:c9:c5:e8:2b:44:
    6c:cc:c1:04:8c:cb:42:ff:cf:8d:1f:44:d5:86:09:
    32:28:3f:fd:04:97:b3:8d:ab:ce:23:8e:4f:e6:96:
    71:79:68:0b:86:e5:89:94:19:da:5d:39:96:0c:3d:
    e6:aa:27:eb:4e:0b:97:cf:6d:4d:36:da:ad:17:b5:
    c3:11:c9:55:7a:16:fd:e6:47:14:bb:66:20:87:cb:
    0b:2e:96:8c:44:13:55:a6:b7:8b:bf:4b:b1:c9:b8:
    62:48:ed:72:a2:1d:b7:99:e1:5b:1c:ee:33:f4:56:
    ca:fa:7c:fb:e7:05:2d:3c:52:77:c3:9b:e4:87:d3:
    52:b1:0a:d9:b7:8f:b5:32:16:15:ab:1e:de:63:28:
    8e:f7:9a:46:56:32:b2:ea:63:f7:6a:20:89:f4:c1:
    fd
exponent2:
    00:b1:f0:0c:f5:ec:f5:80:9b:df:2e:fc:2a:f6:85:
    9a:30:4e:bb:6f:4b:65:1a:4b:d0:f8:09:4d:93:50:
    c1:56:b1:f8:cb:ef:98:b7:fa:eb:fb:c6:51:ec:69:
    35:43:e4:c1:ae:f7:3c:b0:52:2f:6a:20:a8:4f:9a:
    e2:15:e7:20:c1:cd:9e:e7:6b:b9:4b:b1:0c:61:82:
    1b:df:f3:e6:a0:c7:9c:af:82:96:42:69:ed:db:b1:
    66:b6:05:24:3b:62:71:8b:b0:be:bb:2d:02:74:b7:
    cb:e1:fb:e2:f4:a8:f5:6d:ec:31:91:10:a3:ee:77:
    06:76:b4:03:2b:e5:8a:a1:c1:2a:71:61:79:fb:a8:
    03:d4:fb:0f:2e:96:d5:f3:3f:b8:4e:f8:d7:e0:cd:
    83:e8:74:1d:7f:25:e0:a5:45:99:28:da:ab:a7:22:
    42:3b:c5:b6:a3:b7:72:9d:81:73:60:32:cd:b0:87:
    2f:cd:37:b5:c7:9e:81:a9:02:fc:65:da:34:40:ea:
    92:5e:5d:9d:5c:06:37:81:05:04:f7:45:57:72:54:
    54:89:22:54:c1:e5:3c:be:f2:63:73:e4:ad:39:4d:
    45:4c:d8:a8:ee:f5:17:ad:5e:4e:a6:64:d5:8d:19:
    e2:19:25:81:7b:73:9a:68:53:e0:aa:86:3c:98:58:
    9c:ed
coefficient:
    00:cc:97:e7:ef:68:52:0c:08:5a:1f:c9:3f:18:94:
    4f:a3:28:94:ef:76:af:36:fc:52:4e:be:16:1d:09:
    09:86:d7:a4:cf:a2:6d:10:8c:0a:0a:f1:3b:a3:81:
    b6:26:a9:11:66:bb:0d:3f:2d:74:ec:a1:a1:3a:72:
    b2:9b:af:73:ab:e8:56:1e:31:08:21:ec:52:aa:16:
    94:30:33:1e:d4:0f:2b:e1:3c:b5:0c:41:b9:62:05:
    cb:9b:c1:3c:83:05:a2:33:d2:b3:01:46:25:a9:5d:
    87:48:f4:46:ac:6f:57:31:b9:d2:8f:9b:56:6f:b4:
    6e:82:a8:cf:dc:9c:ed:da:c9:9e:df:32:4d:d8:5d:
    21:26:07:89:58:06:12:34:b3:12:bd:e1:00:06:5c:
    a6:4c:90:21:50:dc:4f:3b:f2:fb:f5:1a:17:e3:c2:
    e2:ac:92:a9:d2:88:1b:0e:8e:58:58:29:6d:17:87:
    72:b3:b4:c5:c4:6a:90:8c:e6:ec:0f:4e:1b:80:bd:
    ea:88:37:82:e3:96:0e:0f:2a:92:55:ec:8c:06:c4:
    25:f5:70:d1:d5:02:ff:1f:cc:07:22:73:70:6a:b9:
    8f:4a:f5:13:87:80:7f:ad:50:cb:73:a0:55:18:e0:
    45:16:2b:de:d3:cf:84:4e:d1:9b:24:3a:1d:14:22:
    73:18
-----BEGIN RSA PRIVATE KEY-----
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
-----END RSA PRIVATE KEY-----";
                    ret.Value = ComputeTokenRSA256(pemCert, numberOfValidityDays);
                    break;
            }

            return ret;
        }

        private string ComputeTokenHS256(string secret, uint numberOfValidityDays)
        {
            try
            {
                var secretKey = Encoding.UTF8.GetBytes(secret);

                var payload = new Dictionary<string, object>()
                {
                    { "sub", 1},
                    { "name", "Test"},
                    { "exp", (Int32)DateTime.Now.AddDays(numberOfValidityDays).Subtract(new DateTime(1970, 1, 1)).TotalSeconds},
                    { "iat", (Int32)DateTime.Now.Subtract(new DateTime(1970, 1, 1)).TotalSeconds},
                };

                string tokenString = JWT.Encode(payload, secretKey, JwsAlgorithm.HS256);
                return tokenString;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private string ComputeTokenRSA256(string pemcert, uint numberOfValidityDays)
        {
            try
            {
                RSAParameters rsaParams;
                using (var tr = new StringReader(pemcert))
                {
                    var pemReader = new PemReader(tr);
                    var keyPair = pemReader.ReadObject() as AsymmetricCipherKeyPair;
                    if (keyPair == null)
                    {
                        throw new Exception("Could not read RSA private key");
                    }
                    var privateRsaParams = keyPair.Private as RsaPrivateCrtKeyParameters;
                    rsaParams = DotNetUtilities.ToRSAParameters(privateRsaParams);
                }
                using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider())
                {
                    rsa.ImportParameters(rsaParams);
                    var payload = new Dictionary<string, object>()
                    {
                        { "sub", 1},
                        { "name", "Test"},
                        { "exp", (Int32)DateTime.Now.AddDays(numberOfValidityDays).Subtract(new DateTime(1970, 1, 1)).TotalSeconds},
                        { "iat", (Int32)DateTime.Now.Subtract(new DateTime(1970, 1, 1)).TotalSeconds},
                    };
                    string tokenString = JWT.Encode(payload, rsa, JwsAlgorithm.RS256);
                    return tokenString;
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}