using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TypeScriptGenerator
{
    public class WebApiContracts
    {
        private const string ENUMS_FILE = "enums";

        Dictionary<TrnDtoMarkerTarget, List<DtoContractObject>> DTOClasses;
        Dictionary<TrnDtoMarkerTarget, List<DtoContractObject>> DTOEnums;

        Dictionary<TrnDtoMarkerTarget, string> NameLibraries;
        Dictionary<string, Assembly> Assemblies;
        Dictionary<TrnDtoMarkerTarget, List<TrnDtoMarkerTarget>> Dependencies;

        public void Start(string absolutePath, List<Assembly> assemblies, List<PluginOperation> plugins)
        {
            // string absolutePath = @"C:\Export\Typescriptgenerator";
            if (System.IO.Directory.Exists(absolutePath))
            {
                System.IO.Directory.Delete(absolutePath, true);
            }
            DTOClasses = new Dictionary<TrnDtoMarkerTarget, List<DtoContractObject>>();
            DTOEnums = new Dictionary<TrnDtoMarkerTarget, List<DtoContractObject>>();

            Dependencies = new Dictionary<TrnDtoMarkerTarget, List<TrnDtoMarkerTarget>>()
            {
                { TrnDtoMarkerTarget.Core, new List<TrnDtoMarkerTarget>() },
                { TrnDtoMarkerTarget.Layout, new List<TrnDtoMarkerTarget>() { TrnDtoMarkerTarget.Core } }
            };


            NameLibraries = new Dictionary<TrnDtoMarkerTarget, string>()
                {
                    { TrnDtoMarkerTarget.Core, "@trn/core" },
                    { TrnDtoMarkerTarget.Layout, "@trn/layout" },
                };
            plugins.ForEach(ele =>
            {
                if (!NameLibraries.ContainsKey(ele.PluginName))
                    NameLibraries.Add(ele.PluginName, ele.ExternalName);

                if (!Dependencies.ContainsKey(ele.PluginName))
                    Dependencies.Add(ele.PluginName, ele.Dependencies);
            });


            Assemblies = new Dictionary<string, Assembly>();

            assemblies.ForEach(ele =>
            {
                Assemblies.Add(ele.FullName, ele);
            });

            foreach (KeyValuePair<TrnDtoMarkerTarget, string> plugin in NameLibraries)
            {
                CreateEnums(plugin.Key);
            }

            foreach (KeyValuePair<TrnDtoMarkerTarget, string> plugin in NameLibraries)
            {
                CreateClassesAndInterfaces(plugin.Key);
            }

            CreateAdapters();

            System.IO.Directory.CreateDirectory($"{absolutePath}\\DTOAngular\\");

            foreach (KeyValuePair<TrnDtoMarkerTarget, string> plugin in NameLibraries)
            {
                WriteFile(plugin.Key, $"{absolutePath}\\DTOAngular\\" + plugin.Key.ToString() + "\\");
            }
        }

        public void WriteFile(TrnDtoMarkerTarget plugin, string absolutePath)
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

        public void CreateClassesAndInterfaces(TrnDtoMarkerTarget currentPlugin)
        {
            DTOClasses.Add(currentPlugin, new List<DtoContractObject>());

            foreach (KeyValuePair<string, Assembly> assembly in Assemblies)
            {
                var models = assembly.Value
                    .GetTypes()
                    .Where(x => x.GetCustomAttribute(typeof(TrnDtoMarkerAttribute), false) != null &&
                    ((TrnDtoMarkerAttribute)x.GetCustomAttribute(typeof(TrnDtoMarkerAttribute), false)).Target == currentPlugin)
                    .OrderBy(x => ((TrnDtoMarkerAttribute)x.GetCustomAttribute(typeof(TrnDtoMarkerAttribute), false)).Kind == TrnDtoMarkerKind.Class ? 0 : 1)
                    .ToArray();

                foreach (Type item in models)
                {
                    TrnDtoMarkerAttribute ngtClass = (TrnDtoMarkerAttribute)item.GetCustomAttribute(typeof(TrnDtoMarkerAttribute), false);
                    if (ngtClass == null)
                        continue;
                    if (!item.IsClass)
                        continue;
                    if (ngtClass.Kind == TrnDtoMarkerKind.Class)
                    {
                        CreateClass(currentPlugin, item);
                    }
                    else if (ngtClass.Kind == TrnDtoMarkerKind.Interface)
                    {
                        CreateInterface(currentPlugin, item);
                    }
                }
            }
        }

        public void CreateEnums(TrnDtoMarkerTarget currentPlugin)
        {
            DTOEnums.Add(currentPlugin, new List<DtoContractObject>());

            foreach (KeyValuePair<string, Assembly> assembly in Assemblies)
            {
                var models = assembly.Value
                    .GetTypes()
                    .Where(x => x.GetCustomAttribute(typeof(TrnDtoMarkerAttribute), false) != null &&
                    ((TrnDtoMarkerAttribute)x.GetCustomAttribute(typeof(TrnDtoMarkerAttribute), false)).Target == currentPlugin)
                    .OrderBy(x => ((TrnDtoMarkerAttribute)x.GetCustomAttribute(typeof(TrnDtoMarkerAttribute), false)).Kind == TrnDtoMarkerKind.Class ? 0 : 1)
                    .ToArray();

                foreach (Type item in models)
                {
                    TrnDtoMarkerAttribute ngtClass = (TrnDtoMarkerAttribute)item.GetCustomAttribute(typeof(TrnDtoMarkerAttribute), false);
                    if (ngtClass == null)
                        continue;
                    if (item.IsEnum)
                    {
                        CreateEnum(currentPlugin, item);
                    }
                }
            }
        }

        private void CreateEnum(TrnDtoMarkerTarget currentPlugin, Type item)
        {

            DtoContractObject dto = DTOEnums[currentPlugin].FirstOrDefault(ele => ele.ClassName == item.Name);
            if (dto != null) return;

            StringBuilder sbEnums = new StringBuilder();
            Array enumValues = Enum.GetValues(item);
            sbEnums.AppendLine("export enum " + item.Name + " {");
            for (int i = 0; i < enumValues.Length; i++)
                sbEnums.AppendLine($"\t{enumValues.GetValue(i)} = '{enumValues.GetValue(i)}',");
            sbEnums.AppendLine("}");

            DTOEnums[currentPlugin].Add(new DtoContractObject() { ClassName = item.Name, ClassContract = sbEnums.ToString(), Type = TrnDtoMarkerKind.Interface });
        }

        private void CreateClassOrInterface(TrnDtoMarkerTarget currentPlugin, Type item)
        {
            TrnDtoMarkerAttribute ngtClass = (TrnDtoMarkerAttribute)item.GetCustomAttribute(typeof(TrnDtoMarkerAttribute), false);
            if (ngtClass != null)
            {
                switch (ngtClass.Kind)
                {
                    case TrnDtoMarkerKind.Class:
                        CreateClass(currentPlugin, item);
                        break;
                    case TrnDtoMarkerKind.Interface:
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

        private void CreateClass(TrnDtoMarkerTarget currentPlugin, Type item)
        {

            DtoContractObject dto = DTOClasses[currentPlugin].FirstOrDefault(ele => ele.ClassName == GetNameObject(item));
            if (dto != null)
            {
                if (dto.Type == TrnDtoMarkerKind.Interface)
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
            if (!Assemblies.ContainsKey(item.Assembly.FullName))
            {
                throw new Exception($"Add {item.Assembly.FullName} in Assemblies");
            }

            StringBuilder sbInterface = new StringBuilder();

            TrnDtoMarkerKind ngtClassDataType = TrnDtoMarkerKind.Class;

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

        private void CreateInterface(TrnDtoMarkerTarget currentPlugin, Type item)
        {
            if (DTOClasses[currentPlugin].Exists(ele => ele.ClassName == GetNameObject(item)))
            {
                return;
            }
            CheckType(item);

            StringBuilder sbInterface = new StringBuilder();

            TrnDtoMarkerKind ngtClassDataType = TrnDtoMarkerKind.Interface;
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
        private void CheckType(Type item)
        {
            if (!Assemblies.ContainsKey(item.Assembly.FullName))
            {
                throw new Exception($"Add {item.Assembly.FullName} in Assemblies");
            }
            TrnDtoMarkerAttribute ngtClass = (TrnDtoMarkerAttribute)item.GetCustomAttribute(typeof(TrnDtoMarkerAttribute), false);
            if (ngtClass != null && !NameLibraries.ContainsKey(ngtClass.Target))
            {
                throw new Exception($"Add { ngtClass.Target.ToString() } in Plugins");
            }

        }
        private void CreateAdapters()
        {
            foreach (KeyValuePair<TrnDtoMarkerTarget, List<DtoContractObject>> dtos in DTOClasses)
            {
                for (int i = 0; i < dtos.Value.Count(); i++)
                {
                    dtos.Value[i].ClassContract += Environment.NewLine + CreateAdapter(dtos.Key, dtos.Value[i]);
                }
            }

        }

        private string CreateAdapter(TrnDtoMarkerTarget currentPlugin, DtoContractObject type)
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
                case TrnDtoMarkerKind.Interface:

                    break;
                default:
                    stb.AppendLine($"if ((!(jO instanceof {nameClass}))) {{ jO = Object.assignSafe(new {nameClass}{genType}(), jO); }}");

                    Type baseClassType = (type.TypeInstance.BaseType == typeof(Object)) ? null : type.TypeInstance.BaseType;
                    if (baseClassType != null)
                    {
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

        private string CreateAdapterProperties(TrnDtoMarkerTarget currentPlugin, Type propertyItem, bool isClass)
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

                    adapterProperty = $"{prop.Name.ToCamelCase()}: toTrnArray(jO.{prop.Name.ToCamelCase()})";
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
                    if (prop.PropertyType.GetGenericTypeDefinition() == typeof(TrnEnumCollection<>))
                    {
                        adapterProperty = $"{prop.Name.ToCamelCase()}: toTrnArray(jO.{prop.Name.ToCamelCase()}).map(e => toTrnEnum(e)),";

                        sbProperties.AppendLine(adapterProperty);

                    }
                    else if (prop.PropertyType.GetGenericTypeDefinition() == typeof(System.Collections.Generic.Dictionary<,>))
                    {
                        string dictType = GetTypeScriptEquivalentType(prop.PropertyType.GenericTypeArguments[0]);
                        if (dictType == "string" | dictType == "number")
                        {
                            string adapterFunct = GetFunctionAdapter(currentPlugin, prop.PropertyType.GenericTypeArguments[1]);
                            if (!String.IsNullOrEmpty(adapterFunct)) adapterFunct = ", " + adapterFunct;
                            sbProperties.AppendLine($"{prop.Name.ToCamelCase()}: toTrnDictionary(jO.{prop.Name.ToCamelCase()}{adapterFunct})");
                        }
                    }
                    else if (IsArrayOfGenericType(prop.PropertyType))
                    {
                        adapterProperty = $"{prop.Name.ToCamelCase()}: toTrnArray(jO.{prop.Name.ToCamelCase()})";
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
                            adapterProperty = $"{prop.Name.ToCamelCase()}: {adapterFunct}(jO.{prop.Name.ToCamelCase()}),";
                            sbProperties.AppendLine(adapterProperty);
                        }


                    }
                    else
                    {
                        string adapterFunct = GetFunctionAdapter(currentPlugin, prop.PropertyType.GenericTypeArguments[0]);
                        if (!string.IsNullOrWhiteSpace(adapterFunct))
                        {
                            adapterProperty = $"{prop.Name.ToCamelCase()}: {adapterFunct}(jO.{prop.Name.ToCamelCase()}),";
                            sbProperties.AppendLine(adapterProperty);
                        }

                    }

                }
                else if (prop.PropertyType == typeof(DateTime))
                {
                    adapterProperty = $"{prop.Name.ToCamelCase()}: toDate(jO.{prop.Name.ToCamelCase()}),";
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
                        adapterProperty = $"{prop.Name.ToCamelCase()}: {adapterFunct}(jO.{prop.Name.ToCamelCase()}),";
                        sbProperties.AppendLine(adapterProperty);
                    }
                }


            }
            return sbProperties.ToString();
        }

        private List<string> AddReferences(TrnDtoMarkerTarget currentPlugin, Type item, Type baseClassType)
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
            if (currentPlugin == TrnDtoMarkerTarget.Core)
            {
                sbReferences.Add("import { toTrnEnum, toTrnArray, toDate, toTrnDictionary, Dictionary } from './../models/adapter-model';");
            }
            else
            {
                sbReferences.Add("import { toTrnEnum, toTrnArray, toDate, toTrnDictionary, Dictionary } from '@trn/core';");
            }

            return sbReferences;
        }

        private List<string> AddReference(TrnDtoMarkerTarget currentPlugin, Type propertyItem)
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
                    if (propertyItem.GetGenericTypeDefinition() == typeof(TrnEnumCollection<>))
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
                            //reference.Add("import { Dictionary } from '@trn/core';");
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

        private string ParseProperties(TrnDtoMarkerTarget currentPlugin, Type propertyItem, bool isClass)
        {

            StringBuilder sbProperties = new StringBuilder();
            foreach (var prop in propertyItem.GetProperties((isClass ?
                    (System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.DeclaredOnly) :
                    (System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance)))
                )
            {
                string NullProperty = "";
                if (Nullable.GetUnderlyingType(prop.PropertyType) != null)
                {
                    NullProperty = "?";
                }
                sbProperties.AppendLine($"{prop.Name.ToCamelCase()}{NullProperty}: { GenTypeProperty(prop.PropertyType) };");

            }
            return sbProperties.ToString();
        }

        private string GenTypeProperty(Type prop)
        {

            if (prop.IsArray)
            {
                return $"{GenTypeProperty(prop.GetElementType())}[]";
            }
            else if (prop.IsGenericType)
            {
                // check if not nullable object
                if (prop.GetGenericTypeDefinition() == typeof(TrnEnumCollection<>))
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
            TrnDtoMarkerAttribute ngtClass = (TrnDtoMarkerAttribute)propertyItem.GetCustomAttribute(typeof(TrnDtoMarkerAttribute), false);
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

        private string GetNamePath(TrnDtoMarkerTarget currentPlugin, Type propertyItem)
        {
            TrnDtoMarkerAttribute attr = (TrnDtoMarkerAttribute)propertyItem.GetCustomAttribute(typeof(TrnDtoMarkerAttribute), false);

            if (!DTOClasses[currentPlugin].Exists(ele => ele.ClassName == GetNameObject(propertyItem)))
            {
                if (attr != null && attr.Target == currentPlugin)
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

        private string GetStringPath(TrnDtoMarkerAttribute attr, TrnDtoMarkerTarget currentPlugin, Type propertyItem, bool forceGen)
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

        private string GetFunctionAdapter(TrnDtoMarkerTarget currentPlugin, Type propertyType)
        {
            string nameObj = GetNameObject(propertyType);

            if (propertyType == typeof(DateTime))
            {
                return "toDate";
            }
            else if (nameObj == "TrnEnum")
            {
                return "toTrnEnum";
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
                case "timespan": // TODO(Gabriele): is it ok to manage a timespan as a string ? currently it's like this...
                    type = "string";
                    break;
                case "datetime":
                    type = "Date";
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


}
