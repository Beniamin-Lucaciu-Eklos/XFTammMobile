using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using Terranova.AspNetCore.Abstractions;
using Terranova.AspNetCore.Data;
using Terranova.AspNetCore.EIP;
using Xunit.Abstractions;

namespace Terranova.CrossPlatform.Core.TEIPA.Testing.Extensions;

/// <summary>
/// Provides extension methods for mocking services in tests.
/// </summary>
public static class TrnMocksExtensions
{
    /// <summary>
    /// Mocks the test logger.
    /// </summary>
    /// <param name="builder">The fakes builder.</param>
    /// <param name="logger">The test output helper for logging.</param>
    /// <returns>The updated fakes builder.</returns>
    public static TrnFakesBuilder MockTestLogger(this TrnFakesBuilder builder, ITestOutputHelper logger)
    {
        builder.Services.Replace(ServiceDescriptor.Scoped(sp => logger));
        return builder;
    }

    /// <summary>
    /// Mocks the connection configuration for the specified database context.
    /// </summary>
    /// <typeparam name="TDbContext">The type of the database context.</typeparam>
    /// <param name="builder">The fakes builder.</param>
    /// <param name="connectionString">The function to get the connection string.</param>
    /// <param name="providerType">The function to get the provider type.</param>
    /// <returns>The updated fakes builder.</returns>
    public static TrnFakesBuilder MockConnectionConfig<TDbContext>(this TrnFakesBuilder builder,
                                                                    Func<string> connectionString,
                                                                    Func<ProviderType?> providerType)
        where TDbContext : IDbContext
    {
        return builder.MockConnectionConfig<TDbContext>(mock =>
        {
            mock.SetupGet(x => x.ConnectionString).Returns(connectionString);
            mock.SetupGet(x => x.ProviderType).Returns(providerType);
        });
    }

    /// <summary>
    /// Mocks the connection configuration for the specified database context.
    /// </summary>
    /// <typeparam name="TDbContext">The type of the database context.</typeparam>
    /// <param name="builder">The fakes builder.</param>
    /// <param name="setup">The action to setup the mock.</param>
    /// <returns>The updated fakes builder.</returns>
    public static TrnFakesBuilder MockConnectionConfig<TDbContext>(this TrnFakesBuilder builder,
                                                                    Action<Mock<IDbConnectionConfig<TDbContext>>> setup)
        where TDbContext : IDbContext
    {
        builder.Services.Replace(ServiceDescriptor.Scoped(sp =>
        {
            var mock = new Mock<IDbConnectionConfig<TDbContext>>();

            mock.SetupGet(x => x.MarsEnabled).Returns(false);
            mock.SetupGet(x => x.EncryptionEnabled).Returns(false);

            setup(mock);

            return mock.Object;
        }));

        return builder;
    }

    /// <summary>
    /// Mocks the user context with the specified user name.
    /// </summary>
    /// <param name="builder">The fakes builder.</param>
    /// <param name="name">The user name.</param>
    /// <returns>The updated fakes builder.</returns>
    public static TrnFakesBuilder MockUser(this TrnFakesBuilder builder, string name)
    {
        return builder.MockUser(mock =>
        {
            mock.Setup(x => x.GetUserCode()).Returns(name);
            mock.Setup(x => x.GetUsername()).Returns(name);
        });
    }

    /// <summary>
    /// Mocks the user context with the specified setup action.
    /// </summary>
    /// <param name="builder">The fakes builder.</param>
    /// <param name="setup">The action to setup the mock.</param>
    /// <returns>The updated fakes builder.</returns>
    public static TrnFakesBuilder MockUser(this TrnFakesBuilder builder, Action<Mock<IEIPUserContext>> setup)
    {
        builder.Services.Replace(ServiceDescriptor.Scoped(sp =>
        {
            var mock = new Mock<IEIPUserContext>();

            setup(mock);

            return mock.Object;
        }));

        return builder;
    }

    /// <summary>
    /// Mocks the mode context for the specified database context.
    /// </summary>
    /// <typeparam name="TDbContext">The type of the database context.</typeparam>
    /// <param name="builder">The fakes builder.</param>
    /// <param name="mode">The function to get the mode.</param>
    /// <param name="idn">The function to get the IDN.</param>
    /// <returns>The updated fakes builder.</returns>
    public static TrnFakesBuilder MockModeContext<TDbContext>(this TrnFakesBuilder builder, Func<string> mode, Func<string> idn)
        where TDbContext : IDbContext
    {
        return builder.MockModeContext<TDbContext>(setup =>
        {
            setup.SetupGet(x => x.Mode).Returns(mode);
            setup.SetupGet(x => x.IDN).Returns(idn);
            setup.Setup(x => x.GetDbContextIDN<TDbContext>()).Returns(idn);
        });
    }

    /// <summary>
    /// Mocks the mode context with the specified setup action.
    /// </summary>
    /// <typeparam name="TDbContext">The type of the database context.</typeparam>
    /// <param name="builder">The fakes builder.</param>
    /// <param name="setup">The action to setup the mock.</param>
    /// <returns>The updated fakes builder.</returns>
    public static TrnFakesBuilder MockModeContext<TDbContext>(this TrnFakesBuilder builder, Action<Mock<IModeContext>> setup)
        where TDbContext : IDbContext
    {
        builder.Services.Replace(ServiceDescriptor.Scoped(sp =>
        {
            var mock = new Mock<IModeContext>();

            setup(mock);

            return mock.Object;
        }));

        return builder;
    }

    /// <summary>
    /// Mocks the date time provider with the specified setup action.
    /// </summary>
    /// <param name="builder">The fakes builder.</param>
    /// <param name="setup">The action to setup the mock.</param>
    /// <returns>The updated fakes builder.</returns>
    public static TrnFakesBuilder MockDateTimeProvider(this TrnFakesBuilder builder, Action<Mock<IEIPDateTimeProvider>> setup = null)
    {
        builder.Services.Replace(ServiceDescriptor.Scoped(sp =>
        {
            var mock = new Mock<IEIPDateTimeProvider>();

            var now = DateTime.Now;
            mock.SetupGet(x => x.Now).Returns(now);
            mock.SetupGet(x => x.UtcNow).Returns(now);

            setup?.Invoke(mock);

            return mock.Object;
        }));

        return builder;
    }
}
