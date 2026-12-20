# FazApps.Result

Yet another Result pattern implementation. Heavily based on [ErrorOr by amantinband](https://github.com/amantinband/error-or), with the addition of a non-generic `Result` class alongside the generic `Result<TValue>`.

## Usage

```csharp
using FazApps.Result;

public Result RegisterClientAgent(Guid agentId)
{
    if (IsAlreadyRegistered(agentId))
    {
        return ClientAgentsErrors.AgentAlreadyRegistered(agentId); // an Error, implicitly converted to a Result
    }

    return Result.Success;
}
```
