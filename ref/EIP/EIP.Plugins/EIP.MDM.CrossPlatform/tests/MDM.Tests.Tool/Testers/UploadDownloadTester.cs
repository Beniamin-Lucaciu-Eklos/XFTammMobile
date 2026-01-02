using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Web;
using Terranova.EIP.Plugin.MDM.DAL.FileStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Tool.Testers
{
    public static class UploadDownloadTester
    {
        public static async Task<TrnHttpClientOutcome<byte[]>> DownloadFile(PerformOptions options)
        {
            using (var uow = TestHelper.BuildTestUnitOfWork(options.LogMessage))
            {
                var user = MdmContextFactoryStub.GetAuthenticatedUser();
                uow.Context.User.Acquire(user);

                TempUserFileKey keyFile = new TempUserFileKey()
                {
                    UserId = uow.Context.User.Id,
                    Name = "pippo.txt",
                    OriginalName = "pippo.txt",
                };

                string id = keyFile.GetId(uow.Encryptor);
                var relativeUrl = $"api/mdm/v1/web/framework/userswmassiveoperations/attachments/{id}";

                return await TestHelper.PerformGetFileAsync(relativeUrl, null, options).ConfigureAwait(false);
            }
        }
    }
}