using System;
using System.Reflection;

namespace Elsa 
{
    public static class PrimitiveExtensions 
    {
        /// <summary>True for a <see cref="Nullable{T}"/>, such as <c>int?</c>.</summary>
        public static bool IsNullableType(this Type type) => type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>);

        public static Type GetTypeOfNullable(this Type type)
        {
            return type.GetTypeInfo().GenericTypeArguments[0];
        }
    }
}