using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Resources;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using YamlDotNet.Serialization;
using System.Collections;
using Terranova.WebApi.Extensions;

namespace TypeScriptGenerator
{
    internal class YamlConverter
    {
        string[] languages = new string[] {"ar-LY", "de-DE", "el-GR", "es-ES", "fr-FR", "hu-HU", "it-IT", "lt-LT", "", "ru-RU"
                , "sr-Cyrl-RS", "th-TH", "uk-UA", "zh-CN" };
        string[] nameResources = new string[] { "calendar", "dateinput", "datepicker", "grid", "numerictextbox", "slider", "switch", "timepicker", "upload" };
        string absolutePathYml = @"C:\Dev\RetiMDMNew\node_modules\@progress\kendo-angular-messages\messages\";
        string absolutePathResx = @"C:\Dev\TranslationTier\TAMM.TranslationTier\TAMM.TranslationTier\";
        IDeserializer deserializer = new DeserializerBuilder().Build();
        public void ReadJaml(string absolutePath)
        {
            if (!string.IsNullOrWhiteSpace(absolutePath)) {
                
                absolutePathResx = absolutePath + @"\TelerikTranslationTier\";
                System.IO.Directory.CreateDirectory(absolutePathResx);
            }
            



            languages.ToList().ForEach(
               language =>
               {
                   Dictionary<string, string> resources = new Dictionary<string, string>();
                   foreach (var file in nameResources)
                   {
                       foreach (var res in GetArrayByFileYML(language, file)) { resources.Add(res.Key, res.Value); };
                   }

                   Dictionary<string,string> existingResources = new Dictionary<string, string>();
                   string pathresx = $"{absolutePathResx}GridMessages{ (language.IsNullOrEmpty() ? "" : "." + language) }.resx";
                   if (System.IO.File.Exists(pathresx))
                   {
                       ResXResourceReader reader = new ResXResourceReader(pathresx);
                       foreach (DictionaryEntry d in reader)
                       {
                           existingResources.Add(d.Key.ToString(), d.Value.ToString());
                       }
                   }
                   IResourceWriter writer = new ResXResourceWriter(pathresx);
                   foreach (KeyValuePair<string, string> item in resources)
                   {

                       if (!existingResources.ContainsKey(item.Key))
                       {
                           writer.AddResource(item.Key, item.Value);
                       }
                       else
                       {
                           writer.AddResource(item.Key, existingResources[item.Key]);
                       }
                   }
                   writer.Generate();
                   writer.Close();
               });
        }
        private Dictionary<string, string> GetArrayByFileYML(string language, string file)
        {
            string pathToProcess = $"{absolutePathYml}/{file}/{file}.{language}.yml";
            if (!System.IO.File.Exists(pathToProcess))
            {
                pathToProcess = $"{absolutePathYml}/{file}/{file}.{language.Split('-')[0]}.yml";
                if (!System.IO.File.Exists(pathToProcess))
                {
                    pathToProcess = $"{absolutePathYml}/{file}/{file}.en-GB.yml";
                }
            }
            var yamlObject = deserializer.Deserialize(new System.IO.StreamReader(pathToProcess));
            var serializer = new SerializerBuilder().JsonCompatible().Build();
            var json = serializer.Serialize(yamlObject);

            JavaScriptSerializer json_serializer = new JavaScriptSerializer();
            Dictionary<string, object> routes_list = (Dictionary<string, object>)json_serializer.DeserializeObject(json);
            string node1 = "";
            string node2 = "";
            Dictionary<string, string> primitiveResx = new Dictionary<string, string>();
            foreach (KeyValuePair<string, Object> item1 in routes_list)
            {
                node1 = item1.Key;
                foreach (KeyValuePair<string, Object> item2 in (item1.Value as Dictionary<string, object>))
                {
                    node2 = item2.Key;
                    foreach (KeyValuePair<string, Object> element in (item2.Value as Dictionary<string, object>))
                    {
                        primitiveResx.Add(String.Format("{0}.{1}.{2}", node1, node2, element.Key), element.Value.ToString());
                    }
                }
            }
            return primitiveResx;
        }
    }
}
