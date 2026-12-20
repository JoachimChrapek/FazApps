# FazApps.Logging

Serilog bootstrap/host wiring for ASP.NET Core's generic host, plus `ILogger` extension methods that prefix log messages with the caller's member name (and, optionally, source file/line).

## Usage

```csharp
using FazApps.Logging;

// Before the host is built, so startup failures are still logged
LoggerSetup.PreHostCreationLoggingSetup();

var builder = Host.CreateApplicationBuilder(args);
builder.Host.PreBuildLoggingSetup();

var host = builder.Build();
host.PostBuildLoggingSetup();
```

```csharp
using FazApps.Logging;

// Logs "[MyMethod] something went wrong"
_logger.LogErrorMember("something went wrong");
```
