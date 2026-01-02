using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Tests.Dto;
using Xunit;

namespace Terranova.CrossPlatform.Core.Tests.Serialization
{
    public partial class DtoSerializationTester
    {
        private class FatherDtoEx : FatherDto
        {
            public string ExtendedProperty { get; set; }
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void TestSerializePartialExtendedClasses(bool ignoreCasing)
        {
            var jsonSettings = ignoreCasing ? TrnJsonSettings.Legacy : TrnJsonSettings.Default;

            var father = new FatherDto()
            {
                Id = "id",
                Child = new ChildDto() { Id = "childId" }
            };

            string json = "{'Id':'id','Child':{'Id':'childId'}}";

            FatherDtoEx deserializedFatherEx = json.DeserializeJson<FatherDtoEx>(jsonSettings);
            Assert.Equal(father.Child.Id, deserializedFatherEx.Child.Id);
        }
    }
}