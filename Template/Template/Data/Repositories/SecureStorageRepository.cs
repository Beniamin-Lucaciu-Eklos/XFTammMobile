
using System.Threading.Tasks;
using Terranova.CrossPlatform.Mobile.Core.Settings;
using Terranova.CrossPlatform.Mobile.Core.Users;
using Terranova.CrossPlatform.Mobile.Template.UnitsOfWork;

namespace Terranova.CrossPlatform.Mobile.Template
{
    public interface ISecureStorageRepository : ITemplateRepository<ITemplateUnitOfWork>
    {
        Task SaveUserToStorageAsync(ITrnMobileUser user);
        Task<ITrnMobileUser> RecoverLastUserFromStorageAsync();
        void RemoveLastUserFromStorage();
    }

    public class SecureStorageRepository : TemplateRepository<ITemplateUnitOfWork>, ISecureStorageRepository
    {
        private const string UserSettingsKey = "UserKey";

        public Task SaveUserToStorageAsync(ITrnMobileUser user)
        {
            return TrnSettingsSecureStorage.SetAsync(UserSettingsKey, user);
        }

        public Task<ITrnMobileUser> RecoverLastUserFromStorageAsync()
        {
            return TrnSettingsSecureStorage.GetAsync<ITrnMobileUser>(UserSettingsKey);
        }

        public void RemoveLastUserFromStorage()
        {
            TrnSettingsSecureStorage.Remove(UserSettingsKey);
        }
    }
}