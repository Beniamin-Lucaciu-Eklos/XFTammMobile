# Terranova.CrossPlatform.Core
### Cross-platform Units Of Work, Services, Repositories and Extensions

# Release Notes

<!------------------TEMPLATE-----------------
### X.X.X.0 (YYYY-MM-DD)
###### Dependencies: TerranovaORM X.X.X
___


- [Added|Changed|Removed|Fixed] Description
-------------------------------------------->
### X.X.X.0 (YYYY-MM-DD)
###### Dependencies: TerranovaORM 1.62.27
[Added] StringByteHelper from SAC
[Added] DateTime extensions to manage IANA time zones
[Added] String array in bundle dictionary
[Added] New methods in TrnBundle
[Fixed] TrnUnauthorizedResourceException message


### 4.1.1.0 (2025-04-04)
###### Dependencies: TerranovaORM 1.62.27
[Added] Extensions
[Changed] Flag dictionary serialization

### 4.1.0.0 (2025-01-28)
###### Dependencies: TerranovaORM 1.62.27
[Changed] Update to TerranovaORM 1.62.27
[Changed] Update Microsoft Extensions to version 8.0.0
[Changed] Use Microsoft Dependency Injection
[Added] Options pattern
[Added] TUF Logger adapter
[Added] Serialization with System.Text.Json 
[Added] Custom exceptions
[Added] New Extensions

### 2.2.7.0 (2024-11-12)
###### Dependencies: TerranovaORM 1.61.11 , EIP 6.2.0.0 
[Added] TrnSwFeatureKind values (X,M,T)

### 2.2.6.0 (2024-09-24)
###### Dependencies: TerranovaORM 1.61.11 , EIP 6.2.0.0 
[Added] Type attribute to the metrics

### 2.2.5.0 (2024-09-16)
###### Dependencies: TerranovaORM 1.61.11 , EIP 6.2.0.0 
[Fixed] Ensure disposing transaction even if lazy is not created

### 2.2.4.0 (2024-09-04)
###### Dependencies: TerranovaORM 1.61.11 , EIP 6.2.0.0 
[Changed] Ensure .NET 4.7.2 target 

### 2.2.3.2 (2024-09-02)
###### Dependencies: TerranovaORM 1.61.11 , EIP 6.2.0.0 
[Changed] Added health structures for diagnostics

### 2.2.3.1 (2024-09-02)
###### Dependencies: TerranovaORM 1.61.11 , EIP 6.2.0.0 
[Changed] Reduced the timestamp of telemetry data up to minutes, to aggregate measurements of the same minute

### 2.2.3.0 (2024-06-11)
###### Dependencies: TerranovaORM 1.61.11 , EIP 6.2.0.0 
[Fixed] Ensuring UnitOfWork dispose
[Changed] C# 10

### 2.2.2.0 (2024-04-02)
###### Dependencies: TerranovaORM 1.61.11 , EIP 6.2.0.0 
- [Added] Sorting and comparing Resx files

### 2.2.1.0 (2023-12-22)
###### Dependencies: TerranovaORM 1.61.11 , EIP 6.2.0.0 
- [Added] Trim to schema name

### 2.2.0.0 (2023-12-20)
###### Dependencies: TerranovaORM 1.61.11 , EIP 6.2.0.0 
- [Changed] Align with TUFramework libraries

### 2.1.2.0 (2023-12-20)
###### Dependencies: TerranovaORM 1.61.11 , EIP 6.2.0.0 
- [Fixed] Oracle concatenation operator in Like expressions
- [Added] Oracle current session schema 

### 2.1.1.0 (2023-12-06)
###### Dependencies: TerranovaORM 1.61.11
- [Added] Trace

### 2.1.0.0 (2023-11-14)
###### Dependencies: TerranovaORM 1.61.11
- [Added] OpenTelemetry
- [Fixed] Oracle QueryBuilder

### 2.0.13.0 (2023-06-13)
###### Dependencies: TerranovaORM 1.61.11
- [Changed] Rename methods

### 2.0.12.0 (2023-06-13)
###### Dependencies: TerranovaORM 1.61.11
- [Changed] More accuracy in DaylightSaving helper methods

### 2.0.11.0 (2023-06-01)
###### Dependencies: TerranovaORM 1.61.11
- [Changed] Undo alignment to TerranovaORM 1.62.4

### 2.0.9.0 (2023-05-31)
###### Dependencies: TerranovaORM 1.62.4
- [Changed] Align to TerranovaORM 1.62.4

### 2.0.6.0 (2023-10-11)
###### Dependencies: TerranovaORM 1.61.11
- [Added] DNS server identity in WCF client settings

### 2.0.5.0 (2023-03-10)
###### Dependencies: TerranovaORM 1.61.11
- [Added] TrnSeparator

### 2.0.4.0 (2023-02-16)
###### Dependencies: TerranovaORM 1.61.11
- [Added] Temporary DI Registration
- [Changed] WSValue attribute now is HesProtocol attribute 

### 2.0.3.0 (2023-02-08)
###### Dependencies: TerranovaORM 1.61.11
- [Added] EIP legacy logging libraries in NuGet package

