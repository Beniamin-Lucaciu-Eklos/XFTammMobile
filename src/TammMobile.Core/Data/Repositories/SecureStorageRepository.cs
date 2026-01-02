using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Mobile.Core.Settings;
using Terranova.CrossPlatform.Mobile.Core.Users;

namespace TammMobile.Core.Data
{
    public interface ISecureStorageRepository : ITMRepository<ITMUnitOfWork>
    {
        //Task SaveUserToStorageAsync(ITrnMobileUser user);
        //Task<ITrnMobileUser> RecoverLastUserFromStorageAsync();
        //void RemoveLastUserFromStorage();
    }

    public class SecureStorageRepository : TMRepository<ITMUnitOfWork>, ISecureStorageRepository
    {
        //    private const string UserSettingsKey = "UserKey";

        //    public Task SaveUserToStorageAsync(ITrnMobileUser user)
        //    {
        //        return TrnSettingsSecureStorage.SetAsync(UserSettingsKey, user);
        //    }

        //    public Task<ITrnMobileUser> RecoverLastUserFromStorageAsync()
        //    {
        //        return TrnSettingsSecureStorage.GetAsync<ITrnMobileUser>(UserSettingsKey);
        //    }

        //    public void RemoveLastUserFromStorage()
        //    {
        //        TrnSettingsSecureStorage.Remove(UserSettingsKey);
        //    }
    }
}