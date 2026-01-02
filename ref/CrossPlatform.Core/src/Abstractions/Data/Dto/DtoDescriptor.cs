using System;
using System.Collections.Generic;
using System.Linq;

namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    internal class DtoDescriptor
    {
        private DtoDescriptor(MappedProperty mp, DtoDescriptor parent)
        {
            Property = mp;
            _rootProperties = new List<MappedProperty>();
            Children = new List<DtoDescriptor>();
            Parent = parent;
        }

        /// <summary>
        /// Create
        /// </summary>
        /// <typeparam name="T">ITrnDto T</typeparam>
        /// <param name="withAllMappedProperties">bool withAllMappedProperties</param>
        /// <returns>DtoDescriptor</returns>
        public static DtoDescriptor Create<T>(bool withAllMappedProperties)
            where T : ITrnDto
        {
            return Create(new MappedProperty<T>(), withAllMappedProperties, null, null);
        }

        /// <summary>
        /// Create
        /// </summary>
        /// <typeparam name="T">ITrnDto T</typeparam>
        /// <param name="properties">IEnumerable TrnPropertyInfo properties</param>
        /// <returns>DtoDescriptor</returns>
        public static DtoDescriptor Create<T>(IEnumerable<TrnPropertyInfo> properties)
            where T : ITrnDto
        {
            return Create(new MappedProperty<T>(), false, properties, null);
        }

        /// <summary>
        /// Create
        /// </summary>
        /// <param name="mp">MappedProperty mp</param>
        /// <param name="withAllMappedProperties">withAllMappedProperties</param>
        /// <param name="parent">DtoDescriptor parent</param>
        /// <returns>DtoDescriptor</returns>
        public static DtoDescriptor Create(MappedProperty mp, bool withAllMappedProperties, DtoDescriptor parent)
        {
            return Create(mp, withAllMappedProperties, null, parent);
        }

        private static DtoDescriptor Create(MappedProperty mp, bool withAllMappedProperties, IEnumerable<TrnPropertyInfo> properties, DtoDescriptor parent)
        {
            var descriptor = new DtoDescriptor(mp, parent);

            if (withAllMappedProperties)
            {
                DescribeAllMappedProperties(descriptor);
            }
            else if (properties is not null)
            {
                DescribeProperties(properties, descriptor);
            }

            return descriptor;
        }

        private static void DescribeAllMappedProperties(DtoDescriptor descriptor)
        {
            foreach (var property in descriptor.Property.Properties)
            {
                UpdatePropertyPathName(property, descriptor);

                if (property.IsDto)
                {
                    DtoDescriptor child = Create(property, true, descriptor);
                    descriptor.Children.Add(child);
                }
                else
                {
                    descriptor._rootProperties.Add(property);
                }
            }
        }

        private static void DescribeProperties(IEnumerable<TrnPropertyInfo> properties, DtoDescriptor descriptor)
        {
            foreach (var property in properties)
            {
                descriptor.DescribeProperty(property);
            }
        }

        private void DescribeProperty(TrnPropertyInfo property)
        {
            if (property.PathNameElements.Count() == 1)
            {
                DescribeRootProperty(property, this);
            }
            else
            {
                DescribeNestedProperty(property);
            }
        }

        private static MappedProperty DescribeRootProperty(TrnPropertyInfo property, DtoDescriptor descriptor)
        {
            MappedProperty mp = descriptor.Property.Properties.FindByName(property.Name);
            if (mp is not null)
            {
                if (mp.IsDto)
                {
                    DescribePropertyAsDto(mp, descriptor);
                }
                else
                {
                    var existing = descriptor.FindRootProperty(property.PathName);

                    if (existing is not null)
                    {
                        mp = existing;
                    }
                    else
                    {
                        existing = descriptor.FindChildProperty(property.PathName);

                        if (existing is not null)
                        {
                            mp = existing;
                        }
                        else
                        {
                            UpdatePropertyPathName(mp, descriptor);
                            mp.ChangeText(property.Text, property.TypeFormat);

                            descriptor._rootProperties.Add(mp);
                        }
                    }
                }
            }

            return mp;
        }

        private MappedProperty DescribeNestedProperty(TrnPropertyInfo property)
        {
            MappedProperty mp = null;

            var builder = new DtoDescriptorTreeBuilder(property, this);
            builder.DoIt();

            if (builder.IsValid)
            {
                mp = builder.LeafDescriptor.Property.Properties.FindByName(property.Name);
                if (mp is not null)
                {
                    if (mp.IsDto)
                    {
                        DescribePropertyAsDto(mp, builder.LeafDescriptor);
                    }
                    else if ((mp = DescribeRootProperty(property, builder.LeafDescriptor)) is null)
                    {
                        builder.Undo();
                    }
                }
            }

            return mp;
        }

        private static void DescribePropertyAsDto(MappedProperty mp, DtoDescriptor descriptor)
        {
            RemoveIncoherentChildIfAny(mp.Name, descriptor);

            UpdatePropertyPathName(mp, descriptor);
            descriptor.Children.Add(Create(mp, true, descriptor));
        }

        private List<string> GetAllPropertyNamesInTree()
        {
            return GetAllRootPropertiesInTree().Select(x => x.Name).ToList();
        }

        /// <summary>
        /// GetAllRootPropertiesInTree
        /// </summary>
        /// <returns>List MappedProperty </returns>
        public List<MappedProperty> GetAllRootPropertiesInTree()
        {
            return GetAllRootPropertiesInTree(this);
        }

        private static List<MappedProperty> GetAllRootPropertiesInTree(DtoDescriptor descriptor)
        {
            List<MappedProperty> properties = new List<MappedProperty>(descriptor.RootProperties);

            foreach (var child in descriptor.Children)
            {
                properties.AddRange(GetAllRootPropertiesInTree(child));
            }

            return properties;
        }

        /// <summary>
        /// FindRootProperty
        /// </summary>
        /// <param name="pathName">string pathName</param>
        /// <returns>MappedProperty</returns>
        public MappedProperty FindRootProperty(string pathName)
        {
            return FindRootProperty(pathName, this);
        }

        private static MappedProperty FindRootProperty(string pathName, DtoDescriptor descriptor)
        {
            var property = descriptor.RootProperties.FirstOrDefault(x => x.PathName.SafeEqualsIgnoreCase(pathName));
            return property;
        }

        /// <summary>
        /// FindPropertyInTree
        /// </summary>
        /// <param name="pathName">string pathName</param>
        /// <returns>Tuple MappedProperty, DtoDescriptor</returns>
        public Tuple<MappedProperty, DtoDescriptor> FindPropertyInTree(string pathName)
        {
            var tp = FindPropertyInTree(pathName, this);
            return tp;
        }

        private static Tuple<MappedProperty, DtoDescriptor> FindPropertyInTree(string pathName, DtoDescriptor root)
        {
            Tuple<MappedProperty, DtoDescriptor> tp = null;

            var mp = FindRootProperty(pathName, root);

            if (mp is not null)
            {
                tp = new Tuple<MappedProperty, DtoDescriptor>(mp, root);
            }
            else
            {
                mp = FindChildProperty(pathName, root);

                if (mp is not null)
                {
                    tp = new Tuple<MappedProperty, DtoDescriptor>(mp, root);
                }
                else
                {
                    foreach (var child in root.Children)
                    {
                        tp = FindPropertyInTree(pathName, child);
                        if (tp is not null)
                            break;
                    }
                }
            }

            return tp;
        }

        private static void RemoveIncoherentChildIfAny(string dtoName, DtoDescriptor parent)
        {
            RemoveChildIfAny(dtoName, parent);
        }

        /// <summary>
        /// FindChildProperty
        /// </summary>
        /// <param name="pathName">string pathName</param>
        /// <returns>MappedProperty</returns>
        public MappedProperty FindChildProperty(string pathName)
        {
            return FindChildProperty(pathName, this);
        }

        private static MappedProperty FindChildProperty(string pathName, DtoDescriptor descriptor)
        {
            var mp = descriptor.Children.FirstOrDefault(x => x.Property.PathName.SafeEqualsIgnoreCase(pathName))?.Property;
            return mp;
        }

        /// <summary>
        /// FindChild
        /// </summary>
        /// <param name="dtoName">string dtoName</param>
        /// <returns>DtoDescriptor</returns>
        public DtoDescriptor FindChild(string dtoName)
        {
            return FindChild(dtoName, Children);
        }

        private static DtoDescriptor FindChild(string dtoName, List<DtoDescriptor> children)
        {
            var child = children.Find(x => x.Property.Name.SafeEqualsIgnoreCase(dtoName));
            return child;
        }

        /// <summary>
        /// FindChildInTree
        /// </summary>
        /// <param name="pathName">string pathName</param>
        /// <returns>DtoDescriptor</returns>
        public DtoDescriptor FindChildInTree(string pathName)
        {
            return FindChildInTree(pathName, this);
        }

        private static DtoDescriptor FindChildInTree(string pathName, DtoDescriptor parent)
        {
            DtoDescriptor foundChild = null;

            if (parent.Property.PathName.SafeEqualsIgnoreCase(pathName))
            {
                foundChild = parent;
            }
            else
            {
                foreach (var child in parent.Children)
                {
                    var nephew = FindChildInTree(pathName, child);
                    if (nephew is not null)
                    {
                        foundChild = nephew;
                        break;
                    }
                }
            }

            return foundChild;
        }

        /// <summary>
        /// AddChildIfMatch
        /// </summary>
        /// <param name="dtoName">string dtoName</param>
        /// <returns>DtoDescriptor</returns>
        public DtoDescriptor AddChildIfMatch(string dtoName)
        {
            DtoDescriptor child = null;

            var mp = Property.Properties.FindByName(dtoName);
            if (mp is not null && mp.IsDto)
            {
                UpdatePropertyPathName(mp, this);

                child = Create(mp, false, this);
                Children.Add(child);
            }

            return child;
        }

        private static void RemoveChildIfAny(string dtoName, DtoDescriptor parent)
        {
            var child = parent.FindChild(dtoName);
            if (child is not null)
                parent.Children.Remove(child);
        }

        /// <summary>
        /// GetValue
        /// </summary>
        /// <param name="dto">ITrnDto dto</param>
        /// <returns>ITrnDto</returns>
        public ITrnDto GetValue(ITrnDto dto)
        {
            ITrnDto value = (ITrnDto)Property.GetValue(dto);
            return value;
        }

        private static void UpdatePropertyPathName(MappedProperty mp, DtoDescriptor descriptor)
        {
            string path = BuildPath(descriptor);
            string pathName = BuildPropertyPathName(path, mp.Name);

            mp.ChangePathName(pathName, mp.Name, descriptor.GetRootParent().GetAllPropertyNamesInTree());
        }

        private static string BuildPropertyPathName(string path, string name)
        {
            string pathName = !path.IsNullOrWhiteSpace() ? $"{path}{TrnSeparators.PropertyPathSeparator}{name}" : name;
            return pathName;
        }

        private static string BuildPath(DtoDescriptor descriptor)
        {
            string path = descriptor.Property.Name;

            if (descriptor.Parent is not null)
            {
                var parentPathName = BuildPath(descriptor.Parent);
                if (!parentPathName.IsNullOrWhiteSpace())
                    path = $"{parentPathName}{TrnSeparators.PropertyPathSeparator}{path}";
            }

            return path;
        }

        private DtoDescriptor GetRootParent()
        {
            var rootDescriptor = Parent?.GetRootParent() ?? this;
            return rootDescriptor;
        }

        /// <summary>
        /// Parent
        /// </summary>
        public DtoDescriptor Parent { get; private set; }

        /// <summary>
        /// Property
        /// </summary>
        public MappedProperty Property { get; private set; }

        private readonly List<MappedProperty> _rootProperties;

        /// <summary>
        /// RootProperties
        /// </summary>
        public IEnumerable<MappedProperty> RootProperties => _rootProperties;

        /// <summary>
        /// Children
        /// </summary>
        public List<DtoDescriptor> Children { get; private set; }

        /// <summary>
        /// ToString
        /// </summary>
        /// <returns>Property.PathName:{Property.PathNameValue}|RootProperties:{RootProperties.Count}|Children:{Children.Count}</returns>
        public override string ToString()
        {
            return new TrnStringBuilder()
                .Add(nameof(Property.PathName), Property.PathName)
                .Add(nameof(RootProperties), RootProperties.Count())
                .Add(nameof(Children), Children.Count);
        }
    }
}