using System;
using System.Collections.Generic;
using System.IO;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Resources;
using Xunit;

namespace TammMobile.Tests.Shared.Resources
{
    public class ResourcesTester
    {
        private static readonly List<string> ResourcePathfileNames = new List<string>
        {
            @"..\..\..\..\..\src\TammMobile.Resources\Client\Resources.resx",
            @"..\..\..\..\..\src\TammMobile.Resources\Client\Resources.it.resx",
            @"..\..\..\..\..\src\TammMobile.Resources\Client\Resources.en.resx",
            @"..\..\..\..\..\src\TammMobile.Resources\Client\Resources.es.resx"
        };

        [Fact]
        public void ReorderResx()
        {
            Action<string, string> reorder = (resxPathFileName, orderedResxPathFileName) =>
            {
                TrnResxHelper.SortResxFile(resxPathFileName, orderedResxPathFileName, false);
                File.Copy(orderedResxPathFileName, resxPathFileName, overwrite: true);
                File.Delete(orderedResxPathFileName);
            };

            for (int i = 0; i < ResourcePathfileNames.Count; i++)
            {
                reorder(ResourcePathfileNames[i], $"{ResourcePathfileNames[i]}.sorted");
            }
        }

        [Fact]
        public void ResxMismatch()
        {
            for (int i = 1; i < ResourcePathfileNames.Count; i++)
        {
                var results = TrnResxHelper.CompareResxData(ResourcePathfileNames[0], ResourcePathfileNames[i]);

                Assert.True(results.MissingDataNamesInFirstResx.Count == 0,
                            results.MissingDataNamesInFirstResx.SafeJoin(" - "));
                Assert.True(results.MissingDataNamesInSecondResx.Count == 0,
                            results.MissingDataNamesInSecondResx.SafeJoin(" - "));
            }
        }

        [Fact]
        public void ResxDuplicates()
        {
            void checkForDuplicates(string resxPathFileName)
            {
                List<string> duplicates = TrnResxHelper.FindDuplicates(resxPathFileName);
                Assert.True(duplicates.Count == 0, $"Duplicates in {resxPathFileName}: {duplicates.ValueToString()}");
            }

            for (int i = 0; i < ResourcePathfileNames.Count; i++)
            {
                checkForDuplicates(ResourcePathfileNames[i]);
            }
        }
    }
}
