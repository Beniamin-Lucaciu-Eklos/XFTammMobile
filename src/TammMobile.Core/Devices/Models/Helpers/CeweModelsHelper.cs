//using Terranova.CrossPlatform.Core.Abstractions;
//using TammMobile.Core.Devices;

//namespace TammMobile.Core.Devices.Models.Helpers
//{
//    public static class CeweModelsHelper
//    {
//        public static IDeviceModel TryApplyVersioning(IDeviceIdentity device)
//        {
//            IDeviceModel newVersionedModel = null;

//            var baseModel = device.Model;

//            if (baseModel.Kind == DeviceModelKind.CewePrometer)
//            {
//                var isCewePrometerV1 = IsCewePrometerV1(baseModel.MinorVersion, baseModel.MajorVersion);
//                if (isCewePrometerV1)
//                    newVersionedModel = new CewePrometerV1DeviceModel();
//                else
//                    newVersionedModel = new CewePrometerV2AndLatestDeviceModel();
//            }

//            return newVersionedModel;
//        }

//        private static bool IsCewePrometerV1(string minorVersion, string majorVersion)
//        {
//            int? firmwareVersionMinor = minorVersion.TryParseAsInt();
//            int? firmwareVersionMajor = majorVersion.TryParseAsInt();
//            bool isCewePrometerV1 = (firmwareVersionMajor <= 1 || (firmwareVersionMajor == 2 && firmwareVersionMinor == 0));
//            return isCewePrometerV1;
//        }
//    }
//}
