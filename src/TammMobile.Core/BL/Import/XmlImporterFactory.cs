using System;
using TammMobile.Core.Activities;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Core.BL.Import
{
    public static class XmlImporterFactory
    {
        //internal static WorkOrderXmlImporter CreateWorkOrderXmlImporter(string idn, string kop, string xmlPathFileName, string xsdsPath,
        //                                                                DeviceActivityCodes cauForImportedParameters)
        //{
        //    try
        //    {
        //        string version = XmlImporter.GetRETIAMMVersion(xmlPathFileName);

        //        switch (version)
        //        {
        //            case "1.0":
        //                return new WorkOrdersXmlImporterV1(idn, kop, xmlPathFileName, xsdsPath, cauForImportedParameters);

        //            default:
        //                throw new ImportVersionException(xmlPathFileName, version);
        //        }
        //    }
        //    catch (ImportException ex)
        //    {
        //        TULogger.WriteError(ex);
        //        throw;
        //    }
        //    catch (DirectoryNotFoundException ex)
        //    {
        //        TULogger.WriteError(ex);
        //        throw new ImportContentException(xmlPathFileName, ex);
        //    }
        //    catch (Exception ex)
        //    {
        //        TULogger.WriteError(ex);
        //        throw new ImportContentException(xmlPathFileName, ex);
        //    }
        //}

        //public static DeviceSecurityKeysXmlImporter CreateDeviceSecurityKeysXmlImporter(string xmlPathFileName)
        //{
        //    try
        //    {
        //        string version = XmlImporter.GetRETIAMMVersion(xmlPathFileName);

        //        switch (version)
        //        {
        //            case "1":
        //                return new DeviceSecurityKeysXmlImporterV1(xmlPathFileName);

        //            case "2":
        //                return new DeviceSecurityKeysXmlImporterV2(xmlPathFileName);

        //            default:
        //                throw new ImportVersionException(xmlPathFileName, version);
        //        }
        //    }
        //    catch (ImportException ex)
        //    {
        //        TULogger.WriteError(ex);
        //        throw;
        //    }
        //    catch (Exception ex)
        //    {
        //        TULogger.WriteError(ex);
        //        throw new ImportContentException(xmlPathFileName, ex);
        //    }
        //}

        //public static PreProtectedXmlImporter CreatePreProtectedXmlImporter(string xmlPathFileName)
        //{
        //    try
        //    {
        //        return new PreProtectedXmlImporter(xmlPathFileName);
        //    }
        //    catch (ImportException ex)
        //    {
        //        TULogger.WriteError(ex);
        //        throw;
        //    }
        //    catch (Exception ex)
        //    {
        //        TULogger.WriteError(ex);
        //        throw new ImportContentException(xmlPathFileName, ex);
        //    }
        //}
    }
}
