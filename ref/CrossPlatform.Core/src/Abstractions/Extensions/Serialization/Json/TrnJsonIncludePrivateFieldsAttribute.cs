using System;

namespace Terranova.CrossPlatform.Core.Abstractions;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
public class TrnJsonIncludePrivateFieldsAttribute : Attribute
{
}
