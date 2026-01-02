using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Terranova.WebApi.Attributes;
using Terranova.WebApi.Extensions;

namespace TypeScriptGenerator
{
    internal class WebApiContracts
    {
        private const string DLL_PREFIX = "Terranova."; //EIP.Plugin.MDM.Domain
        private const string ENUMS_FILE = "enums";

        Dictionary<NgtExportDestination, List<DtoContractObject>> DTOClasses = new Dictionary<NgtExportDestination, List<DtoContractObject>>();
        Dictionary<NgtExportDestination, List<DtoContractObject>> DTOEnums = new Dictionary<NgtExportDestination, List<DtoContractObject>>();

        Dictionary<NgtExportDestination, List<NgtExportDestination>> Dependencies = new Dictionary<NgtExportDestination, List<NgtExportDestination>>()
        {
            { NgtExportDestination.Core, new List<NgtExportDestination>() },
            { NgtExportDestination.Layout, new List<NgtExportDestination>() { NgtExportDestination.Core } },
            { NgtExportDestination.MdmPlugin, new List<NgtExportDestination>() { NgtExportDestination.Core } },
            { NgtExportDestination.SfPlugin, new List<NgtExportDestination>() { NgtExportDestination.Core, NgtExportDestination.MdmPlugin } },
            { NgtExportDestination.TpsPlugin, new List<NgtExportDestination>() { NgtExportDestination.Core } },
        };
        Dictionary<NgtExportDestination, string> NameLibraries = new Dictionary<NgtExportDestination, string>()
        {
            { NgtExportDestination.Core, "@trn/core" },
            { NgtExportDestination.Layout, "@trn/layout" },
            { NgtExportDestination.MdmPlugin, "@trn/mdm" },
            { NgtExportDestination.SfPlugin, "@trn/sf" },
            { NgtExportDestination.TpsPlugin, "@trn/pfe" },

        };
     
        public void Start(string absolutePath)
        {
            List<string> assemblies = new List<string>() { "EIP.Plugin.MDM.Domain", "Terranova.WebApi", "EIP.Plugin.MDM.Domain.Common" };

            CreateEnums(NgtExportDestination.Core, assemblies);
            CreateEnums(NgtExportDestination.Layout, assemblies);
            CreateEnums(NgtExportDestination.MdmPlugin, assemblies);
            CreateEnums(NgtExportDestination.SfPlugin, assemblies);
            CreateEnums(NgtExportDestination.TpsPlugin, assemblies);

            CreateClassesAndInterfaces(NgtExportDestination.Core, assemblies);
            CreateClassesAndInterfaces(NgtExportDestination.Layout, assemblies);
            CreateClassesAndInterfaces(NgtExportDestination.MdmPlugin, assemblies);
            CreateClassesAndInterfaces(NgtExportDestination.SfPlugin, assemblies);
            CreateClassesAndInterfaces(NgtExportDestination.TpsPlugin, assemblies);

            CreateAdapters();

            
            System.IO.Directory.CreateDirectory($"{absolutePath}\\DTOAngular\\");

            WriteFile(NgtExportDestination.Core, $"{absolutePath}\\DTOAngular\\core\\");
            WriteFile(NgtExportDestination.Layout, $"{absolutePath}\\DTOAngular\\layout\\");
            WriteFile(NgtExportDestination.MdmPlugin, $"{absolutePath}\\DTOAngular\\mdm\\");
            WriteFile(NgtExportDestination.TpsPlugin, $"{absolutePath}\\DTOAngular\\pfe\\");

            //REMOVE COMMENT IF YOU WANT UPDATE THE GRIDMESSAGES.RESX in TranslationTier
            //var yaml = new YamlConverter();
            //yaml.ReadJaml();
        }

        public void WriteFile(NgtExportDestination plugin, string absolutePath)
        {

            System.IO.Directory.CreateDirectory(absolutePath);

            using (StreamWriter sw = File.CreateText(absolutePath.ToLower() + @"\enums.ts"))
            {
                foreach (var dto in DTOEnums[plugin])
                {
                    if (!string.IsNullOrWhiteSpace(dto.ClassContract))
                    {
                        sw.Write(dto.ClassContract);
                    }
                }
            }

            foreach (var dto in DTOClasses[plugin])
            {
                if (!string.IsNullOrWhiteSpace(dto.ClassContract))
                {
                    using (StreamWriter sw = File.CreateText(absolutePath.ToLower() + dto.ClassName.ToLower() + ".ts"))
                    {
                        sw.Write(dto.ClassContract);
                    }
                }

            }
        }

