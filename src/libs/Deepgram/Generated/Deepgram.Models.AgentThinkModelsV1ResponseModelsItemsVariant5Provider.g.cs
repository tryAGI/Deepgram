
#nullable enable

namespace Deepgram
{
    /// <summary>
    /// Discriminator value: aws_bedrock
    /// </summary>
    public enum AgentThinkModelsV1ResponseModelsItemsVariant5Provider
    {
        /// <summary>
        /// aws_bedrock
        /// </summary>
        AwsBedrock,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentThinkModelsV1ResponseModelsItemsVariant5ProviderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentThinkModelsV1ResponseModelsItemsVariant5Provider value)
        {
            return value switch
            {
                AgentThinkModelsV1ResponseModelsItemsVariant5Provider.AwsBedrock => "aws_bedrock",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentThinkModelsV1ResponseModelsItemsVariant5Provider? ToEnum(string value)
        {
            return value switch
            {
                "aws_bedrock" => AgentThinkModelsV1ResponseModelsItemsVariant5Provider.AwsBedrock,
                _ => null,
            };
        }
    }
}