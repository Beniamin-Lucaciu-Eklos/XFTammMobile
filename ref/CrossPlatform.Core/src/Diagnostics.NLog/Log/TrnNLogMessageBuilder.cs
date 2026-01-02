using NLog.Targets;
using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.CrossPlatform.Core.Diagnostics.NLog
{
    [ExcludeFromCodeCoverage]
    public class TrnNLogMessageBuilder : TrnLogMessageBuilder
    {
        public TrnNLogMessageBuilder(ITrnResourcesService resources)
        {
            Use(resources);
        }

        public override string NormalizeNewLineCharacters(string message)
        {
            message = message?.Replace(Environment.NewLine, LineEndingMode.CRLF.NewLineCharacters);
            return message;
        }
    }
}
