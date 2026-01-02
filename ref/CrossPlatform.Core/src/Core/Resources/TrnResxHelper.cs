using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace Terranova.CrossPlatform.Core.Resources;

/// <summary>
/// Provides helper methods for comparing, sorting, and processing .resx resource files.
/// </summary>
public static class TrnResxHelper
{
    private const string ResxDataElementName = "data";
    private const string ResxDataAttributeName = "name";

    /// <summary>
    /// Compares two .resx files and identifies missing data items in each file.
    /// </summary>
    /// <param name="firstPathFileName">The path to the first .resx file.</param>
    /// <param name="secondPathFileName">The path to the second .resx file.</param>
    /// <returns>
    /// A <see cref="TammResxCompareResults"/> object containing the file names and lists of missing data names in each file.
    /// </returns>
    public static TrnResxCompareResults CompareResxData(string firstPathFileName, string secondPathFileName)
    {
        var outcome = new TrnResxCompareResults
        {
            FirstPathFileName = firstPathFileName,
            SecondPathFileName = secondPathFileName
        };

        using XmlReader streamFirst = XmlReader.Create(outcome.FirstPathFileName);
        XDocument docFirst = SortResx(XDocument.Load(streamFirst));

        using XmlReader streamSecond = XmlReader.Create(outcome.SecondPathFileName);
        XDocument docsecond = SortResx(XDocument.Load(streamSecond));

        var docFirstDataNames = docFirst.Root!.Elements(ResxDataElementName).Select(x => x.Attribute(ResxDataAttributeName)!.Value);
        var docSecondDataNames = docsecond.Root!.Elements(ResxDataElementName).Select(x => x.Attribute(ResxDataAttributeName)!.Value);

        outcome.MissingDataNamesInFirstResx.AddRange(docSecondDataNames.Except(docFirstDataNames));
        outcome.MissingDataNamesInSecondResx.AddRange(docFirstDataNames.Except(docSecondDataNames));

        return outcome;
    }

    /// <summary>
    /// Finds duplicate data name entries in a .resx file.
    /// </summary>
    /// <param name="pathFileName">The path to the .resx file to check for duplicates.</param>
    /// <returns>
    /// A list of duplicate data names found in the .resx file.
    /// </returns>
    public static List<string> FindDuplicates(string pathFileName)
    {
        using XmlReader sr = XmlReader.Create(pathFileName);
        XDocument doc = XDocument.Load(sr);

        var docDataNames = doc.Root!.Elements(ResxDataElementName).Select(x => x.Attribute(ResxDataAttributeName)!.Value);

        var duplicates = docDataNames.GroupBy(x => x).Where(x => x.Count() > 1).Select(x => x.Key).ToList();

        return duplicates;
    }

    /// <summary>
    /// Sorts a .resx file and creates a new ordered file. Optionally stretches the output for readability.
    /// </summary>
    /// <param name="originalPathFileNameToBeOrdered">The path to the existing, unordered .resx file.</param>
    /// <param name="orderedPathFileNameToCreate">The path to the new, ordered .resx file to create.</param>
    /// <param name="streched">If true, stretches the output for readability; otherwise, saves as standard XML.</param>
    public static void SortResxFile(string originalPathFileNameToBeOrdered, string orderedPathFileNameToCreate, bool streched)
    {
        using XmlReader streamOriginal = XmlReader.Create(originalPathFileNameToBeOrdered);

        XDocument doc = XDocument.Load(streamOriginal);
        XDocument sortedDoc = SortResx(doc);

        if (streched)
        {
            var fileContent = Stretch(sortedDoc);
            File.WriteAllText(orderedPathFileNameToCreate, fileContent, Encoding.UTF8);
        }
        else
        {
            sortedDoc.Save(orderedPathFileNameToCreate);
        }
    }

    /// <summary>
    /// Stretches the XML content of a .resx file for improved readability.
    /// </summary>
    /// <param name="document">The <see cref="XDocument"/> representing the .resx file.</param>
    /// <returns>
    /// A string containing the stretched XML content.
    /// </returns>
    private static string Stretch(XDocument document)
    {
        var writer = new StringBuilder();

        writer.AppendLine("<root>");

        string getRawUnescapedValue(string valueContent) => valueContent.Substring
        (
            valueContent.IndexOf('>') + 1,
            valueContent.LastIndexOf('<') - valueContent.IndexOf('>') - 1
        );

        foreach (var node in document.Root!.Nodes())
        {
            if (node is XElement el && el.Name == "data")
            {
                var name = el.Attribute("name")?.Value;
                var space = el.Attribute(XNamespace.Xml + "space")?.Value;

                var valueXml = el.Element("value")?.ToString(SaveOptions.DisableFormatting);

                var valueContent = getRawUnescapedValue(valueXml!);

                writer.Append($"  <data name=\"{name}\"");

                if (space is not null)
                    writer.Append($" xml:space=\"{space}\"");

                writer.AppendLine($"><value>{valueContent}</value></data>");
            }
            else
            {
                writer.AppendLine($"  {node.ToString(SaveOptions.DisableFormatting)}");
            }
        }

        writer.AppendLine("</root>");

        return writer.ToString();
    }

    /// <summary>
    /// Sorts the elements of a .resx file: comments, schema, resheader, assembly, metadata, and data elements by name attribute.
    /// </summary>
    /// <param name="resx">The <see cref="XDocument"/> representing the .resx file to sort.</param>
    /// <returns>
    /// A new <see cref="XDocument"/> with sorted elements.
    /// </returns>
    public static XDocument SortResx(XDocument resx)
    {
        return new XDocument(
        new XElement(resx.Root!.Name,
                from comment in resx.Root.Nodes() where comment.NodeType == XmlNodeType.Comment select comment,
                from schema in resx.Root.Elements() where schema.Name.LocalName == "schema" select schema,
            from resheader in resx.Root.Elements("resheader") orderby (string?)resheader.Attribute(ResxDataAttributeName) select resheader,
            from assembly in resx.Root.Elements("assembly") orderby (string?)assembly.Attribute(ResxDataAttributeName) select assembly,
            from metadata in resx.Root.Elements("metadata") orderby (string?)metadata.Attribute(ResxDataAttributeName) select metadata,
            from data in resx.Root.Elements(ResxDataElementName) orderby (string?)data.Attribute(ResxDataAttributeName) select data
            )
        );
    }
}
