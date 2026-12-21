using System.Collections.Generic;
using Elsa.Models;

namespace Elsa.Server.Api.Mapping
{
    /// <summary>
    /// The input and output properties of the activities of one workflow blueprint, by activity id:
    /// what a blueprint's model is made with besides the blueprint itself.
    /// </summary>
    public sealed class ActivityProperties
    {
        private readonly IDictionary<string, Variables>? _input;
        private readonly IDictionary<string, Variables>? _output;

        /// <summary>No properties: every activity gets empty ones.</summary>
        public static ActivityProperties None { get; } = new(null, null);

        public ActivityProperties(IDictionary<string, Variables>? input, IDictionary<string, Variables>? output)
        {
            _input = input;
            _output = output;
        }

        public Variables Input(string activityId) => _input == null ? new Variables() : _input[activityId];
        public Variables Output(string activityId) => _output == null ? new Variables() : _output[activityId];
    }
}
