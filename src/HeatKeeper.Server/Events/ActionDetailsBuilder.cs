#nullable enable

using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace HeatKeeper.Server.Events;

/// <summary>
/// Helper class to build ActionDetails from command types with [Action] attribute.
/// </summary>
public static class ActionDetailsBuilder
{
    /// <summary>
    /// Builds an ActionDetails from a command type with [Action] attribute.
    /// Uses the type name as the action name,  and reflects over command properties to build the parameter schema.
    /// </summary>
    /// <param name="commandType">The command type with [Action] attribute</param>
    /// <returns>An ActionDetails describing the action</returns>
    public static ActionDetails BuildFrom(Type commandType)
    {
        // Get the ActionAttribute from the command type
        var actionAttr = commandType.GetCustomAttribute<ActionAttribute>();
        if (actionAttr == null)
        {
            throw new ArgumentException($"Type {commandType.Name} must have an [Action] attribute", nameof(commandType));
        }

        // Get the action name from the type name (remove "Command" suffix if present)
        var name = commandType.Name.EndsWith("Command", StringComparison.OrdinalIgnoreCase)
            ? commandType.Name[..^7]
            : commandType.Name;

        // Build parameter schema from command properties
        var parameterSchema = BuildParameterSchema(commandType);

        return new ActionDetails
        {
            Id = actionAttr.Id,
            Name = name,
            DisplayName = actionAttr.Name,
            Description = actionAttr.Description,
            ParameterSchema = parameterSchema,
            CommandType = commandType
        };
    }

    private static IReadOnlyList<ActionParameter> BuildParameterSchema(Type parameterType)
    {
        var properties = parameterType.GetProperties(BindingFlags.Public | BindingFlags.Instance);
        var parameters = new List<ActionParameter>();

        foreach (var prop in properties)
        {
            var name = prop.Name;
            var type = GetTypeString(prop.PropertyType);
            var required = IsRequired(prop);
            var description = GetDescription(prop);
            var lookupUrl = GetLookupUrl(prop);

            parameters.Add(new ActionParameter(name, type, required, description, lookupUrl));
        }

        return parameters;
    }

    private static string GetTypeString(Type type)
    {
        // Handle nullable types
        var underlyingType = Nullable.GetUnderlyingType(type) ?? type;

        return underlyingType.Name.ToLowerInvariant() switch
        {
            "string" => "string",
            "int32" or "int64" or "int16" or "byte" or "decimal" or "double" or "float" => "number",
            "boolean" => "boolean",
            _ => "string" // Default to string for unknown types
        };
    }

    private static bool IsRequired(PropertyInfo property)
    {
        // Check for Required attribute
        if (property.GetCustomAttribute<RequiredAttribute>() != null)
            return true;

        // Non-nullable value types are required (unless Nullable<T>)
        if (property.PropertyType.IsValueType && Nullable.GetUnderlyingType(property.PropertyType) == null)
            return true;

        // Reference types with nullable annotations - check for nullable reference type
        var nullabilityContext = new NullabilityInfoContext();
        var nullability = nullabilityContext.Create(property);
        if (nullability.WriteState == NullabilityState.NotNull)
            return true;

        return false;
    }

    private static string? GetDescription(PropertyInfo property)
    {
        var descriptionAttr = property.GetCustomAttribute<DescriptionAttribute>();
        return descriptionAttr?.Description;
    }

    private static string? GetLookupUrl(PropertyInfo property)
    {
        var lookupAttr = property.GetCustomAttribute<LookupAttribute>();
        return lookupAttr?.Url;
    }
}
