
#nullable enable

namespace Deepgram
{
    /// <summary>
    /// The unique identifier of the Deepgram model
    /// </summary>
    public enum AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingDeepgramId
    {
        /// <summary>
        ///
        /// </summary>
        PhonellmMiniAlpha2Fp8,
        /// <summary>
        ///
        /// </summary>
        ThinkFast,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingDeepgramIdExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingDeepgramId value)
        {
            return value switch
            {
                AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingDeepgramId.PhonellmMiniAlpha2Fp8 => "phonellm-mini-alpha-2-fp8",
                AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingDeepgramId.ThinkFast => "think-fast",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingDeepgramId? ToEnum(string value)
        {
            return value switch
            {
                "phonellm-mini-alpha-2-fp8" => AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingDeepgramId.PhonellmMiniAlpha2Fp8,
                "think-fast" => AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingDeepgramId.ThinkFast,
                _ => null,
            };
        }
    }
}