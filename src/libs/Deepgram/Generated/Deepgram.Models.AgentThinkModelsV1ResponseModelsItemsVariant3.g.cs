
#nullable enable

namespace Deepgram
{
    /// <summary>
    /// Google models
    /// </summary>
    public sealed partial class AgentThinkModelsV1ResponseModelsItemsVariant3
    {
        /// <summary>
        /// Discriminator value: google
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Deepgram.JsonConverters.AgentThinkModelsV1ResponseModelsItemsVariant3ProviderJsonConverter))]
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant3Provider Provider { get; set; }

        /// <summary>
        /// The unique identifier of the Google model
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Deepgram.JsonConverters.AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingGoogleIdJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Deepgram.AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingGoogleId Id { get; set; }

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
        /// Initializes a new instance of the <see cref="AgentThinkModelsV1ResponseModelsItemsVariant3" /> class.
        /// </summary>
        /// <param name="id">
        /// The unique identifier of the Google model
        /// </param>
        /// <param name="name">
        /// The display name of the model
        /// </param>
        /// <param name="provider">
        /// Discriminator value: google
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentThinkModelsV1ResponseModelsItemsVariant3(
            global::Deepgram.AgentThinkModelsV1ResponseModelsItemsDiscriminatorMappingGoogleId id,
            string name,
            global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant3Provider provider)
        {
            this.Provider = provider;
            this.Id = id;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentThinkModelsV1ResponseModelsItemsVariant3" /> class.
        /// </summary>
        public AgentThinkModelsV1ResponseModelsItemsVariant3()
        {
        }

    }
}