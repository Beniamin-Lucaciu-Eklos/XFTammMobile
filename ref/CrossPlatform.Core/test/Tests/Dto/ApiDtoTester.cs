using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Xunit;

namespace Terranova.CrossPlatform.Core.Tests.Dto
{
    public class ApiDtoTester
    {
        private const int MaxDtoCountForTests = 20000;

        private class FatherDtoReduced
        {
            public string Id { get; set; }
        }

        [Fact]
        public void TestInsensitiveDeserialization()
        {
            var camelCaseSettings = TrnDtoSettings.Default;

            List<FatherDto> dtoItems = SampleDtoEntities.BuildNestedObjectsCollection(2);
            TrnDtoCollection apiDtoItems = dtoItems.FilterPropertiesMany(camelCaseSettings);
            string json = apiDtoItems.SerializeAsJson(camelCaseSettings.Json);

            List<FatherDto> deserializedDtoItems;

            deserializedDtoItems = json.DeserializeJson<List<FatherDto>>(TrnJsonSettings.Legacy);
            Assert.Equal(dtoItems[1].Child.Nephew.Details.Id, deserializedDtoItems[1].Child.Nephew.Details.Id);

            deserializedDtoItems = json.DeserializeJson<List<FatherDto>>(TrnJsonSettings.Default);
            Assert.Equal(dtoItems[1].Child.Nephew.Details.Id, deserializedDtoItems[1].Child.Nephew.Details.Id);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void TestDtoCollectionSerialization(bool ignoreCasing)
        {
            var dtoSettings = ignoreCasing ? TrnDtoSettings.Legacy : TrnDtoSettings.Default;

            List<FatherDto> dtoItems = SampleDtoEntities.BuildNestedObjectsCollection(2);
            TrnDtoCollection apiDtoItems = dtoItems.FilterPropertiesMany(dtoSettings);
            string json = apiDtoItems.SerializeAsJson(dtoSettings.Json);
            TrnDtoCollection deserializedApiDtoItems = json.DeserializeJson<TrnDtoCollection>(dtoSettings.Json);
            List<FatherDtoReduced> reduced = deserializedApiDtoItems.ConvertTo<List<FatherDtoReduced>>();

            Assert.NotNull(reduced[1].Id);
            Assert.True(ignoreCasing ? json.IndexOf("\"Id\"") > 0 : json.IndexOf("\"id\"") > 0);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void TestDtoWithDesiredPropertiesMany(bool ignoreCasing)
        {
            var dtoSettings = ignoreCasing ? TrnDtoSettings.Legacy : TrnDtoSettings.Default;

            List<FatherDto> dtoItems = SampleDtoEntities.BuildNestedObjectsCollection(MaxDtoCountForTests);

            List<TrnPropertyInfo> properties = new List<TrnPropertyInfo>();

            //Add first a property of a Dto
            properties.Add(new TrnPropertyInfo("details.language", "language"));
            //Require all properties of a previously partially processed Dto
            properties.Add(new TrnPropertyInfo("details", "details"));

            //Require all properties of Dto
            properties.Add(new TrnPropertyInfo("child.nephew", "nephew"));
            //Require a property of an previously entirely processed Dto
            properties.Add(new TrnPropertyInfo("child.nephew.detailsasenumerable", "detailsasenumerable"));

            //Require an inexistent property 
            properties.Add(new TrnPropertyInfo("child.nephew.inexistent.language", "language"));

            //Require a property of an enumerable
            properties.Add(new TrnPropertyInfo("child.nephew.detailsasenumerable.language", "language"));

            //Require a not mapped root property
            properties.Add(new TrnPropertyInfo("ExcludedChild", "ExcludedChild"));

            //Require a not mapped child property
            properties.Add(new TrnPropertyInfo("child.nephew.ExcludedChild", "ExcludedChild"));

            //Require a root property
            properties.Add(new TrnPropertyInfo("id", "id"));

            //Require child property
            properties.Add(new TrnPropertyInfo("child.details.id", "id"));

            var apiDtoItems = dtoItems.FilterPropertiesMany(properties, dtoSettings);

            string json = apiDtoItems.SerializeAsJson(dtoSettings.Json);
            var nullFather = apiDtoItems[0].ConvertTo<FatherDto>();
            var secondFather = apiDtoItems[1].ConvertTo<FatherDto>();
            var secondApiDtoChild = (TrnDto)apiDtoItems[1]["Child"];
            var secondApiDtoNephew = (TrnDto)secondApiDtoChild["Nephew"];
            List<DetailsDto> secondNephewDetailsAsEnumerable = (List<DetailsDto>)secondApiDtoNephew["DetailsAsEnumerable"];

            Assert.Null(nullFather.Id);
            Assert.Null(nullFather.Child.Id);
            Assert.Null(nullFather.Details.Id);

            Assert.Equal(secondFather.Child.Nephew.Id, dtoItems[1].Child.Nephew.Id);
            Assert.Null(secondFather.Child.Nephew.ExcludedChild);
            Assert.Equal(2, secondFather.Child.Nephew.DetailsAsEnumerable.Count);
            Assert.Equal(secondNephewDetailsAsEnumerable[0].Language, secondFather.Child.Nephew.DetailsAsEnumerable[0].Language);
            Assert.False(secondApiDtoNephew.ContainsKey("inexistent"));

            Assert.Equal(secondFather.Id, dtoItems[1].Id);
            Assert.Equal(secondFather.Details.Language, dtoItems[1].Details.Language);
            Assert.Null(secondFather.ExcludedChild);
            Assert.Null(secondFather.Child.ExcludedChild);
            Assert.Equal(secondFather.Child.Details.Id, dtoItems[1].Child.Details.Id);

            Assert.True(ignoreCasing ? json.IndexOf("\"Id\"") > 0 : json.IndexOf("\"id\"") > 0);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void TestDtoWithAllPropertiesMany(bool ignoreCasing)
        {
            var dtoSettings = ignoreCasing ? TrnDtoSettings.Legacy : TrnDtoSettings.Default;

            List<FatherDto> dtoItems = SampleDtoEntities.BuildNestedObjectsCollection(MaxDtoCountForTests);

            var apiDtoItems = dtoItems.FilterPropertiesMany(dtoSettings);

            string json = apiDtoItems.SerializeAsJson(dtoSettings.Json);
            var nullFather = apiDtoItems[0].ConvertTo<FatherDto>();
            var secondFather = apiDtoItems[1].ConvertTo<FatherDto>();
            var secondApiDtoChild = (TrnDto)apiDtoItems[1]["Child"];
            var secondApiDtoNephew = (TrnDto)secondApiDtoChild["Nephew"];
            List<DetailsDto> secondNephewDetailsAsEnumerable = (List<DetailsDto>)secondApiDtoNephew["DetailsAsEnumerable"];

            Assert.Null(nullFather.Id);
            Assert.Null(nullFather.Child.Id);
            Assert.Null(nullFather.Details.Id);

            Assert.Equal(secondFather.Child.Nephew.Id, dtoItems[1].Child.Nephew.Id);
            Assert.Null(secondFather.Child.Nephew.ExcludedChild);
            Assert.Equal(2, secondFather.Child.Nephew.DetailsAsEnumerable.Count);
            Assert.Equal(secondFather.Child.Nephew.DetailsAsEnumerable[0].Language, secondNephewDetailsAsEnumerable[0].Language);
            Assert.False(secondApiDtoNephew.ContainsKey("inexistent"));

            Assert.Equal(secondFather.Id, dtoItems[1].Id);
            Assert.Equal(secondFather.Details.Language, dtoItems[1].Details.Language);
            Assert.Null(secondFather.ExcludedChild);
            Assert.Null(secondFather.Child.ExcludedChild);
            Assert.Equal(secondFather.Child.Details.Id, dtoItems[1].Child.Details.Id);
            Assert.Equal(secondFather.Child.Details.Language, dtoItems[1].Child.Details.Language);
            Assert.True(ignoreCasing ? json.IndexOf("\"Id\"") > 0 : json.IndexOf("\"id\"") > 0);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void TestFlattenDtoWithDesiredPropertiesMany(bool ignoreCasing)
        {
            var dtoSettings = ignoreCasing ? TrnDtoSettings.Legacy : TrnDtoSettings.Default;

            List<FatherDto> dtoItems = SampleDtoEntities.BuildNestedObjectsCollection(MaxDtoCountForTests);

            List<TrnPropertyInfo> properties = new List<TrnPropertyInfo>();

            //Add first a property of a Dto
            properties.Add(new TrnPropertyInfo("details.language", "language"));
            //Require all properties of a previously partially processed Dto
            properties.Add(new TrnPropertyInfo("details", "details"));

            //Require all properties of Dto
            properties.Add(new TrnPropertyInfo("child.nephew", "nephew"));
            //Require a property of an previously entirely processed Dto
            properties.Add(new TrnPropertyInfo("child.nephew.detailsasenumerable", "detailsasenumerable"));

            //Require an inexistent property 
            properties.Add(new TrnPropertyInfo("child.nephew.inexistent.language", "language"));

            //Require a property of an enumerable
            properties.Add(new TrnPropertyInfo("child.nephew.detailsasenumerable.language", "language"));

            //Require a not mapped root property
            properties.Add(new TrnPropertyInfo("ExcludedChild", "ExcludedChild"));

            //Require a not mapped child property
            properties.Add(new TrnPropertyInfo("child.nephew.ExcludedChild", "ExcludedChild"));

            //Require a root property
            properties.Add(new TrnPropertyInfo("id", "id"));

            //Require child property
            properties.Add(new TrnPropertyInfo("child.details.id", "id"));

            TrnDtoCollection apiDtoItems = dtoItems.FlatFilterPropertiesMany(properties, dtoSettings);
            string json = apiDtoItems.SerializeAsJson(dtoSettings.Json);
            TrnDto nullItem = apiDtoItems[0];
            var validItem = apiDtoItems[1];

            foreach (var member in nullItem)
            {
                Assert.Null(member.Value);
            }

            Assert.Equal(validItem.Count, apiDtoItems.Properties.Count());

            Assert.NotNull(apiDtoItems.GetMemberByPathName(validItem, "details.id").Key);
            Assert.NotNull(apiDtoItems.GetMemberByPathName(validItem, "details.language").Key);
            Assert.NotNull(apiDtoItems.GetMemberByPathName(validItem, "child.nephew.id").Key);
            Assert.NotNull(apiDtoItems.GetMemberByPathName(validItem, "child.nephew.detailsasenumerable").Key);
            Assert.NotNull(apiDtoItems.GetMemberByPathName(validItem, "child.nephew.details.id").Key);
            Assert.NotNull(apiDtoItems.GetMemberByPathName(validItem, "child.nephew.details.language").Key);
            Assert.NotNull(apiDtoItems.GetMemberByPathName(validItem, "id").Key);
            Assert.NotNull(apiDtoItems.GetMemberByPathName(validItem, "child.details.id").Key);
            Assert.True(ignoreCasing ? json.IndexOf("\"Details_Id\"") > 0 : json.IndexOf("\"details_Id\"") > 0);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void TestFlattenDtoWithAllPropertiesMany(bool ignoreCasing)
        {
            var dtoSettings = ignoreCasing ? TrnDtoSettings.Legacy : TrnDtoSettings.Default;

            List<FatherDto> dtoItems = SampleDtoEntities.BuildNestedObjectsCollection(MaxDtoCountForTests);

            TrnDtoCollection apiDtoItems = dtoItems.FlatFilterPropertiesMany(dtoSettings);
            string json = apiDtoItems.SerializeAsJson(dtoSettings.Json);

            TrnDto nullItem = apiDtoItems[0];

            var validItem = apiDtoItems[1];

            foreach (var member in nullItem)
            {
                Assert.Null(member.Value);
            }

            Assert.Equal(validItem.Count, apiDtoItems.Properties.Count());

            Assert.NotNull(apiDtoItems.GetMemberByPathName(validItem, "id").Key);
            Assert.NotNull(apiDtoItems.GetMemberByPathName(validItem, "details.id").Key);
            Assert.NotNull(apiDtoItems.GetMemberByPathName(validItem, "details.language").Key);
            Assert.NotNull(apiDtoItems.GetMemberByPathName(validItem, "child.id").Key);
            Assert.NotNull(apiDtoItems.GetMemberByPathName(validItem, "child.details.id").Key);
            Assert.NotNull(apiDtoItems.GetMemberByPathName(validItem, "child.details.language").Key);
            Assert.NotNull(apiDtoItems.GetMemberByPathName(validItem, "child.nephew.id").Key);
            Assert.NotNull(apiDtoItems.GetMemberByPathName(validItem, "child.nephew.detailsasenumerable").Key);
            Assert.NotNull(apiDtoItems.GetMemberByPathName(validItem, "child.nephew.details.id").Key);
            Assert.NotNull(apiDtoItems.GetMemberByPathName(validItem, "child.nephew.details.language").Key);

            Assert.True(ignoreCasing ? json.IndexOf("\"Details_Id\"") > 0 : json.IndexOf("\"details_Id\"") > 0);
        }
    }
}