        public void CreateClassesAndInterfaces(NgtExportDestination currentPlugin, List<string> assemblies)
        {
            DTOClasses.Add(currentPlugin, new List<DtoContractObject>());

            foreach (string assembly in assemblies)
            {
                var assemblyFile = Assembly.Load(assembly);
                var models = assemblyFile
                    .GetTypes()
                    .Where(x => x.FullName.StartsWith(DLL_PREFIX) && x.GetCustomAttribute(typeof(TrnNgtAttribute), false) != null &&
                    ((TrnNgtAttribute)x.GetCustomAttribute(typeof(TrnNgtAttribute), false)).ExportDestination == currentPlugin)
                    .OrderBy(x => ((TrnNgtAttribute)x.GetCustomAttribute(typeof(TrnNgtAttribute), false)).ObjectKind == NgtObjectKind.Class ? 0 : 1)
                    .ToArray();

                foreach (Type item in models)
                {
                    TrnNgtAttribute ngtClass = (TrnNgtAttribute)item.GetCustomAttribute(typeof(TrnNgtAttribute), false);
                    if (ngtClass == null)
                        continue;
                    if (!item.IsClass)
                        continue;
                    if (ngtClass.ObjectKind == NgtObjectKind.Class)
                    {
                        CreateClass(currentPlugin, item);
                    }
                    else if (ngtClass.ObjectKind == NgtObjectKind.Interface)
                    {
                        CreateInterface(currentPlugin, item);
                    }
                }
            }
        }

        public void CreateEnums(NgtExportDestination currentPlugin, List<string> assemblies)
        {
            DTOEnums.Add(currentPlugin, new List<DtoContractObject>());

            foreach (string assembly in assemblies)
            {
                var assemblyFile = Assembly.Load(assembly);
                var models = assemblyFile
                    .GetTypes()
                    .Where(x => x.FullName.StartsWith(DLL_PREFIX) && x.GetCustomAttribute(typeof(TrnNgtAttribute), false) != null &&
                    ((TrnNgtAttribute)x.GetCustomAttribute(typeof(TrnNgtAttribute), false)).ExportDestination == currentPlugin)
                    .OrderBy(x => ((TrnNgtAttribute)x.GetCustomAttribute(typeof(TrnNgtAttribute), false)).ObjectKind == NgtObjectKind.Class ? 0 : 1)
                    .ToArray();

                foreach (Type item in models)
                {
                    TrnNgtAttribute ngtClass = (TrnNgtAttribute)item.GetCustomAttribute(typeof(TrnNgtAttribute), false);
                    if (ngtClass == null)
                        continue;
                    if (item.IsEnum)
                    {
                        CreateEnum(currentPlugin, item);
                    }
                }
            }
        }

        private void CreateEnum(NgtExportDestination currentPlugin, Type item)
        {

            DtoContractObject dto = DTOEnums[currentPlugin].FirstOrDefault(ele => ele.ClassName == item.Name);
            if (dto != null) return;

            StringBuilder sbEnums = new StringBuilder();
            Array enumValues = Enum.GetValues(item);
            sbEnums.AppendLine("export enum " + item.Name + " {");
            for (int i = 0; i < enumValues.Length; i++)
                sbEnums.AppendLine($"\t{enumValues.GetValue(i)} = '{enumValues.GetValue(i)}',");
            sbEnums.AppendLine("}");

            DTOEnums[currentPlugin].Add(new DtoContractObject() { ClassName = item.Name, ClassContract = sbEnums.ToString(), Type = NgtObjectKind.Interface });
        }

        private void CreateClassOrInterface(NgtExportDestination currentPlugin, Type item)
        {
            TrnNgtAttribute ngtClass = (TrnNgtAttribute)item.GetCustomAttribute(typeof(TrnNgtAttribute), false);
            if (ngtClass != null)
            {
                switch (ngtClass.ObjectKind)
                {
                    case NgtObjectKind.Class:
                        CreateClass(currentPlugin, item);
                        break;
                    case NgtObjectKind.Interface:
                        CreateInterface(currentPlugin, item);
                        break;
                    default:
                        break;
                }
            }
            else
            {
                CreateInterface(currentPlugin, item);
            }
        }

