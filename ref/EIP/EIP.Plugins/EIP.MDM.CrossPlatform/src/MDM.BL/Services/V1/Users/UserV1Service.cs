using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanyProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.Auth;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Users
{
    public class UserV1Service : MdmV1Service<IMdmUnitOfWork>, IUserV1Service
    {
        private readonly IUserV1Repository _repoUsers;
        private readonly IAuthV1Repository _repoAuth;
        private readonly IOperatorV1Repository _repoOperators;
        private readonly ICompanyV1Repository _repoCompanies;

        public UserV1Service(IUserV1Repository repoUsers, IAuthV1Repository repoEIP, ICompanyV1Repository repoCompanies, IOperatorV1Repository repoOperators)
        {
            _repoUsers = repoUsers;
            _repoAuth = repoEIP;
            _repoOperators = repoOperators;
            _repoCompanies = repoCompanies;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoUsers.UnitOfWork = UnitOfWork;
            _repoAuth.UnitOfWork = UnitOfWork;
            _repoOperators.UnitOfWork = UnitOfWork;
            _repoCompanies.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDto> LoadForApi(string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                UserExtendedV1 item = LoadForExtended(id);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void SafeUserNameAlignmentIfNeeded(UserV1 user, AuthInfoV1 authInfo)
        {
            try
            {
                if (!authInfo.UserName.IsNullOrEmpty() && authInfo.UserName != user.UserName)
                {
                    var affectedRows = _repoUsers.UpdateUserName(user.Id, authInfo.UserName);
                    if (affectedRows != 0)
                        user.UserName = authInfo.UserName;
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
            }
        }

        private UserExtendedV1 LoadForExtended(string id)
        {
            try
            {
                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                UserV1 user = _repoUsers.Load(id);
                if (user == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.Id.ToKvp(id));

                user.Operators = _repoOperators.SearchByUser(user.Id);

                var extendedUser = new UserExtendedV1(user);

                var authInfo = _repoAuth.LoadAuthInfo(UnitOfWork.Context.User.Token, user.InternalId);

                if (authInfo != null)
                {
                    extendedUser.AuthenticationKinds = authInfo.AuthenticationKinds;

                    SafeUserNameAlignmentIfNeeded(extendedUser, authInfo);
                }

                return extendedUser;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDtoCollection SearchForReport(UserV1Filters filters, TrnStringFilter operatorCode, TrnReportSettingsV1 settings)
        {
            try
            {
                IEnumerable<UserV1> items = SearchForReport(filters, settings);
                TrnDtoCollection dtoItems = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<UserV1> SearchForReport(UserV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchFilters(filters);

                var items = _repoUsers.Search(filters, settings);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(UserV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<UserV1> items = Search(true, filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<UserV1> Search(bool applyLoggedUserRules, UserV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                if (applyLoggedUserRules)
                    ApplyLoggedUserRulesToSearchFilters(filters);

                ValidateSearchFilters(filters);

                List<UserV1> items = _repoUsers.Search(filters, settings);

                foreach (UserV1 user in items)
                    user.Operators = _repoOperators.SearchByUser(user.Id);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ApplyLoggedUserRulesToSearchFilters(UserV1Filters filters)
        {
            if (UnitOfWork.Context.User.IsLoggedIn)
            {
                if (UnitOfWork.Context.User.CompanyProfileKind != MdmCompanyProfileKind.Owner)
                {
                    var allowedCompanyProfiles = UnitOfWork.Framework.SearchForLoggedUserCompanyProfiles(new CompanyProfileV1Filters(), new TrnSearchSettingsV1())?.Select(x => x.Id).ToArray() ?? new string[] { };

                    if (allowedCompanyProfiles.Length == 0)
                        allowedCompanyProfiles = new string[] { UnitOfWork.Context.User.CompanyProfileId };

                    filters = filters ?? new UserV1Filters();
                    filters.CompanyProfileId = new TrnStringArrayFilter(allowedCompanyProfiles);
                }
            }
        }

        public void ValidateSearchConstraints(WebAlarmV1Constraints constraints)
        {
            if (!constraints.Service.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(constraints.Service));

            if (constraints.Service != MdmServiceKind.Electric)
            {
                string message = "Service must be Electric";
                throw new TrnWrongParameterException(UnitOfWork.Resources, message, message);
            }
        }

        public void ValidateSearchFilters(UserV1Filters filters)
        {
            filters.Id?.Validate(TrnFilterMode.Equal);

            filters.Username?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like, TrnFilterMode.StartsWith }, TrnFilterMode.Equal);

            filters.FirstName?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Equal);

            filters.LastName?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Equal);

            filters.Email?.Validate(TrnFilterMode.Equal);

            filters.Language?.Validate(TrnFilterMode.Equal);

            filters.CompanyProfileId?.Validate(TrnFilterMode.Equal);

            filters.LastAccessDate?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Null, TrnFilterMode.NotNull, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);

            filters.Status?.Validate(TrnFilterMode.Equal);

            filters.InternalId?.Validate(TrnFilterMode.Equal);
        }

        public TrnDataOutcome<UserExtendedV1> Create(UserV1 dto)
        {
            try
            {
                ValidateRequest(dto, TrnEditMode.Create);

                var authInfo = LoadForAuthInfo(dto.Email);

                ValidateBusinessRules(dto, TrnEditMode.Create, null, authInfo);

                string internalId = authInfo.AuthInfo?.InternalId;
                bool registerFormAuthentication = (internalId.IsNullOrWhiteSpace() && authInfo.AuthInfo.AllowedAuthenticationKinds.Contains(TrnAuthenticationKind.Form)) || (!internalId.IsNullOrWhiteSpace() && (authInfo.AuthInfo.AllowedAuthenticationKinds.Contains(TrnAuthenticationKind.Form) && !authInfo.AuthInfo.AuthenticationKinds.Contains(TrnAuthenticationKind.Form)));

                if (registerFormAuthentication)
                {
                    var registerOutcome = _repoAuth.RegisterUser(UnitOfWork.Context.User.Token, dto.Email, dto.UserName, null);

                    if (!registerOutcome.IsValid)
                    {
                        string eipAUthInfo = $"{registerOutcome.Description} - {registerOutcome.Code} - { registerOutcome.Detail }";
                        string detailsMessage = $"Unable to register user: {eipAUthInfo}";
                        string additionalInformations = $"EIP.AUTH info: {eipAUthInfo}";
                        throw new TrnUnauthorizeException(UnitOfWork.Resources, additionalInformations, detailsMessage);
                    }

                    if (!registerOutcome.InternalId.IsNullOrEmpty())
                        internalId = registerOutcome.InternalId;
                }

                if (internalId.IsNullOrEmpty())
                {
                    var erroMessage = $"Unable to retrieve EIP.AUTH UserCode. The operator can not be registered in TAMM.";
                    throw new TrnUnauthorizeException(UnitOfWork.Resources, erroMessage);
                }

                if (!dto.Status.HasValue())
                    dto.Status = TrnUserStatus.Enabled.Wrap(UnitOfWork.Context);

                UserV1 createdItem = _repoUsers.Create(dto, internalId);

                UserExtendedV1 userCreatedEx = LoadForExtended(createdItem.Id);

                var outcome = userCreatedEx.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void ValidateRequest(UserV1 dto, TrnEditMode mode)
        {
            if (mode == TrnEditMode.Create || mode == TrnEditMode.Update)
            {
                if (dto == null)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.User);

                if (!dto.Language.HasValue())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Language);

                if (dto.CompanyProfile == null || dto.CompanyProfile.Id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyProfileId);

                if (dto.Operators == null || dto.Operators.Count == 0)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Operators);

                if (dto.Operators.Any(x => x.Id.IsNullOrWhiteSpace()))
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.OperatorId);
            }

            if (mode == TrnEditMode.Create)
            {
                if (dto.Email.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Email);
            }

            if (mode == TrnEditMode.Update)
            {
                if (dto.Id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                if (!dto.Status.HasValue())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Status);
            }
        }

        private void ValidateRequest(UserUsernameEditV1 dto)
        {
            if (dto.Id.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

            if (dto.NewUsername.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.NewUsername);
        }

        private void ValidateBusinessRules(UserUsernameEditV1 dto, InternalUserV1 existingUser)
        {
            if (existingUser == null)
                throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.User.ToKvp(dto.Id));

            var authInfo = _repoAuth.LoadAuthInfo(UnitOfWork.Context.User.Token, existingUser.InternalId);

            if (!authInfo.IsFormAuthenticationActive())
            {
                var erroMessage = "The change of the username is allowed only for \"Form\" authentication.";
                throw new TrnUnauthorizedResourceException(UnitOfWork.Resources, erroMessage);
            }
        }

        private void ValidateRequest(UserPasswordEditV1 dto)
        {
            if (dto.Id.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

            if (dto.CurrentPassword.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CurrentPassword);

            if (dto.NewPassword.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.NewPassword);
        }

        private void ValidateBusinessRules(UserPasswordEditV1 dto, InternalUserV1 existingUser)
        {
            if (existingUser == null)
                throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.User.ToKvp(dto.Id));

            var authInfo = _repoAuth.LoadAuthInfo(UnitOfWork.Context.User.Token, existingUser.InternalId);

            if (!authInfo.IsFormAuthenticationActive())
            {
                var erroMessage = "The change of the password is allowed only for \"Form\" authentication.";
                throw new TrnUnauthorizedResourceException(UnitOfWork.Resources, erroMessage);
            }
        }

        private List<string> SearchAvailableCompanyIdsForCompanyProfileId(string companyProfileId)
        {
            var filters = new CompanyV1Filters()
            {
                CompanyProfileId = new TrnStringFilter(companyProfileId)
            };

            var allowedCompanyIds = UnitOfWork.Framework.SearchCompanies(false, filters, new TrnSearchSettingsV1())?.Select(x => x.Id).ToList() ?? new List<string>();

            return allowedCompanyIds;
        }

        private List<string> SearchAllowedCompanyProfileIdsForLoggedUser()
        {
            var allowedCompanyProfileIds = UnitOfWork.Framework.SearchForLoggedUserCompanyProfiles(new CompanyProfileV1Filters(), new TrnSearchSettingsV1())?.Select(x => x.Id).ToList() ?? new List<string>();

            return allowedCompanyProfileIds;
        }

        private void ValidateBusinessRules(UserV1 dto, TrnEditMode mode, InternalUserV1 existingUser = null, UserAuthInfoV1 userAuthInfo = null)
        {
            if (mode == TrnEditMode.Update || mode == TrnEditMode.Delete)
            {
                if (existingUser == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.User.ToKvp(dto.Id));

                if ((mode == TrnEditMode.Delete && existingUser.IsAdmin) || (mode == TrnEditMode.Update && existingUser.IsAdmin && !UnitOfWork.Context.User.IsAdmin))
                {
                    var erroMessage = string.Format(UnitOfWork.Resources.GetResource("OperationFailedEditAccountNotAllowedMask", UnitOfWork.Context.User.GetCultureInfo()), dto.UserName.IfNullOrWhiteSpace(() => dto.Email));
                    throw new TrnUnauthorizedResourceException(UnitOfWork.Resources, erroMessage);
                }
            }

            if (mode == TrnEditMode.Create || mode == TrnEditMode.Update)
            {
                var allowedCompanyProfileIds = SearchAllowedCompanyProfileIdsForLoggedUser();

                if (!allowedCompanyProfileIds.Contains(dto.CompanyProfile.Id))
                {
                    var errorMessage = $"The required company profile is not accessible";
                    throw new TrnUnauthorizedResourceException(UnitOfWork.Resources, errorMessage);
                }

                var allowedCompanyIds = SearchAvailableCompanyIdsForCompanyProfileId(dto.CompanyProfile.Id);

                if (dto.Operators?.Any(x => !allowedCompanyIds.Contains(_repoOperators.ExtractCompanyId(x.Id))) ?? false)
                {
                    var errorMessage = $"One or more operators do not belong to the companies available for user";
                    throw new TrnUnauthorizedResourceException(UnitOfWork.Resources, errorMessage);
                }
            }

            if (mode == TrnEditMode.Create)
            {
                if (userAuthInfo == null || userAuthInfo.AuthInfo == null)
                {
                    var erroMessage = $"Unable to retrieve EIP.AUTH info. The operator can not be registered in TAMM.";
                    throw new TrnUnauthorizeException(UnitOfWork.Resources, erroMessage);
                }

                if (!userAuthInfo.Id.IsNullOrWhiteSpace())
                {
                    var erroMessage = $"Email {userAuthInfo?.AuthInfo?.Email} already registered!";
                    throw new TrnUnauthorizedResourceException(UnitOfWork.Resources, erroMessage);
                }


                if (userAuthInfo.AuthInfo.InternalId.IsNullOrWhiteSpace() && (!userAuthInfo.AuthInfo.AllowedAuthenticationKinds.Contains(TrnAuthenticationKind.Form) && !userAuthInfo.AuthInfo.AllowedAuthenticationKinds.Contains(TrnAuthenticationKind.ActiveDirectory)))
                {
                    var erroMessage = $"Unable to register new user in TAMM: no authentication available!";
                    throw new TrnUnauthorizeException(UnitOfWork.Resources, erroMessage);
                }

                if ((userAuthInfo.AuthInfo.InternalId.IsNullOrWhiteSpace() && dto.UserName.IsNullOrWhiteSpace()) || (!userAuthInfo.AuthInfo.InternalId.IsNullOrWhiteSpace() && userAuthInfo.AuthInfo.AllowedAuthenticationKinds.Contains(TrnAuthenticationKind.Form) && !userAuthInfo.AuthInfo.AuthenticationKinds.Contains(TrnAuthenticationKind.Form) && dto.UserName.IsNullOrWhiteSpace()))
                {
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.UserName);
                }
            }
        }

        private void ReconciliateAuthInfo(UserV1 dto, AuthInfoV1 authInfo)
        {
            if (authInfo != null)
            {
                if (!authInfo.UserName.IsNullOrWhiteSpace())
                    dto.UserName = authInfo.UserName;

                if (!authInfo.Email.IsNullOrWhiteSpace())
                    dto.Email = authInfo.Email;

                if (!authInfo.InternalId.IsNullOrWhiteSpace())
                    dto.InternalId = authInfo.InternalId;
            }
        }

        public TrnDataOutcome<UserV1> Update(UserV1 dto)
        {
            try
            {
                ValidateRequest(dto, TrnEditMode.Update);

                var existing = _repoUsers.Load(dto.Id);

                ValidateBusinessRules(dto, TrnEditMode.Update, existing);

                var authInfo = _repoAuth.LoadAuthInfo(UnitOfWork.Context.User.Token, existing.InternalId);

                ReconciliateAuthInfo(dto, authInfo);

                UnitOfWork.Transactional(inTransaction =>
                {
                    if (!existing.IsAdmin)
                        dto = _repoUsers.Update(dto);
                    else
                        dto = _repoUsers.UpdateLinkedOperators(dto, true);

                    dto.Operators = _repoOperators.SearchByUser(dto.Id);
                });

                var outcome = dto.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Unable to update info for user id {dto?.Id ?? "nd"}", EipLogTags.AuthModule);
                throw;
            }
        }

        public TrnDataOutcome<int> Delete(string id)
        {
            try
            {
                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                var existing = _repoUsers.Load(id);

                ValidateBusinessRules(existing ?? new UserV1 { Id = id }, TrnEditMode.Delete, existing);

                var result = 0;
                UnitOfWork.Transactional(inTransaction => result = _repoUsers.Delete(id));

                var outcome = result.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDto> LoadForAuthInfoApi(string email, TrnSearchSettingsV1 settings)
        {
            try
            {
                var item = LoadForAuthInfo(email);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private UserAuthInfoV1 LoadForAuthInfo(string email)
        {
            try
            {
                if (email.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Email);

                var users = _repoUsers.Search(new UserV1Filters { Email = new TrnStringFilter(email) }, new TrnSearchSettingsV1());

                if (!users.IsNullOrEmpty() && users.Count > 1)
                {
                    string message = $"Found {users.Count} users with {email}. Unable to retrieve the unique settings!";
                    throw new TrnWrongParameterException(UnitOfWork.Resources, message, message, MdmProperty.Email.ToKvp(email));
                }

                string userId = users?.FirstOrDefault()?.Id;

                AuthInfoV1 authInfo = _repoAuth.LoadAuthInfoByEmail(UnitOfWork.Context.User.Token, email);

                return new UserAuthInfoV1
                {
                    AuthInfo = authInfo,
                    Id = userId,
                };
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Unable to load auth info for {email ?? "nd"}", EipLogTags.AuthModule);
                throw;
            }
        }

        public TrnDataOutcome<UserV1> ChangeUsername(UserUsernameEditV1 dto)
        {
            try
            {
                ValidateRequest(dto);

                var existing = _repoUsers.Load(dto.Id);

                ValidateBusinessRules(dto, existing);

                var authOutcome = _repoAuth.ChangeUserName(UnitOfWork.Context.User.Token, existing.InternalId, dto.NewUsername);

                if (!authOutcome.IsValid)
                {
                    string eipAUthInfo = $"{authOutcome.Description} - {authOutcome.Code} - { authOutcome.Detail }";
                    string detailsMessage = $"Unable to change username: {eipAUthInfo}";
                    string additionalInformations = $"EIP.AUTH info: {eipAUthInfo}";
                    throw new TrnUnauthorizedResourceException(UnitOfWork.Resources, additionalInformations, detailsMessage);
                }

                _repoUsers.UpdateUserName(dto.Id, dto.NewUsername);

                UserV1 updatedUser = _repoUsers.Load(dto.Id);
                var outcome = updatedUser.AsCompleted();

                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Unable to change username for user id {dto?.Id ?? "nd"}", EipLogTags.AuthModule);
                throw;
            }
        }

        public TrnDataOutcome<int> ChangePassword(UserPasswordEditV1 dto)
        {
            try
            {
                ValidateRequest(dto);

                var existing = _repoUsers.Load(dto.Id);

                ValidateBusinessRules(dto, existing);

                var authOutcome = _repoAuth.ChangePassword(UnitOfWork.Context.User.Token, existing.InternalId, dto.CurrentPassword, dto.NewPassword);

                if (!authOutcome.IsValid)
                {
                    string eipAUthInfo = $"{authOutcome.Description} - {authOutcome.Code} - { authOutcome.Detail }";
                    string detailsMessage = $"Unable to change password: {eipAUthInfo}";
                    string additionalInformations = $"EIP.AUTH info: {eipAUthInfo}";
                    throw new TrnUnauthorizedResourceException(UnitOfWork.Resources, additionalInformations, detailsMessage);
                }

                int result = 1;
                var outcome = result.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Unable to change password for user id {dto?.Id ?? "nd"}", EipLogTags.AuthModule);
                throw;
            }
        }

        public TrnDataOutcome<int> ResetPassword(string id)
        {
            try
            {
                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                var existing = _repoUsers.Load(id);

                if (existing == null || existing.InternalId.IsNullOrWhiteSpace())
                {
                    string additionalInformations = existing == null ? "unknown user" : "undefined internal id (user code)";
                    string detailsMessage = $"Unable to reset password for User Id {id}: {additionalInformations}";
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmErrorCode.ResourceNotFound, additionalInformations, detailsMessage, MdmProperty.UserId.ToKvp(id));
                }

                RestoreUserPasswordOutcomeV1 authOutcome = _repoAuth.RestoreUserPassword(UnitOfWork.Context.User.Token, existing.InternalId, null);

                if (!authOutcome.IsValid)
                {
                    string eipAUthInfo = $"{authOutcome.Description} - {authOutcome.Code} - { authOutcome.Detail }";
                    string detailsMessage = $"Unable to reset password: {eipAUthInfo}";
                    string additionalInformations = $"EIP.AUTH info: {eipAUthInfo}";
                    throw new TrnUnauthorizedResourceException(UnitOfWork.Resources, additionalInformations, detailsMessage);
                }

                int result = 1;
                var outcome = result.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Unable to reset password for user id {id}", EipLogTags.AuthModule);
                throw;
            }
        }
    }
}