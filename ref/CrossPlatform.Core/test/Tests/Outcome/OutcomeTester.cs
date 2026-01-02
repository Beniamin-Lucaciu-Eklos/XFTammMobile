//using System;
//using System.Collections.Generic;
//using System.Text;
//using Terranova.CrossPlatform.Core.Abstractions.Data;
//using Xunit;

//namespace Terranova.CrossPlatform.Core.Tests.Outcome
//{
//    public class OutcomeTester
//    {
//        private class Base
//        {
//        }

//        private class Derived : Base
//        {
//        }

//        [Fact]
//        public void TestAsSuccess()
//        {
//            using (var uow = new UnitOfWorkForTests())
//            {
//                Derived d = new Derived();
//                TrnDataItemOutcome<Base> outcomeBase = d.AsSuccess<Base>("");


//            }
//        }
//    }
//}