        private void CreateClass(NgtExportDestination currentPlugin, Type item)
        {

            DtoContractObject dto = DTOClasses[currentPlugin].FirstOrDefault(ele => ele.ClassName == GetNameObject(item));
            if (dto != null)
            {
                if (dto.Type == NgtObjectKind.Interface)
                {
                    DTOClasses[currentPlugin].Remove(dto);
                }
                else
                {
                    return;
                }
            }
            if (item == typeof(Object))
            {
                return;
            }

            StringBuilder sbInterface = new StringBuilder();

            NgtObjectKind ngtClassDataType = NgtObjectKind.Class;

            Type baseClassType = (item.BaseType == typeof(Object)) ? null : item.BaseType;

            string extendsValue = "";
            if (baseClassType != null)
            {
                extendsValue = $"extends {GetNameObject(baseClassType)}";
                CreateClass(currentPlugin, baseClassType);
            }
            AddReferences(currentPlugin, item, baseClassType).ForEach(reference => sbInterface.AppendLine(reference));

            string nameClass = GetNameObject(item);
            string nameFile = GetNameObject(item);
            if (item.IsGenericType)
            {
                item = item.GetGenericTypeDefinition();
                nameClass += "<" + string.Join(", ", item.GetGenericTypeDefinition().GetGenericArguments().Select(tt => tt.Name)) + ">";
            }

            DTOClasses[currentPlugin].Add(new DtoContractObject() { ClassName = nameFile, ClassContract = "", Type = ngtClassDataType, TypeInstance = item });

            sbInterface.AppendLine($"export {ngtClassDataType.ToString().ToLower()} {nameClass} {extendsValue} {{");
            sbInterface.AppendLine(ParseProperties(currentPlugin, item, true));
            sbInterface.AppendLine("}");

            DTOClasses[currentPlugin].First(tt => tt.ClassName == nameFile).ClassContract = sbInterface.ToString();
        }

        private void CreateInterface(NgtExportDestination currentPlugin, Type item)
        {
            if (DTOClasses[currentPlugin].Exists(ele => ele.ClassName == GetNameObject(item)))
            {
                return;
            }
            StringBuilder sbInterface = new StringBuilder();
           
            NgtObjectKind ngtClassDataType = NgtObjectKind.Interface;
            string nameClass = GetNameObject(item);
            string nameFile = GetNameObject(item);
            if (item.IsGenericType)
            {
                item = item.GetGenericTypeDefinition();
                nameClass += "<" + string.Join(", ", item.GetGenericTypeDefinition().GetGenericArguments().Select(tt => tt.Name)) + ">";
            }
            // For avoid stackoverflow by Cross-references 
            DTOClasses[currentPlugin].Add(new DtoContractObject() { ClassName = nameFile, ClassContract = "", Type = ngtClassDataType, TypeInstance = item });

            AddReferences(currentPlugin, item, null).ForEach(reference => sbInterface.AppendLine(reference));


            sbInterface.AppendLine($"export {ngtClassDataType.ToString().ToLower()} {nameClass} {{");
            sbInterface.AppendLine(ParseProperties(currentPlugin, item, false));
            sbInterface.AppendLine("}");

            DTOClasses[currentPlugin].First(tt => tt.ClassName == nameFile).ClassContract = sbInterface.ToString();
        }

        private void CreateAdapters()
        {
            foreach (KeyValuePair<NgtExportDestination, List<DtoContractObject>> dtos in DTOClasses)
            {
                for (int i = 0; i < dtos.Value.Count(); i++)
                {
                    dtos.Value[i].ClassContract += Environment.NewLine +  CreateAdapter(dtos.Key, dtos.Value[i]);
                }
            }

        }

