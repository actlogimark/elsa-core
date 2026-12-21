using System.Collections;
using System.Globalization;
using System.Reflection;

namespace Elsa.Server.Api.Test.MappingParity
{
    /// <summary>
    /// Describes an object graph as lines of text, one per value: its path, its class, its value where it is
    /// a single value, and for each object whether it is one the source holds too ("shared") or one of its own
    /// ("new"). Two mappers give the same result when the descriptions of what they made are equal.
    /// </summary>
    internal static class GraphShape
    {
        public static List<string> Describe(object? result, object? source)
        {
            // Each object of the source gets a number, in the order it is reached, so that "shared" says which one.
            var sourceObjects = new Dictionary<object, int>(ReferenceEqualityComparer.Instance);
            Collect(source, sourceObjects);

            var lines = new List<string>();
            Walk(result, "$", sourceObjects, new HashSet<object>(ReferenceEqualityComparer.Instance), lines);
            return lines;
        }

        private static void Collect(object? value, Dictionary<object, int> seen)
        {
            if (value is null || IsSingleValue(value.GetType()))
                return;

            if (!value.GetType().IsValueType && !seen.TryAdd(value, seen.Count))
                return;

            if (value is IEnumerable items)
            {
                foreach (var item in items)
                    Collect(item, seen);
                return;
            }

            foreach (var property in Properties(value.GetType()))
                Collect(Read(property, value), seen);
        }

        private static void Walk(object? value, string path, Dictionary<object, int> sourceObjects, HashSet<object> visited, List<string> lines)
        {
            if (value is null)
            {
                lines.Add($"{path} = null");
                return;
            }

            var type = value.GetType();

            if (IsSingleValue(type))
            {
                var kind = value is DateTime dateTime ? $" {dateTime.Kind}" : "";
                lines.Add($"{path} = {type.Name} {Convert.ToString(value, CultureInfo.InvariantCulture)}{kind}");
                return;
            }

            if (!type.IsValueType)
            {
                // The full name of the class, with its type arguments: a List of strings is not a List of objects.
                if (sourceObjects.TryGetValue(value, out var number))
                {
                    lines.Add($"{path} : {type} shared, source object {number}");
                    return;
                }

                if (!visited.Add(value))
                {
                    lines.Add($"{path} : {type} seen before");
                    return;
                }

                lines.Add($"{path} : {type} new");
            }

            if (value is IEnumerable items)
            {
                var comparer = type.GetProperty("Comparer")?.GetValue(value);
                if (comparer != null)
                    lines.Add($"{path}.Comparer = {comparer.GetType().Name}");

                var index = 0;
                foreach (var item in items)
                    Walk(item, $"{path}[{index++}]", sourceObjects, visited, lines);

                lines.Add($"{path}.Count = {index}");
                return;
            }

            foreach (var property in Properties(type))
                Walk(Read(property, value), $"{path}.{property.Name}", sourceObjects, visited, lines);
        }

        private static object? Read(PropertyInfo property, object owner)
        {
            try
            {
                return property.GetValue(owner);
            }
            catch (TargetInvocationException e)
            {
                return $"threw {e.InnerException?.GetType().Name}";
            }
        }

        private static IEnumerable<PropertyInfo> Properties(Type type) =>
            type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(x => x.CanRead && x.GetIndexParameters().Length == 0)
                .OrderBy(x => x.Name, StringComparer.Ordinal);

        private static bool IsSingleValue(Type type) =>
            type.IsPrimitive
            || type.IsEnum
            || type == typeof(string)
            || type == typeof(decimal)
            || type == typeof(DateTime)
            || type == typeof(DateTimeOffset)
            || type == typeof(TimeSpan)
            || type == typeof(Guid)
            || typeof(Type).IsAssignableFrom(type)
            || typeof(Delegate).IsAssignableFrom(type)
            || type.Namespace == "NodaTime";
    }
}
