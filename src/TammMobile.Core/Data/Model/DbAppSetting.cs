using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core.Data
{
    public class DbAppSettingKind
    {
        public const string DatabaseVersion = "DBVER";

        public const string SerializedCommDevice = "OPP";

        public const string WebServerAddress = "URLM";

        public const string WfmId = "WFID";

        public const string LastSynchronization = "SYNC";

        public const string EipMode = "EIPMODE";

        public const string LicenseExpirationDate = "LIEX";

        public const string LicenseStatus = "LIST";

        public const string HandHeldId = "HandHeldId";

        public const string ActivationKey = "ACTIVATIONKEY";

        public const string OfflineForced = "OfflineForced";

        public const string AppActivityCounter = "DWOCounter";

        public const string MDO = "MDO";

        public const string LastLoggedInUserName = nameof(LastLoggedInUserName);

        public const string LastLoggedInCompanyId = nameof(LastLoggedInCompanyId);
    }

    public class DbAppSetting
    {
        public DbAppSetting()
        {
        }

        public DbAppSetting(string id, string value)
        {
            Id = id;
            Value = value;
        }

        public string Id { get; set; }

        public string Value { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(Id), Id).Add(nameof(Value), Value);
        }
    }
}