        private string CreateAdapter(NgtExportDestination currentPlugin, DtoContractObject type)
        {
            string nameClass = GetNameObject(type.TypeInstance);
            string genType = "";
            if (type.TypeInstance.IsGenericType)
            {
                genType += "<" + string.Join(", ", type.TypeInstance.GetGenericTypeDefinition().GetGenericArguments().Select(tt => tt.Name)) + ">";
            }

            
            StringBuilder stb = new StringBuilder();
            stb.AppendLine($"export const {nameClass}Adapter = {genType}(jO: {nameClass}{genType}) => {{");
            switch (type.Type)
            {
                case NgtObjectKind.Interface:
                   
                    break;
                default:
                    stb.AppendLine($"if ((!(jO instanceof {nameClass}))) {{ jO = Object.assignSafe(new {nameClass}{genType}(), jO); }}");

                    Type baseClassType = (type.TypeInstance.BaseType == typeof(Object)) ? null : type.TypeInstance.BaseType;
                    if (baseClassType != null) {
                        stb.AppendLine($"jO = <any>{GetNameObject(baseClassType)}Adapter(jO);");
                    }
                    break;
            }
            stb.AppendLine($"return <{nameClass}{genType}>Object.assignSafe(jO, jO && {{");
            stb.AppendLine(CreateAdapterProperties(currentPlugin, type.TypeInstance, false));
            stb.AppendLine($"}});");
            stb.AppendLine($"}};");
            return stb.ToString();
        }

        private string CreateAdapterProperties(NgtExportDestination currentPlugin, Type propertyItem, bool isClass)
        {

            StringBuilder sbProperties = new StringBuilder();
            foreach (var prop in propertyItem.GetProperties((isClass ?
                    (System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.DeclaredOnly) :
                    (System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance)))
                )
            {
                string adapterProperty = "";
                if (prop.PropertyType.IsArray)
                {

                    adapterProperty = $"{prop.Name}: toTrnArray(jO.{prop.Name})";
                    string adapterFunct = GetFunctionAdapter(currentPlugin, prop.PropertyType.GetElementType());
                    if (!string.IsNullOrWhiteSpace(adapterFunct))
                    {
                        adapterProperty += $".map(e => {adapterFunct}(e))";
                    }
                    adapterProperty += ",";
                    sbProperties.AppendLine(adapterProperty);
                }
               
                else if (prop.PropertyType.IsGenericType)
                {
                    // check if not nullable object
                    if (prop.PropertyType.GetGenericTypeDefinition() == typeof(Terranova.WebApi.TrnEnumCollection<>))
                    {
                        adapterProperty = $"{prop.Name}: toTrnArray(jO.{prop.Name}).map(e => toTrnEnumApi(e)),";

                        sbProperties.AppendLine(adapterProperty);

                    }
                    else if (prop.PropertyType.GetGenericTypeDefinition() == typeof(System.Collections.Generic.Dictionary<,>))
                    {
                        string dictType = GetTypeScriptEquivalentType(prop.PropertyType.GenericTypeArguments[0]);
                        if (dictType == "string" | dictType == "number")
                        {
                            string adapterFunct = GetFunctionAdapter(currentPlugin, prop.PropertyType.GenericTypeArguments[1]);
                            if (!String.IsNullOrEmpty(adapterFunct)) adapterFunct = ", " + adapterFunct;
                            sbProperties.AppendLine($"{prop.Name}: toTrnDictionary(jO.{prop.Name}{adapterFunct})");
                        }
                    }
                    else if (IsArrayOfGenericType(prop.PropertyType))
                    {
                        adapterProperty = $"{prop.Name}: toTrnArray(jO.{prop.Name})";
                        string adapterFunct = GetFunctionAdapter(currentPlugin, prop.PropertyType.GenericTypeArguments[0]);
                        if (!string.IsNullOrWhiteSpace(adapterFunct))
                        {
                            adapterProperty += $".map(e => {adapterFunct}(e))";
                        }
                        adapterProperty += ",";
                        sbProperties.AppendLine(adapterProperty);
                    }
                    else if (Nullable.GetUnderlyingType(prop.PropertyType) == null)
                    {
                        string adapterFunct = GetFunctionAdapter(currentPlugin, prop.PropertyType);
                        if (!string.IsNullOrWhiteSpace(adapterFunct))
                        {
                            adapterProperty = $"{prop.Name}: {adapterFunct}(jO.{prop.Name}),";
                            sbProperties.AppendLine(adapterProperty);
                        }


                    }
                    else
                    {
                        string adapterFunct = GetFunctionAdapter(currentPlugin, prop.PropertyType.GenericTypeArguments[0]);
                        if (!string.IsNullOrWhiteSpace(adapterFunct))
                        {
                            adapterProperty = $"{prop.Name}: {adapterFunct}(jO.{prop.Name}),";
                            sbProperties.AppendLine(adapterProperty);
                        }

                    }

                }
                else if (prop.PropertyType == typeof(DateTime))
                {
                    adapterProperty = $"{prop.Name}: toDate(jO.{prop.Name}),";
                    sbProperties.AppendLine(adapterProperty);
                }
                else if (prop.PropertyType.IsEnum)
                {
                }
                else
                {
                    string adapterFunct = GetFunctionAdapter(currentPlugin, prop.PropertyType);
                    if (!string.IsNullOrWhiteSpace(adapterFunct))
                    {
                        adapterProperty = $"{prop.Name}: {adapterFunct}(jO.{prop.Name}),";
                        sbProperties.AppendLine(adapterProperty);
                    }
                }


            }
            return sbProperties.ToString();
        }

