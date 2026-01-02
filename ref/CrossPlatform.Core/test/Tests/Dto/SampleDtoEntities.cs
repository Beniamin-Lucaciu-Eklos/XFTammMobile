using DBEnum;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.CrossPlatform.Core.Tests.Dto
{
    public static class SampleDtoEntities
    {
        public static List<FatherDto> BuildNestedObjectsCollection(int count)
        {
            List<FatherDto> dtoItems = new List<FatherDto>();

            FatherDto objForTestNulls = null;
            dtoItems.Add(objForTestNulls);

            for (int i = 1; i < count; i++)
            {
                dtoItems.Add(BuildNestedObjects(i));
            }

            return dtoItems;
        }

        public static FatherDto BuildNestedObjects(int index)
        {
            var father = new FatherDto()
            {
                Id = $"{index}",
                Details = new DetailsDto() { Id = $"{index}", Language = $"Father Details Language {index} 数据发送的操作" },
                ExcludedChild = new NonITrnDtoDetails() { Id = "Father Excluded Child Id" },
                Child = new ChildDto()
                {
                    Id = $"{index}",
                    Details = new DetailsDto() { Id = $"{index}", Language = $"Child Details Language {index} 数据发送的操作" },
                    ExcludedChild = new NonITrnDtoDetails() { Id = "Child Excluded Child Id" },
                    Nephew = new NephewDto()
                    {
                        Id = $"{index}",
                        Details = new DetailsDto() { Id = $"{index}", Language = $"Nephew Details Language {index} 数据发送的操作" },
                        DetailsAsEnumerable = new List<DetailsDto>(new DetailsDto[]
                        {
                            new DetailsDto() { Id = $"Nephew First DetailsAsEnumerable Id {index}", Language = $"Nephew First DetailsAsEnumerable Language {index}" },
                            new DetailsDto() { Id = $"Nephew Second DetailsAsEnumerable Id {index}", Language = $"Nephew Second DetailsAsEnumerable Language {index}" }
                        }),
                        ExcludedChild = new NonITrnDtoDetails() { Id = "Nephew Excluded Child Id" },
                    },
                },
            };

            return father;
        }
    }

    public enum SampleEnum
    {
        [DBValue("1")]
        First,

        [DBValue("2")]
        Second
    }

    public class FatherDto : ITrnDto
    {
        [TrnMap(TrnProperty.Id)]
        public string Id { get; set; }

        [TrnMap("Details")]
        public DetailsDto Details { get; set; }

        public NonITrnDtoDetails ExcludedChild { get; set; }

        [TrnMap("Child")]
        public ChildDto Child { get; set; }
    }

    public class ChildDto : ITrnDto
    {
        [TrnMap(TrnProperty.Id)]
        public string Id { get; set; }

        [TrnMap("Details")]
        public DetailsDto Details { get; set; }

        public NonITrnDtoDetails ExcludedChild { get; set; }

        [TrnMap("Nephew")]
        public NephewDto Nephew { get; set; }
    }

    public class NephewDto : ITrnDto
    {
        [TrnMap(TrnProperty.Id)]
        public string Id { get; set; }

        [TrnMap("Details")]
        public DetailsDto Details { get; set; }

        public NonITrnDtoDetails ExcludedChild { get; set; }

        [TrnMap("DetailsAsEnumerable")]
        public List<DetailsDto> DetailsAsEnumerable { get; set; }
    }

    public class DetailsDto : ITrnDto
    {
        [TrnMap(TrnProperty.Id)]
        public string Id { get; set; }

        [TrnMap(TrnProperty.Language)]
        public string Language { get; set; }
    }

    public class NonITrnDtoDetails
    {
        [TrnMap(TrnProperty.Id)]
        public string Id { get; set; }

        [TrnMap(TrnProperty.Language)]
        public string Language { get; set; }
    }
}