using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.IMP;
using Terranova.EIP.Plugin.MDM.DAL.ORM.OPE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Operators;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Security
{
    public class EncryptorTest : MdmParallelTester
    {
        [Fact]
        public void TestEncryptDecryptChineseFonts()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                string longTextChineseLanguage = "这是一个非常漫长的中文长期考试";

                string encrypted = uow.Encryptor.Encrypt(longTextChineseLanguage);
                string decrypted = uow.Encryptor.Decrypt(encrypted);

                Assert.Equal(longTextChineseLanguage, decrypted);
            }
        }

        [Theory]
        [InlineData(5000)]
        public void StressEncryptor(int timeout)
        {
            Task.Run(() =>
            {
                //var context = CreateNonDbContext(new LightweightTextEncryptor(), new TestsLogger());
                //var context = CreateNonDbContext(new TrnUnsecureClearTextEncryptor(), new TestsLogger());
                //var context = CreateNonDbContext(new AesTextEncryptor(), new TestsLogger());
                var context = CreateNonDbContext(MdmApplicationStub.Current.Container.Resolve<ITrnTextEncryptor>(), new TrnLoggerStub());

                using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(context))
                {
                    List<OperatorV1> items = new List<OperatorV1>();
                    List<OPEEx> opeExItems = new List<OPEEx>();
                    for (int i = 0; i < 100; i++)
                    {
                        OPEEx opeEx = SampleORM.BuildSampleOPEEx();
                        items.Add(OperatorV1MappingHelper.MapOperatorV1FromOPEEx(opeEx, uow.Context));
                    }
                }
            }).Wait(timeout);
        }

        [Fact]
        public void EncryptDataBaseKEY()
        {
            string keySINFOString = null;
            string keyIMPString = null;
            string keyMSEString = null;
            string keyUFIString = null;

            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                SINFOKEY keySINFO = new SINFOKEY()
                {
                    IDN = "0025"
                };

                keySINFOString = keySINFO.GetId(uow.Encryptor);

                IMPKEY keyIMP = new IMPKEY()
                {
                    IDN = "0025",
                    KIA = "001"
                };

                keyIMPString = keyIMP.GetId(uow.Encryptor);

                MSEKEY keyMSE = new MSEKEY()
                {
                    IDN = "0025",
                    KSE = "000001"
                };

                keyMSEString = keyMSE.GetId(uow.Encryptor);

                UFIKEY keyUFI = new UFIKEY()
                {
                    IDN = "0025",
                    KUF = "03C529"
                };

                keyUFIString = keyUFI.GetId(uow.Encryptor);
            }
        }

        private class AesTextEncryptor : ITrnTextEncryptor
        {
            string ITrnTextEncryptor.Decrypt(string text)
            {
                if (!text.IsNullOrEmpty())
                {
                    byte[] byText = text.FromBase64Url();
                    string encrypted = Encoding.UTF8.GetString(byText);
                    var aes = new Model.Common.SecuritySymmetric<AesManaged>();
                    string decrypted = aes.Decrypt(encrypted);
                    return decrypted;
                }
                else
                    return text;
            }

            string ITrnTextEncryptor.Encrypt(string text)
            {
                if (!text.IsNullOrEmpty())
                {
                    var aes = new Model.Common.SecuritySymmetric<AesManaged>();
                    string encrypted = aes.Encrypt(text);
                    byte[] byText = Encoding.UTF8.GetBytes(encrypted);
                    string base64Url = byText.ToBase64Url();
                    return base64Url;
                }
                else
                    return text;
            }

            public string RemoveSensitiveData(string text, ITrnContext context)
            {
                return text;
            }

            public string RemoveSensitiveData(string text, string securitySafeText, ITrnContext context)
            {
                return text;
            }
        }

        private class LightweightTextEncryptor : ITrnTextEncryptor
        {
            private const string key = "MyDummyGlobalKey";

            public string Decrypt(string text)
            {
                byte[] decoded = text.FromBase64Url();
                byte[] result = new byte[decoded.Length];

                for (int c = 0; c < decoded.Length; c++)
                {
                    result[c] = (byte)((uint)decoded[c] ^ (uint)key[c % key.Length]);
                }
                string decrypted = Encoding.UTF8.GetString(result);
                return decrypted;
            }

            public string Encrypt(string text)
            {
                if (!text.IsNullOrEmpty())
                {
                    byte[] decrypted = Encoding.UTF8.GetBytes(text);
                    byte[] encrypted = new byte[decrypted.Length];

                    for (int i = 0; i < decrypted.Length; i++)
                    {
                        encrypted[i] = (byte)(decrypted[i] ^ key[i % key.Length]);
                    }
                    string base64Url = encrypted.ToBase64Url();
                    return base64Url;
                }
                else
                    return text;
            }

            public string RemoveSensitiveData(string text, ITrnContext context)
            {
                return text;
            }

            public string RemoveSensitiveData(string text, string securitySafeText, ITrnContext context)
            {
                return text;
            }
        }
    }
}