        private List<string> AddReferences(NgtExportDestination currentPlugin, Type item, Type baseClassType)
        {
            List<string> sbReferences = new List<string>();

            if (baseClassType != null)
                sbReferences.AddRange(AddReference(currentPlugin, baseClassType));

            foreach (var prop in item.GetProperties())
            {
                List<string> sbReference = new List<string>();
              
                sbReference = AddReference(currentPlugin, prop.PropertyType);

                if (sbReference.Count > 0)
                {
                    sbReference.Where(tt => tt.Length > 0).ToList().ForEach(refer =>
                    {
                        if (!sbReferences.Contains(refer))
                        {
                            sbReferences.Add(refer);
                        }
                    });

                }
            }
            if (currentPlugin == NgtExportDestination.Core) {
                sbReferences.Add("import { toTrnEnumApi, toTrnArray, toDate, toTrnDictionary } from './../models/adapter-model';"); 
            }
            else
            {
                sbReferences.Add("import { toTrnEnumApi, toTrnArray, toDate, toTrnDictionary } from '@trn/core';");
            }

            return sbReferences;
        }

        private List<string> AddReference(NgtExportDestination currentPlugin, Type propertyItem)
        {
            
            List<string> reference = new List<string>();
            if (propertyItem.FullName == null)
            {
                return reference;
            }
            if (propertyItem.IsArray)
            {
                reference.AddRange(AddReference(currentPlugin, propertyItem.GetElementType()));

            }
            else if (propertyItem.IsGenericType)
            {
                // check if not nullable object
                if (Nullable.GetUnderlyingType(propertyItem) == null)
                {
                    if (propertyItem.GetGenericTypeDefinition() == typeof(Terranova.WebApi.TrnEnumCollection<>))
                    {

                        propertyItem.BaseType.GenericTypeArguments.ToList().ForEach(generictype =>
                        {
                            reference.AddRange(AddReference(currentPlugin, generictype));
                        });
                    }
                    else if (propertyItem.GetGenericTypeDefinition() == typeof(System.Collections.Generic.Dictionary<,>))
                    {
                        string dictType = GetTypeScriptEquivalentType(propertyItem.GenericTypeArguments[0]);
                        if (dictType == "string" | dictType == "number")
                        {
                            reference.Add("import { Dictionary } from 'lodash';");
                            reference.AddRange(AddReference(currentPlugin, propertyItem.GenericTypeArguments[1]));
                        }
                        //If key dictionary not is string or number, type si ANY 
                    }
                    else if (IsArrayOfGenericType(propertyItem))
                    {
                        Type[] types = propertyItem.GetGenericArguments();
                        for (int i = 0; i < types.Length; i++)
                        {
                            Type type = types[i];
                            while (IsArrayOfGenericType(type))
                            {

                                type = type.GetGenericArguments()[0];
                            }
                            reference.AddRange(AddReference(currentPlugin, type));
                        }

                    }
                    else
                    {
                        string namegen = GetNameObject(propertyItem);
                        reference.Add($"import {{ {namegen}, {namegen}Adapter  }} from '{GetNamePath(currentPlugin, propertyItem)}';");
                    }
                }
                propertyItem.GenericTypeArguments.ToList().ForEach(generictype =>
                {
                    reference.AddRange(AddReference(currentPlugin, generictype));
                });
            }
            else if (IsSimpleType(propertyItem))
            {
                return reference;
            }
            else if (propertyItem.IsEnum)
            {
                reference.Add($"import {{ {propertyItem.Name} }} from '{GetNamePath(currentPlugin, propertyItem)}';");
            }
            else
            {
                reference.Add($"import {{ {propertyItem.Name}, {propertyItem.Name}Adapter }} from '{GetNamePath(currentPlugin, propertyItem)}';");
            }
            return reference;
        }

