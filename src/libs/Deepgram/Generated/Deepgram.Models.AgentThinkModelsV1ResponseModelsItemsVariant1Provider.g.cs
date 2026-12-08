
#nullable enable

namespace Deepgram
{
    /// <summary>
    /// Discriminator value: open_ai
    /// </summary>
    public enum AgentThinkModelsV1ResponseModelsItemsVariant1Provider
    {
        /// <summary>
        /// open_ai
        /// </summary>
        OpenAi,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentThinkModelsV1ResponseModelsItemsVariant1ProviderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentThinkModelsV1ResponseModelsItemsVariant1Provider value)
        {
            return value switch
            {
                AgentThinkModelsV1ResponseModelsItemsVariant1Provider.OpenAi => "open_ai",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentThinkModelsV1ResponseModelsItemsVariant1Provider? ToEnum(string value)
        {
            return value switch
            {
                "open_ai" => AgentThinkModelsV1ResponseModelsItemsVariant1Provider.OpenAi,
                _ => null,
            };
        }
    }
}