### 2.0.2.0 (2023-01-27)
###### Dependencies: TerranovaORM 1.61.11
- [Added] Manage dynamic reports

### 2.0.1.0 (2022-12-21)
###### Dependencies: TerranovaORM 1.61.11
- [Added] TrnDbDateTime to manage DateTime types to strings according to the chosen format (column length)

### 2.0.0.0 (2022-12-15)
###### Dependencies: TerranovaORM 1.61.11
- [Changed] Target Framework from .NET 4.6 to .NET 4.7.2

### 1.0.38.0 (2022-12-01)
###### Dependencies: TerranovaORM 1.61.11
- [Changed ] TerranovaORM target version to 1.61.11

### 1.0.37.0 (2022-11-03)
###### Dependencies: TerranovaORM 1.61.3
- [Added] Unity libraries to be able implement DI

### 1.0.36.0 (2022-10-05)
###### Dependencies: TerranovaORM 1.61.3
- [Added] Implemented TrnLongArrayFilter, TrnDoubleArrayFilter, TrnFloatArrayFilter

### 1.0.35.0 (2022-10-04)
###### Dependencies: TerranovaORM 1.61.3
- [Added] Implemented TrnIntArrayFilter

### 1.0.34.0 (2022-09-30)
###### Dependencies: TerranovaORM 1.61.3
- [Added] TrnProperty
- [Added] Implemented StartWidth and EndWith in TrnDbQueryBuilder.Filters.Clauses

### 1.0.33.0 (2022-08-24)
###### Dependencies: TerranovaORM 1.61.3
- [Added] TrnProperty

### 1.0.32.0 (2022-08-22)
###### Dependencies: TerranovaORM 1.61.3
- [Added] Extension Method for Massive Import Keys

### 1.0.31.0 (2022-05-06)
###### Dependencies: TerranovaORM 1.61.3
- [Added] DateTime helper: from TrnTimeZone to TimeZoneInfo and vice versa

### 1.0.30.0 (2022-05-03)
###### Dependencies: TerranovaORM 1.61.3
- [Fixed] Fix on logging calling method
- [Added] Continuous Integration 

### 1.0.29.0 (2022-04-14)
###### Dependencies: TerranovaORM 1.61.3
- [Fixed] Fix on logging calling method

### 1.0.28.0 (2022-04-13)
###### Dependencies: TerranovaORM 1.61.3
- [Added] DateTime Extensions

### 1.0.27.1 (2022-04-11)
###### Dependencies: TerranovaORM 1.61.3
- [Changed] Logging enhancements


### 1.0.27.0 (2022-04-08)
###### Dependencies: TerranovaORM 1.61.3
- [Added] TrnWhenDoneActionAsync

### 1.0.26.0 (2022-04-04)
###### Dependencies: TerranovaORM 1.61.3
- [Added] Calling method name in all logs
- [Added] Trace Log with flow name 
- [Changed] Align to TerranovaORM 1.61.3

### 1.0.25.0 (2022-03-22)
###### Dependencies: TerranovaORM 1.61.1
- [Changed] Byte Extensions
- [Changed] TrnFlagDictionary enhancements

### 1.0.24.0 (2022-03-03)
###### Dependencies: TerranovaORM 1.61.1
- [Changed] All data related exceptions centralized management
- [Changed] Align to TerranovaORM 1.61.1

### 1.0.23.0 (2022-03-02)
###### Dependencies: TerranovaORM 1.60.11
- [Added] Added db data provider timeout exception

### 1.0.22.0 (2022-02-18)
###### Dependencies: TerranovaORM 1.60.11
- [Changed] Align to TerranovaORM 1.60.11
- [Changed] Align to DevOps 3.6.1

### 1.0.21.0 (2022-01-28)
- [Added] DateTime Extensions added

### 1.0.20.0 (2022-01-14)
- [Added] TrnValidatedNotNullAttribute added for SonarQube false positive
- [Added] String Extensions added

### 1.0.19.0 (2021-12-22)
- [Fixed] NullOrEmptyExcludedResolver for generics

### 1.0.18.0 (2021-12-21)
- [Added] Constants

### 1.0.17.0 (2021-12-08)
- [Changed] Directory structure changed to avoid too long paths

### 1.0.16.0 (2021-11-30)
- [Changed] Align to TerranovaORM 1.60.6.217
- [Added] DevOps configuration

### 1.0.15.0 (2021-11-04)
- [Added] TimeSpan conversion in Json serialization

### 1.0.14.0 (2021-10-29)
- [Fixed] Query Builder last parameters
- [Added] CI Scripts with json configuration file

### 1.0.13.0 (2021-10-21)
- [Added] TrnEnum to Objects extensions

### 1.0.12.0 (2021-10-20)
- [Fixed] Objects extensions

### 1.0.11.0 (2021-10-20)
- [Changed] DateTime and objects extensions

### 1.0.10.0 (2021-10-13)
- [Added] Dependencies to Terranova.Logging

### 1.0.9.0 (2021-10-12)
- [Added] TrnLazyWeakReference

