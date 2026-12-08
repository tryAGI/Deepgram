
#nullable enable

namespace Deepgram
{
    /// <summary>
    /// Discriminator value: deepgram
    /// </summary>
    public enum AgentThinkModelsV1ResponseModelsItemsVariant7Provider
    {
        /// <summary>
        /// deepgram
        /// </summary>
        Deepgram,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentThinkModelsV1ResponseModelsItemsVariant7ProviderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentThinkModelsV1ResponseModelsItemsVariant7Provider value)
        {
            return value switch
            {
                AgentThinkModelsV1ResponseModelsItemsVariant7Provider.Deepgram => "deepgram",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentThinkModelsV1ResponseModelsItemsVariant7Provider? ToEnum(string value)
        {
            return value switch
            {
                "deepgram" => AgentThinkModelsV1ResponseModelsItemsVariant7Provider.Deepgram,
                _ => null,
            };
        }
    }
}