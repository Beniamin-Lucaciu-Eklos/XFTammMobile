using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.Users;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwFeatures;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.Auth;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGNOPE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LNG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.OPE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Users
{
    public class UserV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IUserV1Repository
    {
        public InternalUserV1 Load(string id)
        {
            try
            {
                InternalUserV1 item = null;

                LGNKEY key = TrnModelKey.FromId<LGNKEY>(id, UnitOfWork.Encryptor);

                LGNEx lgnEx = LGNDB.Load(key.IDH, key.KLGN, null, UnitOfWork);

                if (lgnEx != null)
                {
                    item = UserV1MappingHelper.MapUserV1(lgnEx, UnitOfWork.Context);
                    FillWithHiddenPermissionsIfNeeded(item, UnitOfWork.Context);
                }

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public bool ExistsUserV1(string kauth)
        {
            try
            {
                var lgn = LGNDB.LoadByKauth(kauth, UnitOfWork);
                return lgn != null;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public LoggedUserV1 LoadLoggedUser(string operatorCode)
        {
            try
            {
                LoggedUserV1 loggedUser = null;

                LGNEx lgnEx = LGNDB.Load(null, null, operatorCode, UnitOfWork);

                if (lgnEx != null)
                {
                    loggedUser = UserV1MappingHelper.MapLoggedUserV1(lgnEx, UnitOfWork.Context);
                    FillWithHiddenPermissionsIfNeeded(loggedUser, UnitOfWork.Context);
                }

                return loggedUser;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<UserV1> Search(UserV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                filters = filters ?? new UserV1Filters();

                List<UserV1> items = new List<UserV1>();

                var keySinfoc = new TrnModelKeyArrayFilter<SINFOCKEY>(filters.CompanyProfileId, UnitOfWork.Encryptor);

                var keyLgn = new TrnModelKeyArrayFilter<LGNKEY>(filters.Id, UnitOfWork.Encryptor);

                List<LGNEx> lgnExtItems = LGNDB.Search(keyLgn, filters.InternalId, filters.Username, filters.FirstName, filters.LastName, filters.Email, filters.Language, keySinfoc, filters.LastAccessDate, filters.Status, filters.SwFeatureCode, settings.MaxItems, UnitOfWork);

                foreach (LGNEx lgnEx in lgnExtItems)
                {
                    var item = UserV1MappingHelper.MapUserV1(lgnEx, UnitOfWork.Context);
                    FillWithHiddenPermissionsIfNeeded(item, UnitOfWork.Context);
                    items.Add(item);
                }

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public string GetOperatorCode(UserV1 item)
        {
            try
            {
                return TrnModelKey.FromId<LGNKEY>(item.Id, UnitOfWork.Encryptor).KAUTH;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public UserV1 Create(UserV1 dto, string kauth)
        {
            try
            {
                UserV1 dtoCreated = null;

                SINFOCKEY keySinfoc = TrnModelKey.FromId<SINFOCKEY>(dto.CompanyProfile.Id, UnitOfWork.Encryptor);

                LGN lgn = UserV1MappingHelper.MapUserV1(dto, UnitOfWork.Context);
                lgn.IDH = keySinfoc.IDH;
                lgn.KAUTH = kauth;

                UnitOfWork.Transactional(inTransaction =>
                {
                    lgn = LGNDB.Create(lgn, UnitOfWork);

                    dto.Id = lgn.GetId(UnitOfWork.Encryptor);
                    CreateLGNOPE(dto);

                    dtoCreated = Load(lgn.GetId(UnitOfWork.Encryptor));
                });

                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public UserV1 Update(UserV1 dto)
        {
            try
            {
                UserV1 dtoUpdated = null;

                LGN lgn = UserV1MappingHelper.MapUserV1(dto, UnitOfWork.Context);

                UnitOfWork.Transactional(inTransaction =>
                {
                    lgn = LGNDB.Update(lgn, UnitOfWork);

                    UpdateLinkedOperators(dto);
                });

                dtoUpdated = Load(dto.Id);

                return dtoUpdated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UpdateUserName(string id, string userName)
        {
            try
            {
                LGNKEY keyLgn = TrnModelKey.FromId<LGNKEY>(id, UnitOfWork.Encryptor);

                int affectedRows = LGNDB.UpdateUserName(keyLgn, userName, UnitOfWork);
                return affectedRows;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public UserV1 UpdateLinkedOperators(UserV1 dto, bool reloadDto = false)
        {
            try
            {
                var keyLgn = LGNKEY.FromId<LGNKEY>(dto.Id, UnitOfWork.Encryptor);

                UnitOfWork.Transactional(inTransaction =>
                {
                    LGNOPEDB.DeleteByUser(keyLgn, UnitOfWork);

                    CreateLGNOPE(dto);
                });

                if (reloadDto)
                    dto = Load(dto.Id);

                return dto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int Delete(string id)
        {
            try
            {
                LGNKEY keyLgn = TrnModelKey.FromId<LGNKEY>(id, UnitOfWork.Encryptor);

                LGNOPEDB.DeleteByUser(keyLgn, UnitOfWork);

                int affectedRows = LGNDB.Delete(keyLgn, UnitOfWork);
                return affectedRows;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public IMdmUser MapMdmUser(UserV1 user, string token)
        {
            return UserV1MappingHelper.MapMdmUser(user, token, UnitOfWork.Context);
        }

        private void CreateLGNOPE(UserV1 user)
        {
            LGNKEY keyLgn = LGNKEY.FromId<LGNKEY>(user.Id, UnitOfWork.Encryptor);

            UnitOfWork.Transactional(inTransaction =>
            {
                foreach (var ope in user.Operators)
                {
                    OPEKEY opeKey = TrnModelKey.FromId<OPEKEY>(ope.Id, UnitOfWork.Encryptor);

                    LGNOPE lgnope = new LGNOPE()
                    {
                        IDH = keyLgn.IDH,
                        KLGN = keyLgn.KLGN,
                        IDN = opeKey.IDN,
                        KOP = opeKey.KOP,
                    };

                    LGNOPEDB.Create(lgnope, UnitOfWork);
                }
            });
        }

        private static void FillWithHiddenPermissionsIfNeeded(UserV1 user, ITrnContext context)
        {
            if (HasAdminPermission(user))
            {
                FillWithHiddenPermissions(user, context);
            }
        }

        private static void FillWithHiddenPermissionsIfNeeded(InternalUserV1 user, ITrnContext context)
        {
            if (user.HasAdminPermission)
            {
                FillWithHiddenPermissions(user, context);
            }
        }

        private static void FillWithHiddenPermissions(UserV1 user, ITrnContext context)
        {
            user.SwFeatures = new List<SwFeatureV1>();
            user.SwFeatures.Add(UserV1MappingHelper.MapUserSwFeatureCode(MdmConstants.AccountPermissionExtendedCode, context));
            user.SwFeatures.Add(UserV1MappingHelper.MapUserSwFeatureCode(MdmConstants.TrnPermissionExtendedCode, context));
        }

        private static bool HasAdminPermission(UserV1 user)
        {
            return user?.SwFeatures?.Any(x => x.Code == MdmConstants.AdminPermissionExtendedCode) ?? false;
        }

        public int UpdateLastAccessInfo(string id, DateTime lastAccess)
        {
            try
            {
                LGNKEY keyLgn = TrnModelKey.FromId<LGNKEY>(id, UnitOfWork.Encryptor);

                int affectedRows = LGNDB.UpdateLastAccessInfo(keyLgn, lastAccess, UnitOfWork);
                return affectedRows;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}