### 1.0.8.0 (2021-10-04)
- [Added] AsyncLock
- [Changed] Build scripts for Continuous Integration
- [Added] Context interfaces and factories for Dependency Injection
- [Fixed] Dependency Injection automatic registration
- [Fixed] async/await pattern
- [Added] Task class enhancements
- [Added] Non reentrant executor for UI commands
- [Changed] Disposing pattern
- [Added] Logger delegate to redirect output
- [Added] Structured log entry
- [Changed] Version class with Major, Minor, Build and Revision
- [Fixed] Using CultureInfo properties instead of current thread properties
- [Added] DateTime, Enumerable, Exceptions, String extensions
- [Changed] Timeouts as TimeSpan
- [Fixed] Serialization extensions
- [Fixed] QueryBuilder Search nested parameter
- [Added] QueryBuilder methods for database schema added
- [Added] QueryBuilder CancellationToken for asynchronous operations
- [Added] QueryBuilder Last parameters used
- [Changed] Align to TerranovaORM 1.60.6.214
- [Added] User class enhancements
- [Added] HttpMessageHandler for cross-platform HttpClient
- [Added] WCF Client Message inspector
- [Added] WebApi repository
- [Added] Cross-platform service
- [Added] Cross-platform dictionary (Bundle)
- [Changed] Jose-JWT package not available on .NET Standard because it is not compatible with Android

### 1.0.7.0 (2021-08-06)
- [Removed] ITrnErrorOutcome to avoid serialization failure when used as type parameter
- [Fixed] HttpClient: manage serialization exceptions as client instead of server exceptions

### 1.0.6.0 (2021-05-25)
- [Added] TrnProperty

### 1.0.5.0 (2021-03-29)
- [Changed] Build scripts
- [Changed] TrnTask
- [Changed] Manage broken connections
- [Changed] TerranovaORM version: 1.60.6.203

### 1.0.4.0 (2021-01-18)
- [Added] Formattable value in Property Info 
- [Changed] EIP Platform 4.0.2.0

### 1.0.3.9 (2020-11-26)
- [Added] Greater and Lesser filter mode
- [Fixed] Compute effective Outcome items' count

### 1.0.3.8 (2020-10-22)
- [Fixed] Enum search filter

### 1.0.3.7 (2020-10-21)
- [Added] Extensions

### 1.0.3.6 (2020-09-11)
- [Added] Extensions
- [Changed] Build scripts
- [Changed] TerranovaORM version: 1.60.6.116
- [Changed] Timeout management in HttpClient
- [Fixed] WebApi repository
- [Fixed] Background operations by TrnTask

### 1.0.3.5 (2020-08-26)
- [Added] Xml Extensions

### 1.0.3.4 (2020-08-26)
- [Modified] Align version

### 1.0.3.3 (2020-08-24)
- [Fixed] Build scripts 

### 1.0.3.2 (2020-08-05)
- [Fixed] String builder 
- [Change] TrnFilter: FromValue and ToValue are now serializable to be used in the body of a Http Post method
 
### 1.0.3.0 (2020-07-08)
- [Changed] Version alignment 

### 1.0.1.0 (2020-06-19)
- [Fixed] Apply the right mapper behaviour when getting connections from EIP too
- [Changed] EIP Platform 3.0.9.1

### 1.0.0.9-prerelease (2020-06-16)
- [Fixed] Nested transactions
- [Fixed] Dependency resolver
- [Changed] TerranovaORM version: 1.60.6.114

### 1.0.0.8 (2020-06-11)
- [Added] DateTimeZoneHandling in Json serialization
- [Fixed] Json serialization With method

### 1.0.0.7 (2020-06-01)
- [Changed] References to EIP.Common .NET 4.6 assemblies
- [Changed] TerranovaORM.SQLite is not compatible with .NET 4.6, so now compiles against .NET Standard only
- [Changed] Contexts with generics
- [Added] Dependency injection container 
- [Added] New string extensions
- [Added] Application interface for cross-platform
- [Added] Error resolver available also for .NET Standard target
- [Added] Application version informations
- [Added] StoragePath: cross-platform path informations
- [Added] Extensions: ToTokenHS256, ToTokenRSA256
- [Added] Collection class from IDictionary

### 1.0.0.6 (2020-03-24)
- [Changed] Task base class
- [Changed] Repositories with generic UnitOfWork
- [Changed] Web Api repository base class

### 1.0.0.5 (2020-03-23)
- [Added] TrnWebApiRepository
- [Added] Query for database object existance
- [Added] Byte extensions
- [Added] Salted passwords

### 1.0.0.4 (2020-03-20)
- [Fixed] Parameters validation for NewId
- [Changed] TerranovaORM version: 1.60.6.113

### 1.0.0.3 (2020-03-19)
- Serialization with Terranova defaults 
  (CamelCase, ReferenceLoop ignored, Local DateTime, Enums as strings)
- Extensions added

### 1.0.0.2 (2020-03-03)
- TerranovaORM version: 1.60.6.111
- Build NuGet packages with symbols and sources

### 1.0.0.1 (2020-02-26)
- Bulk Insert, Bulk NewId, fix on Unit Of Work

### 1.0.0.0 (2019-12-06)
- First release