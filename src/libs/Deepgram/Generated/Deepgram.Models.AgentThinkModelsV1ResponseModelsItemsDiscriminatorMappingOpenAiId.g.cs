
#nullable enable

namespace Deepgram
{
    /// <summary>
    /// The unique identifier of the OpenAI model
    /// </summary>
    public enum AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingOpenAiId
    {
        /// <summary>
        ///
        /// </summary>
        Gpt41,
        /// <summary>
        ///
        /// </summary>
        Gpt41Mini,
        /// <summary>
        ///
        /// </summary>
        Gpt41Nano,
        /// <summary>
        ///
        /// </summary>
        Gpt4o,
        /// <summary>
        ///
        /// </summary>
        Gpt4oMini,
        /// <summary>
        ///
        /// </summary>
        Gpt5,
        /// <summary>
        ///
        /// </summary>
        Gpt5Mini,
        /// <summary>
        ///
        /// </summary>
        Gpt5Nano,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingOpenAiIdExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingOpenAiId value)
        {
            return value switch
            {
                AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingOpenAiId.Gpt41 => "gpt-4.1",
                AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingOpenAiId.Gpt41Mini => "gpt-4.1-mini",
                AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingOpenAiId.Gpt41Nano => "gpt-4.1-nano",
                AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingOpenAiId.Gpt4o => "gpt-4o",
                AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingOpenAiId.Gpt4oMini => "gpt-4o-mini",
                AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingOpenAiId.Gpt5 => "gpt-5",
                AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingOpenAiId.Gpt5Mini => "gpt-5-mini",
                AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingOpenAiId.Gpt5Nano => "gpt-5-nano",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingOpenAiId? ToEnum(string value)
        {
            return value switch
            {
                "gpt-4.1" => AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingOpenAiId.Gpt41,
                "gpt-4.1-mini" => AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingOpenAiId.Gpt41Mini,
                "gpt-4.1-nano" => AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingOpenAiId.Gpt41Nano,
                "gpt-4o" => AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingOpenAiId.Gpt4o,
                "gpt-4o-mini" => AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingOpenAiId.Gpt4oMini,
                "gpt-5" => AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingOpenAiId.Gpt5,
                "gpt-5-mini" => AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingOpenAiId.Gpt5Mini,
                "gpt-5-nano" => AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingOpenAiId.Gpt5Nano,
                _ => null,
            };
        }
    }
}