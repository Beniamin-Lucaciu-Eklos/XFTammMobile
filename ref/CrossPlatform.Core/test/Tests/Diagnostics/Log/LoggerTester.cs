using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Tests.App;
using Terranova.CrossPlatform.Core.Tests.Diagnostics.Log.CustomProvider;
using Xunit;

namespace Terranova.CrossPlatform.Core.Tests.Log;

public class LoggerTester : Tester
{
    [Fact]
    public void CustomLogger()
    {
        var appBuilder = new AppBuilderStub();

        var json =
@"{
  ""Logging"": {
    ""LogLevel"": {
      ""Microsoft"": ""Information""
    }
  }
}";

        appBuilder.Configuration.AddJsonStream(json.ToStream());

        appBuilder.Logging.AddColorConsoleLogger(configuration =>
        {
            // Replace warning value from appsettings.json of "Cyan"
            configuration.LogLevelToColorMap[LogLevel.Warning] = ConsoleColor.DarkCyan;
            // Replace warning value from appsettings.json of "Red"
            configuration.LogLevelToColorMap[LogLevel.Error] = ConsoleColor.DarkRed;
        });


        var application = appBuilder.Build();

        var logger = application.Services.GetRequiredService<ILogger<LoggerTester>>();
        logger.LogDebug(1, "Does this line get hit?");    // Not logged
        logger.LogInformation(3, "Nothing to see here."); // Logs in ConsoleColor.DarkGreen
        logger.LogWarning(5, "Warning... that was odd."); // Logs in ConsoleColor.DarkCyan
        logger.LogError(7, "Oops, there was an error.");  // Logs in ConsoleColor.DarkRed
        logger.LogTrace(5, "== 120.");                    // Not logged






    }

    [Fact]
    public void TestTags()
    {
        TestTagsWithGenerics<LoggerTester>();
    }

    private void TestTagsWithGenerics<T>()
    {
        //var logger = Application.Services.GetRequiredService<ITrnLogger>();

        //var tags = new string[] { "TMK", "342213424", "ENELWS" };
        //string expectedMethodPrefix = $"[{TrnSeparators.LogMethodPrefix}{nameof(LoggerTester)}.{nameof(TestTagsWithGenerics)}]";
        //string expectedTagPrefix = $"[{TrnSeparators.LogTagPrefix}{tags[0]}{TrnSeparators.ValuesSeparator}{TrnSeparators.LogTagPrefix}{tags[1]}{TrnSeparators.ValuesSeparator}{TrnSeparators.LogTagPrefix}{tags[2]}]";

        //string message = "Message";
        //string expected = $"{expectedMethodPrefix} {expectedTagPrefix} {message}";

        //Assert.Equal(expected, logger.WriteTrace(message, tags));
        //Assert.Equal(expected, logger.WriteDebug(message, tags));
        //Assert.Equal(expected, logger.WriteInfo(message, tags));
        //Assert.Equal(expected, logger.WriteWarning(message, tags));
        //Assert.Equal(expected, logger.WriteError(message, tags));

        //message = "Exception message";
        //var exception = new ArgumentException(message);
        //var exceptionName = exception.GetType().FullName;
        //try
        //{
        //    throw exception;
        //}
        //catch (Exception ex)
        //{
        //    expected = $"{expectedMethodPrefix} {expectedTagPrefix} {exceptionName}";
        //    logger.WriteWarning(ex, tags);
        //    Assert.True(logger.LastMessage.StartsWith(expected)
        //                && logger.LastMessage.Contains(message));

        //    expected = $"{expectedMethodPrefix} {expectedTagPrefix} Additional{Environment.NewLine}{exceptionName}:";
        //    logger.WriteError(ex, "Additional", tags);
        //    Assert.True(logger.LastMessage.StartsWith(expected)
        //                && logger.LastMessage.Contains(message)
        //                && logger.LastMessage.Contains("Additional"));

        //    expected = message;
        //    Assert.Contains(expected, logger.WriteError(ex));
        //}
    }
}