
#nullable enable

namespace Deepgram
{
    /// <summary>
    /// NVIDIA models
    /// </summary>
    public sealed partial class AgentThinkModelsV1ResponseModelsItemsVariant6
    {
        /// <summary>
        /// Discriminator value: nvidia
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Deepgram.JsonConverters.AgentThinkModelsV1ResponseModelsItemsVariant6ProviderJsonConverter))]
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant6Provider Provider { get; set; }

        /// <summary>
        /// The unique identifier of the NVIDIA model, for example nvidia/nemotron-3.5-lightning-30b-a3b
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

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
        /// Initializes a new instance of the <see cref="AgentThinkModelsV1ResponseModelsItemsVariant6" /> class.
        /// </summary>
        /// <param name="id">
        /// The unique identifier of the NVIDIA model, for example nvidia/nemotron-3.5-lightning-30b-a3b
        /// </param>
        /// <param name="name">
        /// The display name of the model
        /// </param>
        /// <param name="provider">
        /// Discriminator value: nvidia
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentThinkModelsV1ResponseModelsItemsVariant6(
            string id,
            string name,
            global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant6Provider provider)
        {
            this.Provider = provider;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentThinkModelsV1ResponseModelsItemsVariant6" /> class.
        /// </summary>
        public AgentThinkModelsV1ResponseModelsItemsVariant6()
        {
        }

    }
}