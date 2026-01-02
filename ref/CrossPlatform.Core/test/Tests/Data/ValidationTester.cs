using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Xunit;

namespace Terranova.CrossPlatform.Core.Tests.Data
{
    public class ValidationTester
    {
        //TODO [CR]: add one test for each method in TrnValidationExtensions
        [Fact]
        public void TestInvalidModelKey()
        {
            SINFOC sinfoc = new SINFOC();
            Assert.Throws<TrnDataInvalidKeyException>(() => TrnValidation.Against.InvalidModelKey(sinfoc, null));
        }

        [Fact]
        public void TestInvalidKey()
        {
            SINFOC sinfoc = new SINFOC();
            Assert.Throws<TrnDataInvalidKeyException>(() => TrnValidation.Against.InvalidKey(sinfoc.IDH, null, null));
        }

        [Fact]
        public void TestNotFoundWithNullValue()
        {
            SINFOC sinfoc = null;
            Assert.Throws<TrnResourceNotFoundException>(() => TrnValidation.Against.NotFound(sinfoc));
        }

        [Fact]
        public void TestNotFoundWithCondition()
        {
            string[] values = { "1", "2", "3" };
            bool condition = !values.Contains("4");
            Assert.Throws<TrnResourceNotFoundException>(() => TrnValidation.Against.NotFound(condition));
        }

        [Fact]
        public void TestNotFoundWithStringNullValue()
        {
            string value = null;
            Assert.Throws<TrnResourceNotFoundException>(() => TrnValidation.Against.NotFound(value, null, null));
        }

        [Fact]
        public void TestNotFoundWithConditionLastMethod()
        {
            string[] values = { "1", "2", "3" };
            bool condition = !values.Contains("4");
            Assert.Throws<TrnResourceNotFoundException>(() => TrnValidation.Against.NotFound(condition, null, null));
        }

        [Fact]
        public void TestMissingParameterWithNullValue()
        {
            SINFOC sinfoc = null;
            Assert.Throws<TrnMissingParameterException>(
                () => TrnValidation.Against.MissingParameter(sinfoc, null, null));
        }

        [Fact]
        public void TestMissingParameterWithEmptyIenumerableSinfocs()
        {
            string[] values = new string[] { };
            Assert.Throws<TrnMissingParameterException>(
                () => TrnValidation.Against.MissingParameter(values.AsEnumerable(), null, null));
        }

        [Fact]
        public void TestMissingParameterWithEmptyIenumerableValues()
        {
            IEnumerable<string> values = new List<string>();
            Assert.Throws<TrnMissingParameterException>(
                () => TrnValidation.Against.MissingParameter(values, null, null));
        }

        [Fact]
        public void TestMissingParameterWithConditionEmptyIenumerableValues()
        {
            IEnumerable<string> values = new List<string>();
            Assert.Throws<TrnMissingParameterException>(
                () => TrnValidation.Against.MissingParameter(values.Count() == 0, null, null));
        }

        [Fact]
        public void TestWrongParameterWithCondition1()
        {
            SINFOC sinfoc = null;
            Assert.Throws<TrnWrongParameterException>(
                () => TrnValidation.Against.WrongParameter(sinfoc is null, null, null));
        }

        [Fact]
        public void TestWrongParameterWithCondition2()
        {
            SINFOC sinfoc = null;
            Assert.Throws<TrnWrongParameterException>(
                () => TrnValidation.Against.WrongParameter(sinfoc is null, null, null, null, null));
        }
    }

    public class SINFOCKEY : TrnModelKey
    {
        public const string Code = "SINFOCKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// ID Hierarchy
        /// </summary>
        public string IDH { get; set; }

        protected override string[] GetKeys()
        {
            return KeyToString(IDH).EnvelopInArray();
        }

        public override void MapKeys(string[] keys)
        {
            IDH = ToStringKey(keys[0]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDH);
        }
    }

    public class SINFOC : SINFOCKEY, ITrnModel
    {
        /// <summary>
        /// Hierarchy description
        /// </summary>
        public string DHIE { get; set; }

        ///// <summary>
        ///// CompanyProfile Type: O=Owner, H=CompanyProfile, C=Company
        ///// </summary>
        //public MdmCompanyProfileKind TYCO { get; set; }
    }
}