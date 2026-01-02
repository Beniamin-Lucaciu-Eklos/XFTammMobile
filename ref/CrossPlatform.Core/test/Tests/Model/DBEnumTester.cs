using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Xunit;

namespace Terranova.CrossPlatform.Core.Tests.Model
{
    public class DBEnumTester
    {
        [Fact]
        public void TestParseDbValue()
        {
            TrnEditMode? editMode;
            string dbValue;

            dbValue = "D";
            editMode = dbValue.TryParseDbValue<TrnEditMode>();
            Assert.Equal(TrnEditMode.Delete, editMode);

            dbValue = "X";
            editMode = dbValue.TryParseDbValue<TrnEditMode>();
            Assert.Null(editMode);
        }

        [Fact]
        public void TestParseAsEnum()
        {
            string enumConstant;

            enumConstant = "Delete";
            TrnEnum<TrnEditMode> trnEnumEditMode = enumConstant.ParseAsEnum<TrnEditMode>().Wrap();
            Assert.Equal(TrnEditMode.Delete, trnEnumEditMode.Value);

            enumConstant = "UndefinedEntry";
            TrnEnum<TrnEditMode> undefinedEntryTrnEnumEditMode = enumConstant.TryParseAsEnum<TrnEditMode>().Wrap();
            Assert.Null(undefinedEntryTrnEnumEditMode.Value);

            TrnEditMode? nullableEditMode = enumConstant.TryParseAsEnum<TrnEditMode>();
            Assert.Null(nullableEditMode);
        }
    }
}
