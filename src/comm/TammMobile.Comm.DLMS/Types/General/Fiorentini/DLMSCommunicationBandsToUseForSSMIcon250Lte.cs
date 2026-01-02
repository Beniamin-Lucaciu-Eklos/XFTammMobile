using System;
using System.Collections.Generic;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Types.General.Fiorentini
{
    [Flags]
    public enum DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags
    {
        CommunicationBandCatMLte01 = 0x1,
        CommunicationBandCatMLte02 = 0x2,
        CommunicationBandCatMLte03 = 0x4,
        CommunicationBandCatMLte04 = 0x8,
        CommunicationBandCatMLte05 = 0x10,
        CommunicationBandCatMLte08 = 0x20,
        CommunicationBandCatMLte12 = 0x40,
        CommunicationBandCatMLte13 = 0x80,
        CommunicationBandCatMLte18 = 0x100,
        CommunicationBandCatMLte19 = 0x200,
        CommunicationBandCatMLte20 = 0x400,
        CommunicationBandCatMLte25 = 0x800,
        CommunicationBandCatMLte26 = 0x1000,
        CommunicationBandCatMLte27 = 0x2000,
        CommunicationBandCatMLte28 = 0x4000,
        CommunicationBandCatMLte31 = 0x8000,
        CommunicationBandCatMLte66 = 0x10000,
        CommunicationBandCatMLte72 = 0x20000,
        CommunicationBandCatMLte73 = 0x40000,
        CommunicationBandCatMLte85 = 0x80000,
    }

    [Flags]
    public enum DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags
    {
        CommunicationBandNBIoTLte01 = 0x1,
        CommunicationBandNBIoTLte02 = 0x2,
        CommunicationBandNBIoTLte03 = 0x4,
        CommunicationBandNBIoTLte04 = 0x8,
        CommunicationBandNBIoTLte05 = 0x10,
        CommunicationBandNBIoTLte08 = 0x20,
        CommunicationBandNBIoTLte12 = 0x40,
        CommunicationBandNBIoTLte13 = 0x80,
        CommunicationBandNBIoTLte18 = 0x100,
        CommunicationBandNBIoTLte19 = 0x200,
        CommunicationBandNBIoTLte20 = 0x400,
        CommunicationBandNBIoTLte25 = 0x800,
        CommunicationBandNBIoTLte28 = 0x1000,
        CommunicationBandNBIoTLte31 = 0x2000,
        CommunicationBandNBIoTLte66 = 0x4000,
        CommunicationBandNBIoTLte71 = 0x8000,
        CommunicationBandNBIoTLte72 = 0x10000,
        CommunicationBandNBIoTLte73 = 0x20000,
        CommunicationBandNBIoTLte85 = 0x40000,
    }

    public class DLMSCommunicationBandsToUseForSSMIcon250Lte
    {
        public string CatMHexString = null;
        public string NBIoTHexString = null;

        private string CatMBinString = null;
        private string NBIoTBinString = null;

        private DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags CatMContent { get; set; }
        private DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags NBIoTContent { get; set; }

        private Dictionary<int, DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags> DictDLMSCatMCommunicationBandConfigurationList { get; set; }
        private Dictionary<int, DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags> DictDLMSNBIoTCommunicationBandConfigurationList { get; set; }
        private Dictionary<DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags, int> ReverseDictDLMSCatMCommunicationBandConfigurationList { get; set; }
        private Dictionary<DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags, int> ReverseDictDLMSNBIoTCommunicationBandConfigurationList { get; set; }


        public DLMSCommunicationBandsToUseForSSMIcon250Lte()
        {
        }

        public DLMSCommunicationBandsToUseForSSMIcon250Lte(string catmHexString, string nbiotHexString)
        {
            ConvertHexStringToBinString(catmHexString, nbiotHexString);
            DictDLMSCatMCommunicationBandConfigurationList = GetDLMSCatMCommunicationBandConfigurationDict();
            DictDLMSNBIoTCommunicationBandConfigurationList = GetDLMSNBIoTCommunicationBandConfigurationDict();
            MakeInternalCommunicationBandsConfigurationFlags();
        }

        public bool CommunicationBandCatMLte01
        {
            get { return this.CatMContent.HasFlag(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte01); }
            set { SetCatMContentFlag(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte01, value); }
        }

        public bool CommunicationBandCatMLte02
        {
            get { return this.CatMContent.HasFlag(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte02); }
            set { SetCatMContentFlag(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte02, value); }
        }

        public bool CommunicationBandCatMLte03
        {
            get { return this.CatMContent.HasFlag(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte03); }
            set { SetCatMContentFlag(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte03, value); }
        }

        public bool CommunicationBandCatMLte04
        {
            get { return this.CatMContent.HasFlag(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte04); }
            set { SetCatMContentFlag(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte04, value); }
        }

        public bool CommunicationBandCatMLte05
        {
            get { return this.CatMContent.HasFlag(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte05); }
            set { SetCatMContentFlag(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte05, value); }
        }

        public bool CommunicationBandCatMLte08
        {
            get { return this.CatMContent.HasFlag(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte08); }
            set { SetCatMContentFlag(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte08, value); }
        }

        public bool CommunicationBandCatMLte12
        {
            get { return this.CatMContent.HasFlag(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte12); }
            set { SetCatMContentFlag(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte12, value); }
        }

        public bool CommunicationBandCatMLte13
        {
            get { return this.CatMContent.HasFlag(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte13); }
            set { SetCatMContentFlag(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte13, value); }
        }

        public bool CommunicationBandCatMLte18
        {
            get { return this.CatMContent.HasFlag(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte18); }
            set { SetCatMContentFlag(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte18, value); }
        }

        public bool CommunicationBandCatMLte19
        {
            get { return this.CatMContent.HasFlag(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte19); }
            set { SetCatMContentFlag(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte19, value); }
        }

        public bool CommunicationBandCatMLte20
        {
            get { return this.CatMContent.HasFlag(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte20); }
            set { SetCatMContentFlag(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte20, value); }
        }

        public bool CommunicationBandCatMLte25
        {
            get { return this.CatMContent.HasFlag(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte25); }
            set { SetCatMContentFlag(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte25, value); }
        }

        public bool CommunicationBandCatMLte26
        {
            get { return this.CatMContent.HasFlag(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte26); }
            set { SetCatMContentFlag(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte26, value); }
        }

        public bool CommunicationBandCatMLte27
        {
            get { return this.CatMContent.HasFlag(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte27); }
            set { SetCatMContentFlag(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte27, value); }
        }

        public bool CommunicationBandCatMLte28
        {
            get { return this.CatMContent.HasFlag(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte28); }
            set { SetCatMContentFlag(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte28, value); }
        }

        public bool CommunicationBandCatMLte31
        {
            get { return this.CatMContent.HasFlag(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte31); }
            set { SetCatMContentFlag(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte31, value); }
        }

        public bool CommunicationBandCatMLte66
        {
            get { return this.CatMContent.HasFlag(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte66); }
            set { SetCatMContentFlag(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte66, value); }
        }

        public bool CommunicationBandCatMLte72
        {
            get { return this.CatMContent.HasFlag(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte72); }
            set { SetCatMContentFlag(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte72, value); }
        }

        public bool CommunicationBandCatMLte73
        {
            get { return this.CatMContent.HasFlag(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte73); }
            set { SetCatMContentFlag(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte73, value); }
        }

        public bool CommunicationBandCatMLte85
        {
            get { return this.CatMContent.HasFlag(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte85); }
            set { SetCatMContentFlag(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte85, value); }
        }

        public bool CommunicationBandNBIoTLte01
        {
            get { return this.NBIoTContent.HasFlag(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte01); }
            set { SetNBIoTContentFlag(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte01, value); }
        }

        public bool CommunicationBandNBIoTLte02
        {
            get { return this.NBIoTContent.HasFlag(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte02); }
            set { SetNBIoTContentFlag(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte02, value); }
        }

        public bool CommunicationBandNBIoTLte03
        {
            get { return this.NBIoTContent.HasFlag(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte03); }
            set { SetNBIoTContentFlag(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte03, value); }
        }

        public bool CommunicationBandNBIoTLte04
        {
            get { return this.NBIoTContent.HasFlag(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte04); }
            set { SetNBIoTContentFlag(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte04, value); }
        }

        public bool CommunicationBandNBIoTLte05
        {
            get { return this.NBIoTContent.HasFlag(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte05); }
            set { SetNBIoTContentFlag(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte05, value); }
        }

        public bool CommunicationBandNBIoTLte08
        {
            get { return this.NBIoTContent.HasFlag(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte08); }
            set { SetNBIoTContentFlag(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte08, value); }
        }

        public bool CommunicationBandNBIoTLte12
        {
            get { return this.NBIoTContent.HasFlag(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte12); }
            set { SetNBIoTContentFlag(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte12, value); }
        }

        public bool CommunicationBandNBIoTLte13
        {
            get { return this.NBIoTContent.HasFlag(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte13); }
            set { SetNBIoTContentFlag(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte13, value); }
        }

        public bool CommunicationBandNBIoTLte18
        {
            get { return this.NBIoTContent.HasFlag(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte18); }
            set { SetNBIoTContentFlag(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte18, value); }
        }

        public bool CommunicationBandNBIoTLte19
        {
            get { return this.NBIoTContent.HasFlag(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte19); }
            set { SetNBIoTContentFlag(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte19, value); }
        }

        public bool CommunicationBandNBIoTLte20
        {
            get { return this.NBIoTContent.HasFlag(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte20); }
            set { SetNBIoTContentFlag(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte20, value); }
        }

        public bool CommunicationBandNBIoTLte25
        {
            get { return this.NBIoTContent.HasFlag(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte25); }
            set { SetNBIoTContentFlag(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte25, value); }
        }

        public bool CommunicationBandNBIoTLte28
        {
            get { return this.NBIoTContent.HasFlag(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte28); }
            set { SetNBIoTContentFlag(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte28, value); }
        }

        public bool CommunicationBandNBIoTLte31
        {
            get { return this.NBIoTContent.HasFlag(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte31); }
            set { SetNBIoTContentFlag(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte31, value); }
        }

        public bool CommunicationBandNBIoTLte66
        {
            get { return this.NBIoTContent.HasFlag(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte66); }
            set { SetNBIoTContentFlag(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte66, value); }
        }

        public bool CommunicationBandNBIoTLte71
        {
            get { return this.NBIoTContent.HasFlag(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte71); }
            set { SetNBIoTContentFlag(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte71, value); }
        }

        public bool CommunicationBandNBIoTLte72
        {
            get { return this.NBIoTContent.HasFlag(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte72); }
            set { SetNBIoTContentFlag(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte72, value); }
        }

        public bool CommunicationBandNBIoTLte73
        {
            get { return this.NBIoTContent.HasFlag(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte73); }
            set { SetNBIoTContentFlag(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte73, value); }
        }

        public bool CommunicationBandNBIoTLte85
        {
            get { return this.NBIoTContent.HasFlag(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte85); }
            set { SetNBIoTContentFlag(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte85, value); }
        }

        private void ConvertHexStringToBinString(string catmHex, string nbiotBin)
        {
            CatMBinString = catmHex.Substring(2, catmHex.Length - 2).HexStringtoBinaryString();
            NBIoTBinString = nbiotBin.Substring(2, nbiotBin.Length - 2).HexStringtoBinaryString();
        }

        private void MakeInternalCommunicationBandsConfigurationFlags()
        {
            DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags catmValue;
            int strLength = CatMBinString.Length;
            for (int i = strLength - 1; i >= 0; i--)
            {
                if (CatMBinString[i] == '1')
                {
                    DictDLMSCatMCommunicationBandConfigurationList.TryGetValue(strLength - i, out catmValue);
                    SetCatMContentFlag(catmValue, true);
                }
            }

            DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags nbiotValue;
            strLength = NBIoTBinString.Length;
            for (int i = strLength - 1; i >= 0; i--)
            {
                if (NBIoTBinString[i] == '1')
                {
                    DictDLMSNBIoTCommunicationBandConfigurationList.TryGetValue(strLength - i, out nbiotValue);
                    SetNBIoTContentFlag(nbiotValue, true);
                }
            }
        }

        private void SetCatMContentFlag(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags flag, bool unsetOrSet)
        {
            if (unsetOrSet)
                this.CatMContent |= flag;
            else
                this.CatMContent &= ~flag;
        }

        private void SetNBIoTContentFlag(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags flag, bool unsetOrSet)
        {
            if (unsetOrSet)
                this.NBIoTContent |= flag;
            else
                this.NBIoTContent &= ~flag;
        }

        public void MakeLargeHexStringCommunicationBandsConfigurationForWriting()
        {
            ReverseDictDLMSCatMCommunicationBandConfigurationList = GetDLMSCatMCommunicationBandConfigurationReverseDict();
            ReverseDictDLMSNBIoTCommunicationBandConfigurationList = GetDLMSNBIoTCommunicationBandConfigurationReverseDict();

            StringBuilder catmBinLargeString = new StringBuilder();

            for (int i = 0; i < 88; i++) { catmBinLargeString.Append("0"); }

            StringBuilder nbiotBinLargeString = new StringBuilder();

            for (int i = 0; i < 88; i++) { nbiotBinLargeString.Append("0"); }

            int Key;

            foreach (Enum value in Enum.GetValues(CatMContent.GetType()))
            {
                if (CatMContent.HasFlag(value))
                {
                    ReverseDictDLMSCatMCommunicationBandConfigurationList.TryGetValue((DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags)value, out Key);
                    catmBinLargeString[catmBinLargeString.Length - Key] = '1';
                }
            }

            foreach (Enum value in Enum.GetValues(NBIoTContent.GetType()))
            {
                if (NBIoTContent.HasFlag(value))
                {
                    ReverseDictDLMSNBIoTCommunicationBandConfigurationList.TryGetValue((DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags)value, out Key);
                    nbiotBinLargeString[nbiotBinLargeString.Length - Key] = '1';
                }
            }

            CatMHexString = $"0x{catmBinLargeString.ToString().BinaryStringtoHexString()}";
            NBIoTHexString = $"0x{nbiotBinLargeString.ToString().BinaryStringtoHexString()}";
        }

        private Dictionary<int, DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags> GetDLMSCatMCommunicationBandConfigurationDict()
        {
            Dictionary<int, DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags> dictDLMSCatMCommunicationBandConfigurationList =
                new Dictionary<int, DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags>();

            dictDLMSCatMCommunicationBandConfigurationList.Add(1, DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte01);
            dictDLMSCatMCommunicationBandConfigurationList.Add(2, DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte02);
            dictDLMSCatMCommunicationBandConfigurationList.Add(3, DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte03);
            dictDLMSCatMCommunicationBandConfigurationList.Add(4, DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte04);
            dictDLMSCatMCommunicationBandConfigurationList.Add(5, DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte05);
            dictDLMSCatMCommunicationBandConfigurationList.Add(8, DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte08);
            dictDLMSCatMCommunicationBandConfigurationList.Add(12, DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte12);
            dictDLMSCatMCommunicationBandConfigurationList.Add(13, DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte13);
            dictDLMSCatMCommunicationBandConfigurationList.Add(18, DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte18);
            dictDLMSCatMCommunicationBandConfigurationList.Add(19, DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte19);
            dictDLMSCatMCommunicationBandConfigurationList.Add(20, DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte20);
            dictDLMSCatMCommunicationBandConfigurationList.Add(25, DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte25);
            dictDLMSCatMCommunicationBandConfigurationList.Add(26, DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte26);
            dictDLMSCatMCommunicationBandConfigurationList.Add(27, DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte27);
            dictDLMSCatMCommunicationBandConfigurationList.Add(28, DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte28);
            dictDLMSCatMCommunicationBandConfigurationList.Add(31, DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte31);
            dictDLMSCatMCommunicationBandConfigurationList.Add(66, DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte66);
            dictDLMSCatMCommunicationBandConfigurationList.Add(72, DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte72);
            dictDLMSCatMCommunicationBandConfigurationList.Add(73, DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte73);
            dictDLMSCatMCommunicationBandConfigurationList.Add(85, DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte85);

            return dictDLMSCatMCommunicationBandConfigurationList;
        }

        private Dictionary<int, DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags> GetDLMSNBIoTCommunicationBandConfigurationDict()
        {
            Dictionary<int, DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags> dictDLMSNBIoTCommunicationBandConfigurationList =
                new Dictionary<int, DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags>();

            dictDLMSNBIoTCommunicationBandConfigurationList.Add(1, DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte01);
            dictDLMSNBIoTCommunicationBandConfigurationList.Add(2, DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte02);
            dictDLMSNBIoTCommunicationBandConfigurationList.Add(3, DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte03);
            dictDLMSNBIoTCommunicationBandConfigurationList.Add(4, DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte04);
            dictDLMSNBIoTCommunicationBandConfigurationList.Add(5, DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte05);
            dictDLMSNBIoTCommunicationBandConfigurationList.Add(8, DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte08);
            dictDLMSNBIoTCommunicationBandConfigurationList.Add(12, DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte12);
            dictDLMSNBIoTCommunicationBandConfigurationList.Add(13, DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte13);
            dictDLMSNBIoTCommunicationBandConfigurationList.Add(18, DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte18);
            dictDLMSNBIoTCommunicationBandConfigurationList.Add(19, DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte19);
            dictDLMSNBIoTCommunicationBandConfigurationList.Add(20, DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte20);
            dictDLMSNBIoTCommunicationBandConfigurationList.Add(25, DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte25);
            dictDLMSNBIoTCommunicationBandConfigurationList.Add(28, DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte28);
            dictDLMSNBIoTCommunicationBandConfigurationList.Add(31, DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte31);
            dictDLMSNBIoTCommunicationBandConfigurationList.Add(66, DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte66);
            dictDLMSNBIoTCommunicationBandConfigurationList.Add(71, DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte71);
            dictDLMSNBIoTCommunicationBandConfigurationList.Add(72, DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte72);
            dictDLMSNBIoTCommunicationBandConfigurationList.Add(73, DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte73);
            dictDLMSNBIoTCommunicationBandConfigurationList.Add(85, DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte85);

            return dictDLMSNBIoTCommunicationBandConfigurationList;
        }

        private Dictionary<DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags, int> GetDLMSCatMCommunicationBandConfigurationReverseDict()
        {
            Dictionary<DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags, int> reverseDictDLMSCatMCommunicationBandConfigurationList =
                new Dictionary<DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags, int>();

            reverseDictDLMSCatMCommunicationBandConfigurationList.Add(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte01, 1);
            reverseDictDLMSCatMCommunicationBandConfigurationList.Add(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte02, 2);
            reverseDictDLMSCatMCommunicationBandConfigurationList.Add(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte03, 3);
            reverseDictDLMSCatMCommunicationBandConfigurationList.Add(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte04, 4);
            reverseDictDLMSCatMCommunicationBandConfigurationList.Add(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte05, 5);
            reverseDictDLMSCatMCommunicationBandConfigurationList.Add(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte08, 8);
            reverseDictDLMSCatMCommunicationBandConfigurationList.Add(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte12, 12);
            reverseDictDLMSCatMCommunicationBandConfigurationList.Add(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte13, 13);
            reverseDictDLMSCatMCommunicationBandConfigurationList.Add(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte18, 18);
            reverseDictDLMSCatMCommunicationBandConfigurationList.Add(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte19, 19);
            reverseDictDLMSCatMCommunicationBandConfigurationList.Add(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte20, 20);
            reverseDictDLMSCatMCommunicationBandConfigurationList.Add(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte25, 25);
            reverseDictDLMSCatMCommunicationBandConfigurationList.Add(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte26, 26);
            reverseDictDLMSCatMCommunicationBandConfigurationList.Add(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte27, 27);
            reverseDictDLMSCatMCommunicationBandConfigurationList.Add(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte28, 28);
            reverseDictDLMSCatMCommunicationBandConfigurationList.Add(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte31, 31);
            reverseDictDLMSCatMCommunicationBandConfigurationList.Add(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte66, 66);
            reverseDictDLMSCatMCommunicationBandConfigurationList.Add(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte72, 72);
            reverseDictDLMSCatMCommunicationBandConfigurationList.Add(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte73, 73);
            reverseDictDLMSCatMCommunicationBandConfigurationList.Add(DLMSCatMCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandCatMLte85, 85);

            return reverseDictDLMSCatMCommunicationBandConfigurationList;
        }

        private Dictionary<DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags, int> GetDLMSNBIoTCommunicationBandConfigurationReverseDict()
        {
            Dictionary<DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags, int> reverseDictDLMSNBIoTCommunicationBandConfigurationList =
                new Dictionary<DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags, int>();

            reverseDictDLMSNBIoTCommunicationBandConfigurationList.Add(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte01, 1);
            reverseDictDLMSNBIoTCommunicationBandConfigurationList.Add(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte02, 2);
            reverseDictDLMSNBIoTCommunicationBandConfigurationList.Add(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte03, 3);
            reverseDictDLMSNBIoTCommunicationBandConfigurationList.Add(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte04, 4);
            reverseDictDLMSNBIoTCommunicationBandConfigurationList.Add(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte05, 5);
            reverseDictDLMSNBIoTCommunicationBandConfigurationList.Add(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte08, 8);
            reverseDictDLMSNBIoTCommunicationBandConfigurationList.Add(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte12, 12);
            reverseDictDLMSNBIoTCommunicationBandConfigurationList.Add(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte13, 13);
            reverseDictDLMSNBIoTCommunicationBandConfigurationList.Add(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte18, 18);
            reverseDictDLMSNBIoTCommunicationBandConfigurationList.Add(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte19, 19);
            reverseDictDLMSNBIoTCommunicationBandConfigurationList.Add(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte20, 20);
            reverseDictDLMSNBIoTCommunicationBandConfigurationList.Add(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte25, 25);
            reverseDictDLMSNBIoTCommunicationBandConfigurationList.Add(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte28, 28);
            reverseDictDLMSNBIoTCommunicationBandConfigurationList.Add(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte31, 31);
            reverseDictDLMSNBIoTCommunicationBandConfigurationList.Add(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte66, 66);
            reverseDictDLMSNBIoTCommunicationBandConfigurationList.Add(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte71, 71);
            reverseDictDLMSNBIoTCommunicationBandConfigurationList.Add(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte72, 72);
            reverseDictDLMSNBIoTCommunicationBandConfigurationList.Add(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte73, 73);
            reverseDictDLMSNBIoTCommunicationBandConfigurationList.Add(DLMSNBIoTCommunicationBandToUseForSSMIcon250LteFlags.CommunicationBandNBIoTLte85, 85);

            return reverseDictDLMSNBIoTCommunicationBandConfigurationList;
        }
    }
}
