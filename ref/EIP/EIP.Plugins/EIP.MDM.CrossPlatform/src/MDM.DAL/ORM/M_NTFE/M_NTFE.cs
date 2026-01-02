using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_NTFE
{
    [ExcludeFromCodeCoverage]
    public class M_NTFEKEY : TrnModelKey
    {
        public const string Code = "M_NTFEKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Notification type
        /// </summary>
        public string TYPN { get; set; }

        /// <summary>
        /// Key Table M_NTFE
        /// </summary>
        public string KNTFE { get; set; }

        protected override string[] GetKeys()
        {
            return new string[]
            {
                KeyToString(IDN), KeyToString(TYPN), KeyToString(KNTFE)
            };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            TYPN = ToStringKey(keys[1]);
            KNTFE = ToStringKey(keys[2]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(TYPN) && IsKeyValid(KNTFE);
        }
    }

    /// <summary>
    /// Custom reports
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class M_NTFE : M_NTFEKEY, ITrnModel
    {
        /// <summary>
        /// Status: N = New (To be processed), P = Processed (To be sent), S = Sent
        /// </summary>
        public MdmErpNotificationStatus FST { get; set; }

        /// <summary>
        /// Key table MMU
        /// </summary>
        public string KMU { get; set; }

        /// <summary>
        /// Key table MSE
        /// </summary>
        public string KSE { get; set; }

        /// <summary>
        /// Information notified (could be serialized Json)
        /// </summary>
        public string DATS { get; set; }

        /// <summary>
        /// Notification date (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DSENT { get; set; }

        /// <summary>
        /// Creation date (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime UCD { get; set; }

        /// <summary>
        /// Outcome received (could be serialized Json)
        /// </summary>
        public string DATR { get; set; }

        /// <summary>
        /// Marker for scheduler processes
        /// </summary>
        public string PTAG { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
               .AddIf(() => nameof(DSENT), DSENT)
               .Add(nameof(DATS), DATS);
        }
    }

    [ExcludeFromCodeCoverage]
    public class M_NTFE_PROCESSED_INFO : M_NTFEKEY
    {
        /// <summary>
        /// Meter serial number
        /// </summary>
        public string CODMSE { get; set; }

        /// <summary>
        /// Supply Point Code
        /// </summary>
        public string CODUTE { get; set; }

        /// <summary>
        /// Value for internal computation
        /// </summary>
        public string VAL { get; set; }

        /// <summary>
        /// Information notified (could be serialized Json)
        /// </summary>
        public string DATS { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_NTFE_PROCESSED_INFO_ForRetiEnergia2GEnablingInfoAlghorithm : M_NTFE_PROCESSED_INFO
    {
        /// <summary>
        /// APT - Imported Active Energy - Data Rate 1
        /// </summary>
        public double? APT_VR1 { get; set; }

        /// <summary>
        /// APT - Imported Active Energy - Value Data Rate 2
        /// </summary>
        public double? APT_VR2 { get; set; }

        /// <summary>
        /// APT - Imported Active Energy - Value Data Rate 3
        /// </summary>
        public double? APT_VR3 { get; set; }

        /// <summary>
        /// APT - Imported Active Energy - Value Data Rate 4
        /// </summary>
        public double? APT_VR4 { get; set; }

        /// <summary>
        /// APT - Imported Active Energy - Value Data Rate 5
        /// </summary>
        public double? APT_VR5 { get; set; }

        /// <summary>
        /// APT - Imported Active Energy - Value Data Rate 6
        /// </summary>
        public double? APT_VR6 { get; set; }

        /// <summary>
        /// AST - Exported Active Energy - Data Rate 1
        /// </summary>
        public double? AST_VR1 { get; set; }

        /// <summary>
        /// AST - Exported Active Energy - Value Data Rate 2
        /// </summary>
        public double? AST_VR2 { get; set; }

        /// <summary>
        /// AST - Exported Active Energy - Value Data Rate 3
        /// </summary>
        public double? AST_VR3 { get; set; }

        /// <summary>
        /// AST - Exported Active Energy - Value Data Rate 4
        /// </summary>
        public double? AST_VR4 { get; set; }

        /// <summary>
        /// AST - Exported Active Energy - Value Data Rate 5
        /// </summary>
        public double? AST_VR5 { get; set; }

        /// <summary>
        /// AST - Exported Active Energy - Value Data Rate 6
        /// </summary>
        public double? AST_VR6 { get; set; }

        /// <summary>
        /// IPT - Imported Reactive Inductive Energy - Data Rate 1
        /// </summary>
        public double? IPT_VR1 { get; set; }

        /// <summary>
        /// IPT - Imported Reactive Inductive Energy - Value Data Rate 2
        /// </summary>
        public double? IPT_VR2 { get; set; }

        /// <summary>
        /// IPT - Imported Reactive Inductive Energy - Value Data Rate 3
        /// </summary>
        public double? IPT_VR3 { get; set; }

        /// <summary>
        /// IPT - Imported Reactive Inductive Energy - Value Data Rate 4
        /// </summary>
        public double? IPT_VR4 { get; set; }

        /// <summary>
        /// IPT - Imported Reactive Inductive Energy - Value Data Rate 5
        /// </summary>
        public double? IPT_VR5 { get; set; }

        /// <summary>
        /// IPT - Imported Reactive Inductive Energy - Value Data Rate 6
        /// </summary>
        public double? IPT_VR6 { get; set; }

        /// <summary>
        /// IST - Exported Reactive Inductive Energy - Data Rate 1
        /// </summary>
        public double? IST_VR1 { get; set; }

        /// <summary>
        /// IST - Exported Reactive Inductive Energy - Value Data Rate 2
        /// </summary>
        public double? IST_VR2 { get; set; }

        /// <summary>
        /// IST - Exported Reactive Inductive Energy - Value Data Rate 3
        /// </summary>
        public double? IST_VR3 { get; set; }

        /// <summary>
        /// IST - Exported Reactive Inductive Energy - Value Data Rate 4
        /// </summary>
        public double? IST_VR4 { get; set; }

        /// <summary>
        /// IST - Exported Reactive Inductive Energy - Value Data Rate 5
        /// </summary>
        public double? IST_VR5 { get; set; }

        /// <summary>
        /// IST - Exported Reactive Inductive Energy - Value Data Rate 6
        /// </summary>
        public double? IST_VR6 { get; set; }

        /// <summary>
        /// PPA - Imported Active Power Peak - Data Rate 1
        /// </summary>
        public double? PPA_VR1 { get; set; }

        /// <summary>
        /// PPA - Imported Active Power Peak - Value Data Rate 2
        /// </summary>
        public double? PPA_VR2 { get; set; }

        /// <summary>
        /// PPA - Imported Active Power Peak - Value Data Rate 3
        /// </summary>
        public double? PPA_VR3 { get; set; }

        /// <summary>
        /// PPA - Imported Active Power Peak - Value Data Rate 4
        /// </summary>
        public double? PPA_VR4 { get; set; }

        /// <summary>
        /// PPA - Imported Active Power Peak - Value Data Rate 5
        /// </summary>
        public double? PPA_VR5 { get; set; }

        /// <summary>
        /// PPA - Imported Active Power Peak - Value Data Rate 6
        /// </summary>
        public double? PPA_VR6 { get; set; }

        /// <summary>
        /// PPQ - Exported Active Power Peak - Data Rate 1
        /// </summary>
        public double? PPQ_VR1 { get; set; }

        /// <summary>
        /// PPQ - Exported Active Power Peak - Value Data Rate 2
        /// </summary>
        public double? PPQ_VR2 { get; set; }

        /// <summary>
        /// PPQ - Exported Active Power Peak - Value Data Rate 3
        /// </summary>
        public double? PPQ_VR3 { get; set; }

        /// <summary>
        /// PPQ - Exported Active Power Peak - Value Data Rate 4
        /// </summary>
        public double? PPQ_VR4 { get; set; }

        /// <summary>
        /// PPQ - Exported Active Power Peak - Value Data Rate 5
        /// </summary>
        public double? PPQ_VR5 { get; set; }

        /// <summary>
        /// PPQ - Exported Active Power Peak - Value Data Rate 6
        /// </summary>
        public double? PPQ_VR6 { get; set; }
    }


    [ExcludeFromCodeCoverage]
    public class M_NTFE_SENT_INFO : M_NTFEKEY
    {
        /// <summary>
        /// Notification date (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DSENT { get; set; }

        /// <summary>
        /// Answer received (could be serialized Json)
        /// </summary>
        public string DATR { get; set; }
    }
}