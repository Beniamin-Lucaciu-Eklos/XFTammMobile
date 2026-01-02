using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Essentials;

namespace Terranova.CrossPlatform.Mobile.Core.App
{
    public interface ITrnPermissionsManager
    {
        Task<PermissionStatus> TryGrantPermissionAsync<TPermission>() where TPermission : Permissions.BasePermission, new();
    }

    public abstract class TrnPermissionsManager : ITrnPermissionsManager
    {
        public virtual async Task<PermissionStatus> TryGrantPermissionAsync<TPermission>()
            where TPermission : Permissions.BasePermission, new()
        {
            try
            {
                var status = await Permissions.CheckStatusAsync<TPermission>();
                if (status != PermissionStatus.Granted)
                    status = await Permissions.RequestAsync<TPermission>();

                return status;
            }
            catch (Exception ex)
            {
                _ = ex;
                return PermissionStatus.Unknown;
            }
        }
    }
}
