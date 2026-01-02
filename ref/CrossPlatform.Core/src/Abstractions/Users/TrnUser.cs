using System;
using System.Collections.Generic;
using System.Globalization;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.CrossPlatform.Core.Abstractions.Users
{
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface)]
    public interface ITrnUser : ITrnDto, ITrnAcquireService<ITrnUser>, ITrnClearService<ITrnUser>
    {
        string Id { get; set; }
        string OperatorCode { get; set; }
        string OperatorId { get; set; }
        string OperatorDescription { get; set; }
        string Name { get; set; }
        string FirstName { get; set; }
        string LastName { get; set; }
        string Password { get; set; }
        TrnAuthenticationKind AuthenticationKind { get; set; }
        string EipMode { get; set; }
        string Token { get; set; }
        bool IsAdmin { get; set; }
        bool IsLoggedIn { get; set; }
        string LanguageTag { get; set; }
        CultureInfo GetCultureInfo();
        string Email { get; set; }
        DateTime? LastAccessDate { get; set; }
        TrnEnum<TrnUserStatus> Status { get; set; }

        List<string> CompanyIdItems { get; }
        List<string> CompanyIdAvailableItems { get; }

        bool CanAccessByCompanyId(string companyId);
        void ThrowIfCannotAccessByCompanyId(string companyId);
        void ThrowIfCompanyIdIsNotAvailable(string companyId);
    }

    public class TrnUser : ITrnUser
    {
        public const string DefaultLanguageTag = "en";

        public TrnUser()
        {
            CompanyIdItems = new List<string>();
            CompanyIdAvailableItems = new List<string>();
            LanguageTag = DefaultLanguageTag;
        }

        public virtual ITrnUser Acquire(ITrnUser other)
        {
            if (other is not null && other != this)
            {
                Id = other.Id;
                OperatorCode = other.OperatorCode;
                OperatorId = other.OperatorId;
                OperatorDescription = other.OperatorDescription;
                Name = other.Name;
                FirstName = other.FirstName;
                LastName = other.LastName;
                Password = other.Password;
                AuthenticationKind = other.AuthenticationKind;
                EipMode = other.EipMode;
                Token = other.Token;
                IsAdmin = other.IsAdmin;
                IsLoggedIn = other.IsLoggedIn;
                LanguageTag = other.LanguageTag;
                Email = other.Email;
                LastAccessDate = other.LastAccessDate;
                Status = other.Status;

                CompanyIdItems.Clear();
                CompanyIdItems.AddRange(other.CompanyIdItems ?? new List<string>());

                CompanyIdAvailableItems.Clear();
                CompanyIdAvailableItems.AddRange(other.CompanyIdAvailableItems ?? new List<string>());
            }

            return this;
        }

        public virtual TrnUser Clear()
        {
            Acquire(new TrnUser());
            return this;
        }

        ITrnUser ITrnClearService<ITrnUser>.Clear()
        {
            return Clear();
        }

        public CultureInfo GetCultureInfo()
        {
            var ci = CultureInfo.GetCultureInfo(LanguageTag ?? string.Empty);
            return ci;
        }

        /// <summary>
        /// Id
        /// </summary>
        [TrnMap(TrnProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// EIP centralized authentication OperatorCode
        /// </summary>
        public string OperatorCode { get; set; }

        /// <summary>
        /// Id of the operator impersonated by the user
        /// </summary>
        [TrnMap(TrnProperty.OperatorId)]
        public string OperatorId { get; set; }

        /// <summary>
        /// Description of the operator impersonated by the user
        /// </summary>
        [TrnMap(TrnProperty.OperatorDescription)]
        public string OperatorDescription { get; set; }

        /// <summary>
        /// User name
        /// </summary>
        [TrnMap(TrnProperty.UserName)]
        public string Name { get; set; }

        /// <summary>
        /// First name
        /// </summary>
        [TrnMap(TrnProperty.FirstName)]
        public string FirstName { get; set; }

        /// <summary>
        /// Last name
        /// </summary>
        [TrnMap(TrnProperty.LastName)]
        public string LastName { get; set; }

        /// <summary>
        /// Password
        /// </summary>
        public string Password { get; set; }

        /// <summary>
        /// Authentication kind 
        /// </summary>
        [TrnMap(TrnProperty.AuthenticationKind)]
        public TrnAuthenticationKind AuthenticationKind { get; set; }

        /// <summary>
        /// EIP Mode
        /// </summary>
        public string EipMode { get; set; }

        /// <summary>
        /// EIP Token
        /// </summary>
        [TrnMap(TrnProperty.Token)]
        public string Token { get; set; }

        public bool IsAdmin { get; set; }

        public bool IsLoggedIn { get; set; }

        private string _languageTag;
        /// <summary>
        /// Language (Culture name)
        /// </summary>
        public string LanguageTag
        {
            get => _languageTag;
            set => _languageTag = value.IfNullOrWhiteSpace(() => DefaultLanguageTag);
        }

        /// <summary>
        /// Email
        /// </summary>
        [TrnMap(TrnProperty.Email)]
        public string Email { get; set; }

        /// <summary>
        ///  Date of last access
        /// </summary>
        [TrnMap(TrnProperty.LastAccessDate)]
        public DateTime? LastAccessDate { get; set; }

        /// <summary>
        /// Status
        /// </summary>
        [TrnMap(TrnProperty.Status)]
        public TrnEnum<TrnUserStatus> Status { get; set; }

        public List<string> CompanyIdItems { get; private set; }

        public List<string> CompanyIdAvailableItems { get; private set; }

        public bool IsCompanyIdAvailable(string companyId)
        {
            bool isAvailable = CompanyIdAvailableItems.Contains(companyId);
            return isAvailable;
        }

        public bool CanAccessByCompanyId(string companyId)
        {
            bool isAuthorized = CompanyIdItems.Contains(companyId);
            return isAuthorized;
        }

        public void ThrowIfCannotAccessByCompanyId(string companyId)
        {
            if (!CanAccessByCompanyId(companyId))
                throw new TrnUnauthorizedResourceException(null, $"CannotAccessByCompanyId:{companyId} {this}");
        }

        public void ThrowIfCompanyIdIsNotAvailable(string companyId)
        {
            if (!IsCompanyIdAvailable(companyId))
                throw new TrnUnauthorizedResourceException(null, $"CompanyIdIsNotAvailable:{companyId} {this}");
        }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(Id), Id).Add(nameof(Name), Name).Add(nameof(Email), Email);
        }
    }
}