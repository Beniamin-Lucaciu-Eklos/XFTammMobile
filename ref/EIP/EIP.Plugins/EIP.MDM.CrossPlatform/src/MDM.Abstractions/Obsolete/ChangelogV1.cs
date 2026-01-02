//using System;
//
//using Terranova.CrossPlatform.Core.Abstractions;

//namespace Terranova.EIP.Plugin.MDM.Abstractions.V1
//{
//    [TrnNgt]
//    public class ChangelogV1
//    {
//        public ApplicationName Application { get; set; }
//        public string Version { get; set; }
//        public DateTime DateVersion { get; set; }
//        public Language Lng { get; set; }
//        public DateTime DateRelease { get; set; }
//        public string Note { get; set; }
//        public string ControlModule { get; set; }

//        public override string ToString()
//        {
//            try
//            {
//                return $"Version: {Version} - DateRelease: {DateVersion.ToString("dd/mm/yyyy")} - Language: {Lng} - Note: {Note} - ControlModule: {ControlModule}";
//            }
//            catch(Exception)
//            {
//                return $"Version: {Version} - DateRelease: {DateVersion} - Language: {Lng} - Note: {Note} - ControlModule: {ControlModule}";
//            }
//        }
//    }
//}