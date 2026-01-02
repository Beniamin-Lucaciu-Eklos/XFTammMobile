using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Resources;
using Terranova.CrossPlatform.Core.Abstractions;

namespace ResourceChecker
{
    class Program
    {
        public const string resxPath = "C:\\Dev\\TranslationTier\\TAMM.TranslationTier\\TAMM.TranslationTier\\";

        static void Main(string[] args)
        {
            var version = Assembly.GetExecutingAssembly().GetName().Version;

            ResourceCheckerApplication.Current.Logger.WriteInfo($"ResourceChecker (version: {version}): START");

            List<CultureInfo> cultures = new List<CultureInfo>()
            {
                CultureInfo.InvariantCulture,
                new CultureInfo("it-IT"),
                new CultureInfo("zh-CN"),
                new CultureInfo("pl-PL")
            };

            CheckForMismatch("Messages", cultures);
            CheckForMismatch("Menu", cultures);
            CheckForMismatch("FilterMessages", cultures);
            CheckForMismatch("Enumerations", cultures);

            CheckForEnumsMissing(cultures);

            Console.ReadLine();

            ResourceCheckerApplication.Current.Logger.WriteInfo($"ResourceChecker (version: {version}): END");
        }

        private static void CheckForMismatch(string resx, List<CultureInfo> cultures)
        {
            ResourceCheckerApplication.Current.Logger.WriteInfo($"Checking for Mismatch among Cultures for {resx}: START");

            try
            {
                List<ResourceInfo> resourceInfos = new List<ResourceInfo>();

                List<string> resxPaths = new List<string>();

                foreach (CultureInfo culture in cultures)
                {
                    resourceInfos.Add(new ResourceInfo()
                    {
                        Culture = culture,
                        ResxPath = $"{resxPath}{resx}{(string.IsNullOrEmpty(culture.Name) ? "" : ".")}{culture.Name}.resx",
                        MissingItems = new Dictionary<string, string>(),
                        CurrentItems =
                                new ResXResourceReader($"{resxPath}{resx}{(string.IsNullOrEmpty(culture.Name) ? "" : ".")}{culture.Name}.resx")
                                .Cast<DictionaryEntry>()
                                .ToDictionary(d => d.Key.ToString(), d => d.Value.ToString())
                    });
                }

                foreach (ResourceInfo ri in resourceInfos)
                    ResourceCheckerApplication.Current.Logger.WriteDebug($"{resx}: {ri.Culture.Name}: found {ri.CurrentItems?.Count} resources");

                ResourceInfo referenceResourceInfo = resourceInfos.Where(x => x.Culture == CultureInfo.InvariantCulture).FirstOrDefault();
                resourceInfos.Remove(referenceResourceInfo);

                foreach (KeyValuePair<string, string> item in referenceResourceInfo.CurrentItems)
                {
                    resourceInfos.ForEach(r =>
                    {
                        if (r.CurrentItems.ContainsKey(item.Key) == false)
                        {
                            ResourceCheckerApplication.Current.Logger.WriteInfo($"{resx}: added mismatch for {r.Culture.Name}: [{item.Key}, {item.Value}]");
                            r.MissingItems.Add(item.Key, item.Value);
                        }
                    });
                }

                resourceInfos.ForEach(r =>
                {
                    if (r.MissingItems != null && r.MissingItems.Count > 0)
                    {
                        UpdateResourceFile(new Hashtable(r.MissingItems), r.ResxPath);
                    }
                    else
                    {
                        ResourceCheckerApplication.Current.Logger.WriteInfo($"{resx}: NO mismatch found for {r.Culture.Name}! :-)");
                    }
                });
            }
            catch (Exception ex)
            {
                ResourceCheckerApplication.Current.Logger.WriteError(ex, "Error while checking for mismatch");
            }

            ResourceCheckerApplication.Current.Logger.WriteInfo($"Checking for Mismatch among Cultures for {resx}: END");
        }

