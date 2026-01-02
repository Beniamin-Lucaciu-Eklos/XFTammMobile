using Terranova.CrossPlatform.Core.Abstractions;
using Xunit;

namespace Terranova.CrossPlatform.Core.Tests
{
    public partial class ExtensionsTester
    {
        [Fact]
        public void TestAssemblyExtensions()
        {
            var assembly = this.GetType().Assembly;
            var assemblyPath = assembly.GetPath();
            var assemblyPathFileName = assembly.GetPathFileName();
            var assemblyFileName = assembly.GetFileName();

            Assert.Contains(assemblyPath, assemblyPathFileName);
            Assert.Contains(assemblyFileName, assemblyPathFileName);
        }
    }
}