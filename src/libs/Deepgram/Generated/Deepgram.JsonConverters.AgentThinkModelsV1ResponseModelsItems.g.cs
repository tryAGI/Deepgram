#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Deepgram.JsonConverters
{
    /// <inheritdoc />
    public class AgentThinkModelsV1ResponseModelsItemsJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Deepgram.AgentThinkModelsV1ResponseModelsItems>
    {
        /// <inheritdoc />
        public override global::Deepgram.AgentThinkModelsV1ResponseModelsItems Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant1? openAi = default;
            if (discriminator?.Provider == global::Deepgram.AgentThinkModelsV1ResponseModelsItemsDiscriminatorProvider.OpenAi)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant1)}");
                openAi = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant2? anthropic = default;
            if (discriminator?.Provider == global::Deepgram.AgentThinkModelsV1ResponseModelsItemsDiscriminatorProvider.Anthropic)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant2), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant2> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant2)}");
                anthropic = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant3? google = default;
            if (discriminator?.Provider == global::Deepgram.AgentThinkModelsV1ResponseModelsItemsDiscriminatorProvider.Google)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant3), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant3> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant3)}");
                google = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant4? groq = default;
            if (discriminator?.Provider == global::Deepgram.AgentThinkModelsV1ResponseModelsItemsDiscriminatorProvider.Groq)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant4), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant4> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant4)}");
                groq = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant5? awsBedrock = default;
            if (discriminator?.Provider == global::Deepgram.AgentThinkModelsV1ResponseModelsItemsDiscriminatorProvider.AwsBedrock)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant5), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant5> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant5)}");
                awsBedrock = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant6? nvidia = default;
            if (discriminator?.Provider == global::Deepgram.AgentThinkModelsV1ResponseModelsItemsDiscriminatorProvider.Nvidia)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant6), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant6> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant6)}");
                nvidia = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant7? deepgram = default;
            if (discriminator?.Provider == global::Deepgram.AgentThinkModelsV1ResponseModelsItemsDiscriminatorProvider.Deepgram)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant7), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant7> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant7)}");
                deepgram = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Deepgram.AgentThinkModelsV1ResponseModelsItems(
                discriminator?.Provider,
                openAi,

                anthropic,

                google,

                groq,

                awsBedrock,

                nvidia,

                deepgram
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Deepgram.AgentThinkModelsV1ResponseModelsItems value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsOpenAi)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickOpenAi(), typeInfo);
            }
            else if (value.IsAnthropic)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant2), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant2?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant2).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAnthropic(), typeInfo);
            }
            else if (value.IsGoogle)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant3), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant3?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant3).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickGoogle(), typeInfo);
            }
            else if (value.IsGroq)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant4), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant4?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant4).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickGroq(), typeInfo);
            }
            else if (value.IsAwsBedrock)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant5), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant5?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant5).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAwsBedrock(), typeInfo);
            }
            else if (value.IsNvidia)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant6), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant6?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant6).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickNvidia(), typeInfo);
            }
            else if (value.IsDeepgram)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant7), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant7?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant7).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickDeepgram(), typeInfo);
            }
        }
    }
}