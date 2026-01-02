using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Xunit;

namespace Terranova.CrossPlatform.Core.Tests.Extensions
{
    public partial class ExtensionsTester
    {
        [Fact]
        public void TestEnumExtensions()
        {
            var editMode = TrnEditMode.Create;
            var editModeDbValue = editMode.GetDbValue();

            Assert.Equal("C", editModeDbValue);

            var operation = TrnDataOperation.Delete;
            var operationDbValue = operation.GetDbValue();
            Assert.Equal("Delete", operationDbValue);
        }
    }
}