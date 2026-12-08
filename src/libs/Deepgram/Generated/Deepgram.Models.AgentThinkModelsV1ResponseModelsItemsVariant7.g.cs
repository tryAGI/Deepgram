
#nullable enable

namespace Deepgram
{
    /// <summary>
    /// Deepgram models (Early Access)
    /// </summary>
    public sealed partial class AgentThinkModelsV1ResponseModelsItemsVariant7
    {
        /// <summary>
        /// Discriminator value: deepgram
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Deepgram.JsonConverters.AgentThinkModelsV1ResponseModelsItemsVariant7ProviderJsonConverter))]
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant7Provider Provider { get; set; }

        /// <summary>
        /// The unique identifier of the Deepgram model
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Deepgram.JsonConverters.AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingDeepgramIdJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Deepgram.AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingDeepgramId Id { get; set; }

        /// <summary>
        /// The display name of the model
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentThinkModelsV1ResponseModelsItemsVariant7" /> class.
        /// </summary>
        /// <param name="id">
        /// The unique identifier of the Deepgram model
        /// </param>
        /// <param name="name">
        /// The display name of the model
        /// </param>
        /// <param name="provider">
        /// Discriminator value: deepgram
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentThinkModelsV1ResponseModelsItemsVariant7(
            global::Deepgram.AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingDeepgramId id,
            string name,
            global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant7Provider provider)
        {
            this.Provider = provider;
            this.Id = id;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentThinkModelsV1ResponseModelsItemsVariant7" /> class.
        /// </summary>
        public AgentThinkModelsV1ResponseModelsItemsVariant7()
        {
        }

    }
}