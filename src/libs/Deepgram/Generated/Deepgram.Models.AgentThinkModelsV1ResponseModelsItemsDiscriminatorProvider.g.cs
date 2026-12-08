
#nullable enable

namespace Deepgram
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentThinkModelsV1ResponseModelsItemsDiscriminatorProvider
    {
        /// <summary>
        ///
        /// </summary>
        Anthropic,
        /// <summary>
        ///
        /// </summary>
        AwsBedrock,
        /// <summary>
        ///
        /// </summary>
        Deepgram,
        /// <summary>
        ///
        /// </summary>
        Google,
        /// <summary>
        ///
        /// </summary>
        Groq,
        /// <summary>
        ///
        /// </summary>
        Nvidia,
        /// <summary>
        ///
        /// </summary>
        OpenAi,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentThinkModelsV1ResponseModelsItemsDiscriminatorProviderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentThinkModelsV1ResponseModelsItemsDiscriminatorProvider value)
        {
            return value switch
            {
                AgentThinkModelsV1ResponseModelsItemsDiscriminatorProvider.Anthropic => "anthropic",
                AgentThinkModelsV1ResponseModelsItemsDiscriminatorProvider.AwsBedrock => "aws_bedrock",
                AgentThinkModelsV1ResponseModelsItemsDiscriminatorProvider.Deepgram => "deepgram",
                AgentThinkModelsV1ResponseModelsItemsDiscriminatorProvider.Google => "google",
                AgentThinkModelsV1ResponseModelsItemsDiscriminatorProvider.Groq => "groq",
                AgentThinkModelsV1ResponseModelsItemsDiscriminatorProvider.Nvidia => "nvidia",
                AgentThinkModelsV1ResponseModelsItemsDiscriminatorProvider.OpenAi => "open_ai",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentThinkModelsV1ResponseModelsItemsDiscriminatorProvider? ToEnum(string value)
        {
            return value switch
            {
                "anthropic" => AgentThinkModelsV1ResponseModelsItemsDiscriminatorProvider.Anthropic,
                "aws_bedrock" => AgentThinkModelsV1ResponseModelsItemsDiscriminatorProvider.AwsBedrock,
                "deepgram" => AgentThinkModelsV1ResponseModelsItemsDiscriminatorProvider.Deepgram,
                "google" => AgentThinkModelsV1ResponseModelsItemsDiscriminatorProvider.Google,
                "groq" => AgentThinkModelsV1ResponseModelsItemsDiscriminatorProvider.Groq,
                "nvidia" => AgentThinkModelsV1ResponseModelsItemsDiscriminatorProvider.Nvidia,
                "open_ai" => AgentThinkModelsV1ResponseModelsItemsDiscriminatorProvider.OpenAi,
                _ => null,
            };
        }
    }
}