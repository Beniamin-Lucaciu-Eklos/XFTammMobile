using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwResources;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Resources.V1;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.Repositories
{
    [Collection(NonParallelCollection)]
    public class SwResourcesV1RESXRepositoryTest : MdmNonParallelTester
    {
        [Theory]
        [InlineData("Day_Sunday")]
        public void SwResourcesV1RESXRepository_Load(string key)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                TrnSwResourceV1 item = new SwResourcesV1RESXRepository() { UnitOfWork = uow }.Load(uow.Encryptor.Encrypt(key));
                Assert.False(item == null || item.Key != key);
            }
        }

        [Theory]
        [InlineData("Messages")]
        public void SwResourcesV1RESXRepository_SearchResourceSetKey(string resourceSetKey)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var filters = new TrnSwResourceV1Filters()
                {
                    ResourceSetKey = new TrnStringArrayFilter(resourceSetKey),
                    Language = new TrnEnumArrayFilter<TrnLanguage>(uow.Context.User.LanguageTag.ToTrnLanguageOrDefault())
                };

                var settings = new TrnSearchSettingsV1();

                List<TrnSwResourceV1> items = new SwResourcesV1RESXRepository() { UnitOfWork = uow }.Search(filters, settings);

                Assert.True(items != null);

                foreach (TrnSwResourceV1 swResource in items)
                    Assert.True(swResource.ResourceSetKey == resourceSetKey);
            }
        }

        [Theory]
        [InlineData("Messages", "Account")]
        public void SwResourcesV1RESXRepository_SearchResourceKeyEqualAndResourceSetKey(string resourceSetKey, string resourceKey)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var filters = new TrnSwResourceV1Filters()
                {
                    Key = new TrnStringFilter(resourceKey),
                    ResourceSetKey = new TrnStringArrayFilter(resourceSetKey),
                    Language = new TrnEnumArrayFilter<TrnLanguage>(uow.Context.User.LanguageTag.ToTrnLanguageOrDefault())
                };

                var settings = new TrnSearchSettingsV1();

                List<TrnSwResourceV1> items = new SwResourcesV1RESXRepository() { UnitOfWork = uow }.Search(filters, settings);

                Assert.True(ValidateResources(items, resourceKey, TrnFilterMode.Equal, resourceSetKey));
            }
        }

        [Theory]
        [InlineData("Enumerations", "AlarmSeverity_")]
        public void SwResourcesV1RESXRepository_SearchResourceKeyStartWithAndResourceSetKey(string resourceSetKey, string resourceKey)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var filters = new TrnSwResourceV1Filters()
                {
                    Key = new TrnStringFilter(resourceKey),
                    ResourceSetKey = new TrnStringArrayFilter(resourceSetKey),
                    Language = new TrnEnumArrayFilter<TrnLanguage>(uow.Context.User.LanguageTag.ToTrnLanguageOrDefault())
                };
                filters.Key.Mode = TrnFilterMode.StartsWith;

                var settings = new TrnSearchSettingsV1();

                List<TrnSwResourceV1> items = new SwResourcesV1RESXRepository() { UnitOfWork = uow }.Search(filters, settings);

                Assert.True(ValidateResources(items, resourceKey, TrnFilterMode.StartsWith, resourceSetKey));
            }
        }

        [Theory]
        [InlineData("Enumerations", "Error")]
        public void SwResourcesV1RESXRepository_SearchResourceKeyEndsWithAndResourceSetKey(string resourceSetKey, string resourceKey)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var filters = new TrnSwResourceV1Filters()
                {
                    Key = new TrnStringFilter(resourceKey),
                    ResourceSetKey = new TrnStringArrayFilter(resourceSetKey),
                    Language = new TrnEnumArrayFilter<TrnLanguage>(uow.Context.User.LanguageTag.ToTrnLanguageOrDefault())
                };
                filters.Key.Mode = TrnFilterMode.EndsWith;

                var settings = new TrnSearchSettingsV1();

                List<TrnSwResourceV1> items = new SwResourcesV1RESXRepository() { UnitOfWork = uow }.Search(filters, settings);

                Assert.True(ValidateResources(items, resourceKey, TrnFilterMode.EndsWith, resourceSetKey));
            }
        }

        [Theory]
        [InlineData("Enumerations", "Error")]
        public void SwResourcesV1RESXRepository_SearchResourceKeyLikeAndResourceSetKey(string resourceSetKey, string resourceKey)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var filters = new TrnSwResourceV1Filters()
                {
                    Key = new TrnStringFilter(resourceKey),
                    ResourceSetKey = new TrnStringArrayFilter(resourceSetKey),
                    Language = new TrnEnumArrayFilter<TrnLanguage>(uow.Context.User.LanguageTag.ToTrnLanguageOrDefault())
                };
                filters.Key.Mode = TrnFilterMode.Like;

                var settings = new TrnSearchSettingsV1();

                List<TrnSwResourceV1> items = new SwResourcesV1RESXRepository() { UnitOfWork = uow }.Search(filters, settings);

                Assert.True(ValidateResources(items, resourceKey, TrnFilterMode.Like, resourceSetKey));
            }
        }

        [Theory]
        [InlineData("Day_Sunday")]
        public void SwResourcesV1RESXRepository_SearchResourceKeyEqual(string resourceKey)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var filters = new TrnSwResourceV1Filters()
                {
                    Key = new TrnStringFilter(resourceKey),
                    Language = new TrnEnumArrayFilter<TrnLanguage>(uow.Context.User.LanguageTag.ToTrnLanguageOrDefault())
                };

                var settings = new TrnSearchSettingsV1();

                List<TrnSwResourceV1> items = new SwResourcesV1RESXRepository() { UnitOfWork = uow }.Search(filters, settings);

                Assert.True(ValidateResources(items, resourceKey, TrnFilterMode.Equal));
            }
        }

        [Theory]
        [InlineData("AlarmSeverity_")]
        public void SwResourcesV1RESXRepository_SearchResourceKeyStartWith(string resourceKey)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var filters = new TrnSwResourceV1Filters()
                {
                    Key = new TrnStringFilter(resourceKey),
                    Language = new TrnEnumArrayFilter<TrnLanguage>(uow.Context.User.LanguageTag.ToTrnLanguageOrDefault())
                };
                filters.Key.Mode = TrnFilterMode.StartsWith;

                var settings = new TrnSearchSettingsV1();

                List<TrnSwResourceV1> items = new SwResourcesV1RESXRepository() { UnitOfWork = uow }.Search(filters, settings);

                Assert.True(ValidateResources(items, resourceKey, TrnFilterMode.StartsWith));
            }
        }

        [Theory]
        [InlineData("Error")]
        public void SwResourcesV1RESXRepository_SearchResourceKeyEndsWith(string resourceKey)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var filters = new TrnSwResourceV1Filters()
                {
                    Key = new TrnStringFilter(resourceKey),
                    Language = new TrnEnumArrayFilter<TrnLanguage>(uow.Context.User.LanguageTag.ToTrnLanguageOrDefault())
                };
                filters.Key.Mode = TrnFilterMode.EndsWith;

                var settings = new TrnSearchSettingsV1();

                List<TrnSwResourceV1> items = new SwResourcesV1RESXRepository() { UnitOfWork = uow }.Search(filters, settings);

                Assert.True(ValidateResources(items, resourceKey, TrnFilterMode.EndsWith));
            }
        }

        [Theory]
        [InlineData("Action")]
        public void SwResourcesV1RESXRepository_SearchResourceKeyLike(string resourceKey)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var filters = new TrnSwResourceV1Filters()
                {
                    Key = new TrnStringFilter(resourceKey),
                    Language = new TrnEnumArrayFilter<TrnLanguage>(uow.Context.User.LanguageTag.ToTrnLanguageOrDefault())
                };
                filters.Key.Mode = TrnFilterMode.Like;

                var settings = new TrnSearchSettingsV1();

                List<TrnSwResourceV1> items = new SwResourcesV1RESXRepository() { UnitOfWork = uow }.Search(filters, settings);

                Assert.True(ValidateResources(items, resourceKey, TrnFilterMode.Like));
            }
        }

        [Theory]
        [InlineData("Enumerations", "Action")]
        public void SwResourcesV1RESXRepository_SearchResourceKeyLikeTwoLanguages(string resourceSetKey, string resourceKey)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var filters = new TrnSwResourceV1Filters()
                {
                    Key = new TrnStringFilter(resourceKey),
                    Language = new TrnEnumArrayFilter<TrnLanguage>(TrnLanguage.IT, TrnLanguage.EN)
                };
                filters.Key.Mode = TrnFilterMode.Like;

                var settings = new TrnSearchSettingsV1();

                List<TrnSwResourceV1> items = new SwResourcesV1RESXRepository() { UnitOfWork = uow }.Search(filters, settings);

                Assert.True(items != null);

                bool itExists = false;
                bool enExists = false;
                foreach (TrnSwResourceV1 swResource in items)
                {
                    Assert.False(swResource.ResourceSetKey != resourceSetKey || !swResource.Key.Contains(resourceKey));

                    if (!itExists && swResource.Language == TrnLanguage.IT)
                        itExists = true;
                    else if (!enExists && swResource.Language == TrnLanguage.EN)
                        enExists = true;

                    if (itExists && enExists)
                        break;
                }

                Assert.True(itExists && enExists);
            }
        }

        private bool ValidateResources(List<TrnSwResourceV1> items, string resourceKey, TrnFilterMode filterMode, string resourceSetKey = null)
        {
            bool isValid = true;

            if (items == null)
                isValid = false;
            else
            {
                foreach (TrnSwResourceV1 swResource in items)
                {
                    if (!string.IsNullOrEmpty(resourceSetKey) && swResource.ResourceSetKey != resourceSetKey)
                    {
                        isValid = false;
                        break;
                    }

                    switch (filterMode)
                    {
                        case TrnFilterMode.EndsWith:
                            if (!swResource.Key.EndsWith(resourceKey))
                                isValid = false;
                            break;

                        case TrnFilterMode.Like:
                            if (!swResource.Key.Contains(resourceKey))
                                isValid = false;
                            break;

                        case TrnFilterMode.StartsWith:
                            if (!swResource.Key.StartsWith(resourceKey))
                                isValid = false;
                            break;

                        default:
                        case TrnFilterMode.Equal:
                            if (swResource.Key != resourceKey)
                                isValid = false;
                            break;
                    }

                    if (!isValid)
                        break;
                }
            }

            return isValid;
        }
    }
}