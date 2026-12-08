
#nullable enable

namespace Deepgram
{
    /// <summary>
    /// Discriminator value: anthropic
    /// </summary>
    public enum AgentThinkModelsV1ResponseModelsItemsVariant2Provider
    {
        /// <summary>
        /// anthropic
        /// </summary>
        Anthropic,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentThinkModelsV1ResponseModelsItemsVariant2ProviderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentThinkModelsV1ResponseModelsItemsVariant2Provider value)
        {
            return value switch
            {
                AgentThinkModelsV1ResponseModelsItemsVariant2Provider.Anthropic => "anthropic",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentThinkModelsV1ResponseModelsItemsVariant2Provider? ToEnum(string value)
        {
            return value switch
            {
                "anthropic" => AgentThinkModelsV1ResponseModelsItemsVariant2Provider.Anthropic,
                _ => null,
            };
        }
    }
}