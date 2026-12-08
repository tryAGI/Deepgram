#nullable enable

namespace Deepgram.JsonConverters
{
    /// <inheritdoc />
    public sealed class AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingAnthropicIdNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingAnthropicId?>
    {
        /// <inheritdoc />
        public override global::Deepgram.AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingAnthropicId? Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case global::System.Text.Json.JsonTokenType.String:
                {
                    var stringValue = reader.GetString();
                    if (stringValue != null)
                    {
                        return global::Deepgram.AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingAnthropicIdExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Deepgram.AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingAnthropicId)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingAnthropicId?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Deepgram.AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingAnthropicId? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingAnthropicIdExtensions.ToValueString(value.Value));
            }
        }
    }
}