        private string ParseProperties(NgtExportDestination currentPlugin, Type propertyItem, bool isClass)
        {

            StringBuilder sbProperties = new StringBuilder();
            foreach (var prop in propertyItem.GetProperties((isClass ?
                    (System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.DeclaredOnly) :
                    (System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance)))
                )
            {
                string NullProperty = "";
                if (Nullable.GetUnderlyingType(prop.PropertyType) != null) {
                    NullProperty = "?";
                }
                sbProperties.AppendLine($"{prop.Name}{NullProperty}: { GenTypeProperty(prop.PropertyType) };");

            }
            return sbProperties.ToString();
        }

        private string GenTypeProperty(Type prop) {
            
            if (prop.IsArray)
            {
                return $"{GenTypeProperty(prop.GetElementType())}[]";
            }
            else if (prop.IsGenericType)
            {
                // check if not nullable object
                if (prop.GetGenericTypeDefinition() == typeof(Terranova.WebApi.TrnEnumCollection<>))
                {
                    string type = GetNameObject(prop.BaseType.GenericTypeArguments[0]);
                    type += "<" + string.Join(", ", prop.BaseType.GenericTypeArguments[0].GenericTypeArguments.ToList().Select(tt => GetTypeScriptEquivalentType(tt))) + ">";
                    return $"{type}[]";
                }
                else if (prop.GetGenericTypeDefinition() == typeof(System.Collections.Generic.Dictionary<,>))
                {
                    string dictType = GetTypeScriptEquivalentType(prop.GenericTypeArguments[0]);
                    if (dictType == "string" | dictType == "number")
                    {
                        return $"Dictionary<{GenTypeProperty(prop.GenericTypeArguments[1])}>";
                    }
                    else
                    {
                        return "any";
                    }

                }
                else if (IsArrayOfGenericType(prop))
                {
                    return $"{GenTypeProperty(prop.GenericTypeArguments[0])}[]";
                }
                else if (Nullable.GetUnderlyingType(prop) == null)
                {
                    return $"{GetNameObject(prop)}<" + string.Join(", ", prop.GenericTypeArguments.ToList().Select(tt => GenTypeProperty(tt))) + ">";
                }
                else
                {
                    return $"{GenTypeProperty(prop.GenericTypeArguments[0])}";
                }
            }
            else if (IsSimpleType(prop))
            {
                return GetTypeScriptEquivalentType(prop);
            }
            else if (prop.IsEnum)
            {
                return GetTypeScriptEquivalentType(prop);
            }
            else
            {
                return GetTypeScriptEquivalentType(prop);
            }
        }

        private bool IsSimpleType(Type type)
        {
            if (Convert.GetTypeCode(type) != TypeCode.Object)
            {
                throw new Exception("Type is Object in IsSimpleType ");
            }
            if ((type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>) && IsSimpleType(type.GetGenericArguments()[0])))
            {
                throw new Exception("Type is Generic in IsSimpleType ");
            }
            return
                type.IsPrimitive ||
                new Type[] {
                    typeof(Enum),
                    typeof(String),
                    typeof(Decimal),
                    typeof(DateTime),
                    typeof(DateTimeOffset),
                    typeof(TimeSpan),
                    typeof(Guid),
                    typeof(Object) //correct to this, just in this context
                }.Contains(type);
            //return
            //    type.IsPrimitive ||
            //    new Type[] {
            //        typeof(Enum),
            //        typeof(String),
            //        typeof(Decimal),
            //        typeof(DateTime),
            //        typeof(DateTimeOffset),
            //        typeof(TimeSpan),
            //        typeof(Guid),
            //        typeof(Object) //correct to this, just in this context
            //    }.Contains(type) || Convert.GetTypeCode(type) != TypeCode.Object ||
            //    (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>) && IsSimpleType(type.GetGenericArguments()[0]));
        }

