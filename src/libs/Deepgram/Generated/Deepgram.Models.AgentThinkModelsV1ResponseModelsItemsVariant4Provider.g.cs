
#nullable enable

namespace Deepgram
{
    /// <summary>
    /// Discriminator value: groq
    /// </summary>
    public enum AgentThinkModelsV1ResponseModelsItemsVariant4Provider
    {
        /// <summary>
        /// groq
        /// </summary>
        Groq,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentThinkModelsV1ResponseModelsItemsVariant4ProviderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentThinkModelsV1ResponseModelsItemsVariant4Provider value)
        {
            return value switch
            {
                AgentThinkModelsV1ResponseModelsItemsVariant4Provider.Groq => "groq",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentThinkModelsV1ResponseModelsItemsVariant4Provider? ToEnum(string value)
        {
            return value switch
            {
                "groq" => AgentThinkModelsV1ResponseModelsItemsVariant4Provider.Groq,
                _ => null,
            };
        }
    }
}