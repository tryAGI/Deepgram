
#nullable enable

namespace Deepgram
{
    /// <summary>
    /// Discriminator value: nvidia
    /// </summary>
    public enum AgentThinkModelsV1ResponseModelsItemsVariant6Provider
    {
        /// <summary>
        /// nvidia
        /// </summary>
        Nvidia,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentThinkModelsV1ResponseModelsItemsVariant6ProviderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentThinkModelsV1ResponseModelsItemsVariant6Provider value)
        {
            return value switch
            {
                AgentThinkModelsV1ResponseModelsItemsVariant6Provider.Nvidia => "nvidia",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentThinkModelsV1ResponseModelsItemsVariant6Provider? ToEnum(string value)
        {
            return value switch
            {
                "nvidia" => AgentThinkModelsV1ResponseModelsItemsVariant6Provider.Nvidia,
                _ => null,
            };
        }
    }
}