        private static void CheckForEnumsMissing(List<CultureInfo> cultures)
        {
            ResourceCheckerApplication.Current.Logger.WriteInfo("Checking for Missing Enumerations: START");

            try
            {
                List<ResourceInfo> resourceInfos = new List<ResourceInfo>();

                List<string> resxPaths = new List<string>();

                foreach (CultureInfo culture in cultures)
                {
                    resourceInfos.Add(new ResourceInfo()
                    {
                        Culture = culture,
                        ResxPath = $"{resxPath}Enumerations{(string.IsNullOrEmpty(culture.Name) ? "" : ".")}{culture.Name}.resx",
                        MissingItems = new Dictionary<string, string>(),
                        CurrentItems =
                                new ResXResourceReader($"{resxPath}Enumerations{(string.IsNullOrEmpty(culture.Name) ? "" : ".")}{culture.Name}.resx")
                                .Cast<DictionaryEntry>()
                                .ToDictionary(d => d.Key.ToString(), d => d.Value.ToString())
                    });
                }

                foreach (ResourceInfo ri in resourceInfos)
                    ResourceCheckerApplication.Current.Logger.WriteDebug($"Enumerations: {ri.Culture.Name}: found {ri.CurrentItems?.Count} resources");

                Dictionary<string, string> enumItems = new Dictionary<string, string>();

                List<Type> assemblyTypes = new List<Type>()
                {
                    typeof(Terranova.CrossPlatform.Core.Abstractions.IAssemblyMarker),
                    typeof(Terranova.CrossPlatform.Core.Data.IAssemblyMarker),
                    typeof(Terranova.CrossPlatform.Core.IAssemblyMarker),
                    typeof(Terranova.WebApi.IAssemblyMarker),
                    typeof(Terranova.EIP.Plugin.MDM.Integration.Common.Abstractions.IAssemblyMarker),
                    typeof(Terranova.EIP.Plugin.MDM.Integration.Erp.Abstractions.IAssemblyMarker),
                    typeof(Terranova.EIP.Plugin.MDM.Integration.TammMobile.Abstractions.IAssemblyMarker),
                    typeof(Terranova.EIP.Plugin.MDM.Abstractions.IAssemblyMarker)
                };
                List<Assembly> assemblies = assemblyTypes.ToList().Select(c => c.Assembly).Distinct().ToList();

                // retrieve enums, only those with TrnNgt decorator
                List<Type> enumTypes = new List<Type>();
                foreach (Assembly assembly in assemblies)
                    enumTypes.AddRange(assembly.ExportedTypes.Where(e => e.IsEnum == true && e.GetCustomAttribute(typeof(TrnDtoMarkerAttribute), false) != null));

                foreach (Type enumType in enumTypes)
                {
                    List<string> valuesForType = new List<string>();
                    valuesForType.AddRange(Enum.GetNames(enumType));
                    valuesForType.ForEach(val =>
                    {
                        enumItems.Add(enumType.Name + "_" + val, val);
                    });
                }

                foreach (KeyValuePair<string, string> enumItem in enumItems)
                {
                    resourceInfos.ForEach(r =>
                    {
                        if (r.CurrentItems.ContainsKey(enumItem.Key) == false)
                        {
                            ResourceCheckerApplication.Current.Logger.WriteInfo($"Enumerations: added missing for {r.Culture.Name}: [{enumItem.Key}, {enumItem.Value}]");
                            r.MissingItems.Add(enumItem.Key, enumItem.Value);
                        }
                    });
                }

                resourceInfos.ForEach(r =>
                {
                    if (r.MissingItems != null && r.MissingItems.Count > 0)
                    {
                        UpdateResourceFile(new Hashtable(r.MissingItems), r.ResxPath);
                    }
                    else
                    {
                        ResourceCheckerApplication.Current.Logger.WriteInfo($"Enumerations: NO missing items for {r.Culture.Name}! :-)");
                    }
                });
            }
            catch (Exception ex)
            {
                ResourceCheckerApplication.Current.Logger.WriteError(ex, "Error while checking for mismatch");
            }

            ResourceCheckerApplication.Current.Logger.WriteInfo("Checking for Missing Enumerations: END");
        }

        private static void UpdateResourceFile(Hashtable data, string path)
        {
            Hashtable resourceEntries = new Hashtable();

            //Get existing resources
            ResXResourceReader reader = new ResXResourceReader(path);
            if (reader != null)
            {
                IDictionaryEnumerator id = reader.GetEnumerator();
                foreach (DictionaryEntry d in reader)
                {
                    if (d.Value == null)
                        resourceEntries.Add(d.Key.ToString(), "");
                    else
                        resourceEntries.Add(d.Key.ToString(), d.Value.ToString());
                }
                reader.Close();
            }

            //Modify resources here...
            foreach (string key in data.Keys)
            {
                if (!resourceEntries.ContainsKey(key))
                {
                    string value = data[key].ToString();

                    if (value == null)
                        value = "";

                    resourceEntries.Add(key, value);
                }
            }

            //Write the combined resource file
            ResXResourceWriter resourceWriter = new ResXResourceWriter(path);

            foreach (string key in resourceEntries.Keys)
            {
                resourceWriter.AddResource(key, resourceEntries[key]);
            }

            resourceWriter.Generate();
            resourceWriter.Close();
        }
    }
}
