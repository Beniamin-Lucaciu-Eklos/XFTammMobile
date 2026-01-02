using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xDEDx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests
{
    public abstract partial class MdmTester
    {
        protected void AssertObjectsEqual<T>(T first, T second)
        {
            try
            {
                Assert.True(first.Equivalent(second));
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
            }
        }

        protected void AssertTrue(bool? condition)
        {
            try
            {
                Assert.True(condition);
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
            }
        }

        protected void AssertTrue(bool condition)
        {
            try
            {
                Assert.True(condition);
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
            }
        }

        protected void AssertTrue(bool? condition, string userMessage)
        {
            try
            {
                Assert.True(condition, userMessage);
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
            }
        }

        protected void AssertTrue(bool condition, string userMessage)
        {
            try
            {
                Assert.True(condition, userMessage);
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
            }
        }

        public static CompanyV1 CreateAndEnableCompanyForContextUser(string idn, IMdmUnitOfWork uow)
        {
            var company = SampleDto.CreateSampleCompany(idn, uow);
            string idh = TrnModelKey.FromId<SINFOCKEY>(uow.Context.User.CompanyProfileId, uow.Encryptor).IDH;
            SINFOHDB.Create(new SINFOH { IDH = idh, IDN = idn }, uow);
            EnableCompanyForContextUser(company.Id, uow);
            return company;
        }

        public static void EnableCompanyForContextUser(string companyId, IMdmUnitOfWork uow)
        {
            string idn = TrnModelKey.FromId<SINFOKEY>(companyId, uow.Encryptor).IDN;
            SampleDto.CreateSampleOperatorAndLinkToCurrentAccount(idn, uow);
        }

        public static void CleanUpDbTables(IMdmUnitOfWork uow, params string[] tables)
        {
            if (!tables.IsNullOrEmpty())
            {
                var qb = uow.CreateQueryBuilder();

                foreach (var table in tables)
                {
                    qb.Append($@"delete from {table}");
                    //qb.Append($@"truncate table {table}");
                    qb.Execute();
                }
            }
        }

        public static void ActivateModule(IMdmUnitOfWork uow, string idn, string moduleCode)
        {
            if (!moduleCode.IsNullOrEmpty())
            {
                var qb = uow.CreateQueryBuilder();
                qb.Append($@"insert into CFGNEG(idn, param, valparam) values('{idn}','{moduleCode}','X')");
                qb.Execute();
            }
        }

        public static void InsertParam(IMdmUnitOfWork uow, string idn, string param, string paramValue)
        {
            var qb = uow.CreateQueryBuilder();
            qb.Append($@"delete from CFGNEG where idn='{idn}' and param='{param}';");
            qb.Append($@"insert into CFGNEG(idn, param, valparam) values('{idn}','{param}',{paramValue.GetParamValue()});");
            qb.Execute();
        }

        public void Validate(DateTime date1, DateTime date2, bool applyTimeValidation = true)
        {
            AssertTrue(date1.Year == date2.Year);
            AssertTrue(date1.Month == date2.Month);
            AssertTrue(date1.Day == date2.Day);
            if (applyTimeValidation)
            {
                AssertTrue(date1.Hour == date2.Hour);
                AssertTrue(date1.Minute == date2.Minute);
                AssertTrue(date1.Second == date2.Second);
            }
        }

        public void Validate(DateTime? date1, DateTime? date2, bool applyTimeValidation = true, string userMessage = default)
        {
            if (date1.HasValue)
            {
                AssertTrue(date1.Value.Year == date2.Value.Year, userMessage);
                AssertTrue(date1.Value.Month == date2.Value.Month, userMessage);
                AssertTrue(date1.Value.Day == date2.Value.Day, userMessage);
                if (applyTimeValidation)
                {
                    AssertTrue(date1.Value.Hour == date2.Value.Hour, userMessage);
                    AssertTrue(date1.Value.Minute == date2.Value.Minute, userMessage);
                    AssertTrue(date1.Value.Second == date2.Value.Second, userMessage);
                }
            }
            else
                AssertTrue(!date2.HasValue, userMessage);
        }

        public void Validate(string expectedValue, string value, string userMessage = default)
        {
            AssertTrue(expectedValue.IsNullOrEmpty() ? value.IsNullOrEmpty() : expectedValue == value, userMessage);
        }

        public void Validate(bool? expectedValue, bool? value, string userMessage = default)
        {
            AssertTrue(expectedValue.HasValue ? (value.HasValue && expectedValue.Value == value.Value) : !value.HasValue, userMessage);
        }

        public void Validate(uint? expectedValue, uint? value, string userMessage = default)
        {
            AssertTrue(expectedValue.HasValue ? (value.HasValue && expectedValue.Value == value.Value) : !value.HasValue, userMessage);
        }

        public void Validate(int? expectedValue, int? value, string userMessage = default)
        {
            AssertTrue(expectedValue.HasValue ? (value.HasValue && expectedValue.Value == value.Value) : !value.HasValue, userMessage);
        }

        public void Validate(byte[] expectedValue, byte[] value)
        {
            if (expectedValue == null)
                AssertTrue(value == null);
            else
            {
                AssertTrue(expectedValue.Length == value.Length);
                expectedValue.SequenceEqual(value);
            }
        }

        public void Validate(Guid? expectedValue, Guid? value, string userMessage = default)
        {
            AssertTrue(expectedValue.HasValue ? (value.HasValue && expectedValue.Value == value.Value) : !value.HasValue, userMessage);
        }

        protected List<M_EDED> GetEdedItems(IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            qb.Append("select * from M_EDED");

            List<M_EDED> items = qb.Search<M_EDED>();
            return items;
        }
    }
}
