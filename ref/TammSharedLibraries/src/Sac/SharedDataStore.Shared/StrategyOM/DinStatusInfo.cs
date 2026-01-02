using ProtoBuf;
using System;
using System.Collections.Generic;

namespace SharedDataStore
{

    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    public class DinStatusInfo : IEquatable<DinStatusInfo>
    {
        public DinStatusInfo()
        {
            DinNumber = -1;
            PhysicalStatus = DinPhysicalStatus.None;
            LogicalStatus = DinLogicalStatus.None;
            InfoType = DinInfoType.StatusChange;
            Timestamp = DateTime.MinValue;
            ProgressivoDin = 0;
        }

        public int DinNumber { get; set; }

        public DinPhysicalStatus PhysicalStatus { get; set; }

        public DinLogicalStatus LogicalStatus { get; set; }

        public DinInfoType InfoType { get; set; }

        public DateTime Timestamp { get; set; }

        public uint ProgressivoDin { get; set; }


        public bool Equals(DinStatusInfo other)
        {
            if (this.DinNumber == other.DinNumber && this.PhysicalStatus == other.PhysicalStatus && this.LogicalStatus == other.LogicalStatus
                && this.InfoType == other.InfoType && this.Timestamp == other.Timestamp && this.ProgressivoDin == other.ProgressivoDin)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public class DinEqualityComparer : IEqualityComparer<DinStatusInfo>
        {
            public bool Equals(DinStatusInfo x, DinStatusInfo y)
            {
                return x.Equals(y);
            }

            public int GetHashCode(DinStatusInfo obj)
            {
                if (Object.ReferenceEquals(obj, null))
                    return 0;                         //Check whether the object is null
                int hCode = obj.DinNumber ^ (int)obj.Timestamp.Ticks;
                return hCode.GetHashCode();
            }
        }

        public override string ToString()
        {
            return $"Din Number {DinNumber}, Phisical Status: {PhysicalStatus}, Logical Status: {LogicalStatus}, Info Type {InfoType}, Timestamp: {Timestamp}, ProgressivoDin: {ProgressivoDin}";
        }
    }
}
