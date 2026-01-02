using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Xml.Linq;

namespace Terranova.CrossPlatform.Core.Abstractions;

[ExcludeFromCodeCoverage]
public static class XmlExtensions
{
    public static bool HasElementsWithNamespace(this string xml, string ns)
    {
        var xmlTree = XElement.Parse(xml);
        var items = xmlTree.HasElementsWithNamespace(ns);
        return items;
    }

    public static bool HasElementsWithNamespace(this XElement xmlTree, string ns)
    {
        return xmlTree.DescendantsAndSelf().Any(el => el.Name.Namespace == ns
                                                    || el.Attributes().Any(a => !a.IsNamespaceDeclaration && a.Name.Namespace == ns));
    }
}