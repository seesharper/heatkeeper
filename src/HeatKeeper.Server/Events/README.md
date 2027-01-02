# Event System - Attribute-Based Domain Events

A clean, modern event bus implementation using attribute-based domain events for maximum simplicity and type safety.

## 🎯 Key Benefits

- **100% Type Safe**: All event payloads are strongly-typed at compile time
- **Attribute-Driven**: Events identified by `[DomainEvent]` attribute
- **Simple API**: Publish payloads directly, no wrapper classes needed
- **IntelliSense Support**: Full IDE support with property suggestions and validation
- **Self-Documenting**: Event structure is clear from payload types
- **Refactoring Safe**: Renaming properties updates all references automatically
- **Performance**: Direct property access without dictionary lookups
- **Clean Architecture**: Minimal boilerplate code

## 🏗️ Architecture

### Core Components

- **`EventEnvelope`**: Internal wrapper containing payload, event type, and timestamp
- **`[DomainEvent]` Attribute**: Marks payload types as domain events
- **`EventBus`**: Channel-based event publishing/consuming
- **`TriggerEngine`**: Rule-based event processing
- **`ActionCatalog`**: Registry of executable actions

## 📝 Usage Examples

### 1. Define Payload Types with Attributes

```csharp
[DomainEvent(Id = 1, Name = "TemperatureReadingPayload", Description = "Temperature reading from a sensor")]
public sealed record TemperatureReadingPayload(
    int ZoneId,
    double Temperature,
    string? SensorName = null
);

[DomainEvent(Id = 2, Name = "MotionDetectedPayload", Description = "Motion detected in a zone")]
public sealed record MotionDetectedPayload(
    int ZoneId,
    string Location,
    DateTimeOffset DetectedAt
);
```

### 2. Publish Events Directly

```csharp
var bus = new EventBus();

// Create payload and publish directly - no wrapper needed!
var payload = new TemperatureReadingPayload(
    ZoneId: 1,
    Temperature: 23.5,
    SensorName: "Kitchen-Sensor"
);

// EventBus automatically wraps in EventEnvelope internally
await bus.PublishAsync(payload);
```

### 3. Type-Safe Property Access

```csharp
// ✅ Compile-time safe property access on payloads
var zoneId = payload.ZoneId;          // int
var temperature = payload.Temperature; // double
var sensorName = payload.SensorName;   // string?

// ❌ These won't compile (type safety!)
// var invalid = payload.InvalidProperty;
// var wrong = (string)payload.ZoneId;
```

### 4. Configure Triggers

Triggers work with domain events using reflection-based property access. A trigger matches on the event ID from the `[DomainEvent]` attribute, and its optional condition is a tree of `Condition` and `LogicalCondition` nodes:

```csharp
var trigger = new TriggerDefinition(
    Name: "Turn heaters off when too warm",
    EventId: 1, // Event ID from [DomainEvent] attribute (TemperatureReadingPayload)
    Condition: new LogicalCondition(
        new Condition(
            PropertyName: "Temperature",             // Property name from payload (case-insensitive)
            Operator: ComparisonOperator.GreaterThan,
            Value: "19.5"),                          // Literal threshold value
        LogicalOperator.And,
        new Condition("ZoneId", ComparisonOperator.Equals, "1")),
    Actions: new List<ActionBinding>
    {
        new(
            ActionId: 2,                             // Action ID from [Action] attribute
            ParameterMap: new Dictionary<string, string>
            {
                ["ZoneId"] = "{{ZoneId}}",           // Resolved from the event payload
                ["Reason"] = "Temperature too high"  // Literal string
            })
    }
);
```

### 5. Define Actions

An action is a regular command marked with `[Action]` and handled by an `ICommandHandler<T>`. The command's properties are the action's parameters. `ActionRegistrar` discovers these at startup, and `TriggerEngine` builds the command from the trigger's parameter map and executes it via `ICommandExecutor`.

```csharp
[Action(4, "Enable Heater", "Enables a specific heater")]
[RequireBackgroundRole]
public record EnableHeaterCommand(
    [property: Description("The ID of the heater to enable"), Required] long HeaterId);

public sealed class EnableHeaterCommandHandler(ICommandExecutor commandExecutor)
    : ICommandHandler<EnableHeaterCommand>
{
    public async Task HandleAsync(EnableHeaterCommand command, CancellationToken cancellationToken = default)
        => await commandExecutor.ExecuteAsync(new Heaters.EnableHeaterCommand(command.HeaterId), cancellationToken);
}
```

## 🔧 Project Structure

```
Events/
├── Api/                             # Web API endpoints for triggers, events and actions
├── DomainEvent.cs                   # EventEnvelope and core event types
├── DomainEventAttribute.cs          # [DomainEvent] attribute
├── EventPayloads.cs                 # Domain event payload types
├── EventBus.cs / IEventBus.cs       # Channel-based event bus
├── EventCatalog.cs / IEventCatalog.cs  # Event type metadata
├── TriggerEngine.cs                 # Evaluates triggers and executes actions
├── TriggerDefinition.cs             # Trigger model
├── ConditionGroup.cs                # Condition / LogicalCondition models
├── ComparisonOperator.cs            # Comparison operators
├── ActionBinding.cs                 # Binds a trigger to an action with a parameter map
├── PropertyResolver.cs              # Resolves {{propertyName}} placeholders
├── EnumFromStringConverter.cs       # Enum binding for string parameters
├── TriggerStore.cs                  # JSON (de)serialization of triggers
├── AddAllTriggersToTriggerEngine.cs # Loads stored triggers into the engine
├── GetAllEventTriggers.cs           # Query for stored triggers
├── ActionAttribute.cs               # [Action] attribute
├── LookupAttribute.cs               # [Lookup] attribute for parameter value sources
├── ActionRegistrar.cs               # Discovers [Action] commands at startup
├── ActionCatalog.cs                 # Action registry
├── ActionDetails.cs / ActionDetailsBuilder.cs / ActionParameter.cs  # Action metadata
├── CommandExecutorExtensions.cs     # Executes action commands by runtime type
├── *Action.cs                       # Action commands and handlers
└── TestActions.cs                   # Test-only actions (negative IDs)
```

## 🚀 Getting Started

1. **Define your payload types with [DomainEvent] attribute**:
   ```csharp
   [DomainEvent(Id = 10, Name = "MyEventPayload", Description = "My custom event")]
   public sealed record MyEventPayload(string Id, int Value);
   ```

2. **Publish events directly**:
   ```csharp
   var payload = new MyEventPayload("test-id", 42);
   await bus.PublishAsync(payload);
   // EventBus reads [DomainEvent] attribute and wraps in EventEnvelope
   ```

3. **Configure triggers** to react to events automatically

4. **Implement actions** as `[Action]` commands with an `ICommandHandler<T>` (see "Define Actions" above)

The system provides a clean, type-safe foundation for event-driven architectures with minimal boilerplate!