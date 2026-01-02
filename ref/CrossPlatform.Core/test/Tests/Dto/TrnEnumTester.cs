//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using Terranova.CrossPlatform.Core.Abstractions;
//using Xunit;

//namespace Terranova.CrossPlatform.Core.Tests.Dto
//{
//    public class TrnEnumTester
//    {
//        [Fact]
//        public void TestEnumDefinedValue()
//        {
//            TrnLanguage? nullableLanguage = null;
//            TrnLanguage language = TrnLanguage.IT;
//            TrnEnum<TrnLanguage> trnEnum = null;

//            Assert.False(nullableLanguage.HasDefinedValue());

//            nullableLanguage = TrnLanguage.EN;
//            Assert.True(nullableLanguage.HasDefinedValue());

//            language = (TrnLanguage)int.MaxValue;
//            Assert.False(language.HasDefinedValue());

//            Assert.False(trnEnum.HasDefinedValue());
//            trnEnum = TrnLanguage.ZH.Wrap();
//            Assert.True(trnEnum.HasDefinedValue());
//        }

//        [Fact]
//        public void TestTrnEnum()
//        {
//            using (var uow = new UnitOfWorkForTests())
//            {
//                SampleEnum? nullableEnum = null;
//                SampleEnum firstEnumValue = SampleEnum.First;

//                TrnEnum<SampleEnum> nullEnum = null;

//                var teWithDefaultDescription = firstEnumValue.Wrap();

//                string customDescription = "Custom Description";
//                var teWithCustomDescription = firstEnumValue.Wrap(customDescription);
//                var teWithResourceDescription = firstEnumValue.Wrap(uow.Context);

//                Assert.True(nullableEnum.Wrap().Description() is null);
//                Assert.True(nullableEnum.Wrap(uow.Context).Description() is null);

//                Assert.False(nullEnum.HasValue());

//                Assert.Null(nullableEnum = nullEnum);

//                Assert.Equal(teWithDefaultDescription.IfNull(() => SampleEnum.First).ToString(), teWithDefaultDescription.Description());
//                Assert.Equal(customDescription, teWithCustomDescription.Description());
//                Assert.Equal(uow.Resources.GetConstantResource(teWithResourceDescription.IfNull(() => SampleEnum.First), uow.Context.User.GetCultureInfo()),
//                                teWithResourceDescription.Description());
//            }
//        }
//    }
//}