        private string GetNameObject(Type propertyItem)
        {
            TrnNgtAttribute ngtClass = (TrnNgtAttribute)propertyItem.GetCustomAttribute(typeof(TrnNgtAttribute), false);
            if (ngtClass != null && !string.IsNullOrWhiteSpace(ngtClass.Alias))
            {
                return ngtClass.Alias;
            }
            else
            {
                if (propertyItem.Name.IndexOf('`') >= 0)
                {
                    return propertyItem.Name.Remove(propertyItem.Name.IndexOf('`'));
                }
                return propertyItem.Name;
            }

        }

        private string GetNamePath(NgtExportDestination currentPlugin, Type propertyItem)
        {
            TrnNgtAttribute attr = (TrnNgtAttribute)propertyItem.GetCustomAttribute(typeof(TrnNgtAttribute), false);

            if (!DTOClasses[currentPlugin].Exists(ele => ele.ClassName == GetNameObject(propertyItem)))
            {
                if (attr != null && attr.ExportDestination == currentPlugin)
                {
                    return GetStringPath(attr, currentPlugin, propertyItem, true);

                }
                else
                {

                    foreach (var dep in Dependencies[currentPlugin])
                    {
                        if (DTOClasses[dep].Exists(ele => ele.ClassName == GetNameObject(propertyItem)))
                        {
                            return NameLibraries[dep];
                        }
                    }
                    return GetStringPath(attr, currentPlugin, propertyItem, true);
                }
            }
            else
            {
                return GetStringPath(attr, currentPlugin, propertyItem, false);
            }
        }

        private string GetStringPath(TrnNgtAttribute attr, NgtExportDestination currentPlugin, Type propertyItem, bool forceGen)
        {
            if (propertyItem.IsEnum)
            {
                if (forceGen) CreateEnum(currentPlugin, propertyItem);
                return "./enums";
            }
            else
            {
                if (forceGen)
                {
                    CreateClassOrInterface(currentPlugin, propertyItem);
                }
                string name = GetNameObject(propertyItem).ToLower();
                return "./" + ((attr != null && !string.IsNullOrWhiteSpace(attr.Alias)) ? attr.Alias.ToLower() : name);
            }
        }

        private string GetFunctionAdapter(NgtExportDestination currentPlugin, Type propertyType)
        {
            string nameObj = GetNameObject(propertyType);


            if (propertyType == typeof(DateTime))
            {
                return "toDate";
            }
            else if (nameObj == "TrnEnumApi")
            {
                return "toTrnEnumApi";
            }
            else
            {
                if (DTOClasses[currentPlugin].Exists(ele => ele.ClassName == nameObj))
                {
                    return nameObj + "Adapter";
                }
                foreach (var dep in Dependencies[currentPlugin])
                {
                    if (DTOClasses[dep].Exists(ele => ele.ClassName == nameObj))
                    {
                        return nameObj + "Adapter";
                    }
                }

            }
            return "";
          
        }

        private string GetTypeScriptEquivalentType(Type propertyType)
        {
            string type = propertyType.Name.ToLower();          
            switch (type)
            {
                case "boolean":
                    type = "boolean";
                    break;

                case "byte":
                case "decimal":
                case "double":
                case "int16":
                case "int32":
                case "int64":
                case "single":
                case "uint16":
                case "uint32":
                case "uint64":
                    type = "number";

                    break;

                case "char":
                case "string":
                case "guid":

                    type = "string";
                    break;
                case "datetime":
                    type = "Date";
                    break;
                case "timespan":
                    type = "number"; // TODO(Gabriele): is it ok to manage a timespan as a number ? currently it's like this...
                    break;

                default:
                    // type = null;
                    return GetNameObject(propertyType);
                    // break;
            }

            return type;
        }

        private bool IsArrayOfGenericType(Type type)
        {
            if (type == null || !type.IsGenericType) return false;
            Type list = typeof(List<>);
            Type enumerable = typeof(IEnumerable<>);
            //while (type != null)
            //{
            //    if (type.IsGenericType && type.GetGenericTypeDefinition() == genericType)
            //    {
            //        return true;
            //    }
            //    type = type.BaseType;
            //}
            // return false;
            return type.GetGenericTypeDefinition() == list | type.GetGenericTypeDefinition() == enumerable;
        }

    }
    public class DtoContractObject
    {
        public NgtObjectKind Type { get; set; }
        public string ClassName { get; set; }
        public string ClassContract { get; set; }
        public Type TypeInstance { get; set; }
    }

}
