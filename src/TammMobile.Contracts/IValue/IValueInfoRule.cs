//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;

//namespace TammMobile.Contracts.IValue
//{
//    public interface IValueInfoRule
//    {
//        IValueInfo PropertyValue { get; }
//        string PropertyName { get; }
//        string BrokenDescription { get; }
//        IValueInfoBehavior Behavior { get; }
//        bool IsWarning { get; }
//        bool IsDelayedValidation { get; }
//        ValueInfoValidationResult LastResults { get; }
//        ValueInfoValidationResult Validate();

//        IValueInfoRule UseBrokenDescription(string brokenDescription);
//        IValueInfoRule UseBrokenDescription(Func<string> brokenDescription);

//        IValueInfoRule UseAsWarning();
//        IValueInfoRule UseAsWarningIf(bool condition);
//        IValueInfoRule UseDelayedValidation(bool value);

//        IValueInfoRule When(Func<bool> criteria);
//        IValueInfoRule WhenIsNullOrWhiteSpace();
//        IValueInfoRule WhenNot(Func<bool> criteria);
//        IValueInfoRule ExceptWhen(Func<bool> criteria);
//        IValueInfoRule ExceptWhenNot(Func<bool> criteria);
        
//        IValueInfoRule OnBehavior(Action<IValueInfoBehavior> behavior);
//    }

//    public interface IValueInfoRule<TProperty> : IValueInfoRule
//        where TProperty : IValueInfo
//    {
//        new TProperty PropertyValue { get; }

//    }
//}
