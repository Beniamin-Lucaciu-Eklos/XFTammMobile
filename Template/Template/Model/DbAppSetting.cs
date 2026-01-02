using System;
using System.Collections.Generic;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.CrossPlatform.Mobile.Template.Model
{
    public class DbAppSettingKind
    {
        public const string DatabaseVersion = "DBVER";

        public const string WebServerAddress = "URLM";


        public const string LastSynchronization = "SYNC";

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
