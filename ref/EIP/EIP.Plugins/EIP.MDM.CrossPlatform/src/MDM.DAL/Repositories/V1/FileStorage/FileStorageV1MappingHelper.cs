using System;
using System.Collections.Generic;
using System.IO;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.App;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.UserFiles;
using Terranova.WebApi.IO;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.FileStorage
{
    public static class FileStorageV1MappingHelper
    {
        public static readonly Version TemplatesVersion = new Version(1, 0, 0, 67);
        private const string TemplatesVersionFileName = "TemplatesVersion.txt";

        public static string EnsureTemplatesVersionFile(string templatesPath)
        {
            string versionPathFileName = Path.Combine(templatesPath, TemplatesVersionFileName);

            if (!File.Exists(versionPathFileName))
            {
                File.WriteAllText(versionPathFileName, "0.0.0.0");
            }

            return versionPathFileName;
        }

        public static UserFileV1 MapFileV1(string id, TrnWebApiFile file, ITrnContext context)
        {
            return new UserFileV1()
            {
                Id = id,
                Name = file.Name,
                Kind = file.Kind,
                ContentStream = file.ContentStream
            };
        }

        public static Dictionary<string, string> FileTemplateAndGuideMap()
        {
            Dictionary<string, string> templateMap = new()
            {
                { $"{MdmConstants.SecurityKeysTemplateCode}{TrnSeparators.ClassPropertyPathSeparator}{MdmConstants.TemplateCode}{TrnSeparators.ClassPropertyPathSeparator}{TrnWebApiFileKind.Csv}{TrnSeparators.ClassPropertyPathSeparator}{TrnLanguage.IT}", "SecurityKeys_Template_Csv_IT.csv" },
                { $"{MdmConstants.SecurityKeysTemplateCode}{TrnSeparators.ClassPropertyPathSeparator}{MdmConstants.TemplateCode}{TrnSeparators.ClassPropertyPathSeparator}{TrnWebApiFileKind.Csv}{TrnSeparators.ClassPropertyPathSeparator}{TrnLanguage.EN}", "SecurityKeys_Template_Csv_EN.csv" },
                { $"{MdmConstants.SecurityKeysTemplateCode}{TrnSeparators.ClassPropertyPathSeparator}{MdmConstants.TemplateCode}{TrnSeparators.ClassPropertyPathSeparator}{TrnWebApiFileKind.Excel}{TrnSeparators.ClassPropertyPathSeparator}{TrnLanguage.IT}", "SecurityKeys_Template_Excel_IT.xlsx" },
                { $"{MdmConstants.SecurityKeysTemplateCode}{TrnSeparators.ClassPropertyPathSeparator}{MdmConstants.TemplateCode}{TrnSeparators.ClassPropertyPathSeparator}{TrnWebApiFileKind.Excel}{TrnSeparators.ClassPropertyPathSeparator}{TrnLanguage.EN}", "SecurityKeys_Template_Excel_EN.xlsx" },
                { $"{MdmConstants.SecurityKeysTemplateCode}{TrnSeparators.ClassPropertyPathSeparator}{MdmConstants.GuideCode}{TrnSeparators.ClassPropertyPathSeparator}{TrnLanguage.IT}", "SecurityKeys_Guide_IT.pdf" },
                { $"{MdmConstants.SecurityKeysTemplateCode}{TrnSeparators.ClassPropertyPathSeparator}{MdmConstants.GuideCode}{TrnSeparators.ClassPropertyPathSeparator}{TrnLanguage.EN}", "SecurityKeys_Guide_EN.pdf" },
                { $"{MdmConstants.AlarmsTemplateCode}{TrnSeparators.ClassPropertyPathSeparator}{MdmConstants.GuideCode}{TrnSeparators.ClassPropertyPathSeparator}{TrnLanguage.IT}", "Alarms_Guide_IT.pdf" },
                { $"{MdmConstants.AlarmsTemplateCode}{TrnSeparators.ClassPropertyPathSeparator}{MdmConstants.GuideCode}{TrnSeparators.ClassPropertyPathSeparator}{TrnLanguage.EN}", "Alarms_Guide_EN.pdf" },
                { $"{MdmConstants.AlarmsConfigurationTemplateCode}{TrnSeparators.ClassPropertyPathSeparator}{MdmConstants.GuideCode}{TrnSeparators.ClassPropertyPathSeparator}{TrnLanguage.IT}", "AlarmsConfiguration_Guide_IT.pdf" },
                { $"{MdmConstants.AlarmsConfigurationTemplateCode}{TrnSeparators.ClassPropertyPathSeparator}{MdmConstants.GuideCode}{TrnSeparators.ClassPropertyPathSeparator}{TrnLanguage.EN}", "AlarmsConfiguration_Guide_EN.pdf" },
                { $"{MdmConstants.MassiveWorkForceDataReadingCode}{TrnSeparators.ClassPropertyPathSeparator}{MdmConstants.TemplateCode}{TrnSeparators.ClassPropertyPathSeparator}{TrnWebApiFileKind.Excel}{TrnSeparators.ClassPropertyPathSeparator}{TrnLanguage.IT}", "MassiveWorkForceDataReading_Template_Excel_IT.xlsx" },
                { $"{MdmConstants.MassiveWorkForceDataReadingCode}{TrnSeparators.ClassPropertyPathSeparator}{MdmConstants.TemplateCode}{TrnSeparators.ClassPropertyPathSeparator}{TrnWebApiFileKind.Excel}{TrnSeparators.ClassPropertyPathSeparator}{TrnLanguage.EN}", "MassiveWorkForceDataReading_Template_Excel_EN.xlsx" },
                { $"{MdmConstants.MassiveWorkForceOrder}{TrnSeparators.ClassPropertyPathSeparator}{MdmConstants.TemplateCode}{TrnSeparators.ClassPropertyPathSeparator}{TrnWebApiFileKind.Excel}{TrnSeparators.ClassPropertyPathSeparator}{TrnLanguage.IT}", "MassiveWorkForceOrder_Template_Excel_IT.xlsx" },
                { $"{MdmConstants.MassiveWorkForceOrder}{TrnSeparators.ClassPropertyPathSeparator}{MdmConstants.TemplateCode}{TrnSeparators.ClassPropertyPathSeparator}{TrnWebApiFileKind.Excel}{TrnSeparators.ClassPropertyPathSeparator}{TrnLanguage.EN}", "MassiveWorkForceOrder_Template_Excel_EN.xlsx" }
            };

            return templateMap;
        }
    }
}