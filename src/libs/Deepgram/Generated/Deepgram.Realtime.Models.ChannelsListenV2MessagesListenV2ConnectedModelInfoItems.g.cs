
#nullable enable

namespace Deepgram.Realtime
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ChannelsListenV2MessagesListenV2ConnectedModelInfoItems
    {
        /// <summary>
        /// The unique identifier of the model
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("uuid")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid Uuid { get; set; }

        /// <summary>
        /// The resolved model name, including its version, such as `flux-general-en-v1.0`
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
        /// Initializes a new instance of the <see cref="ChannelsListenV2MessagesListenV2ConnectedModelInfoItems" /> class.
        /// </summary>
        /// <param name="uuid">
        /// The unique identifier of the model
        /// </param>
        /// <param name="name">
        /// The resolved model name, including its version, such as `flux-general-en-v1.0`
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ChannelsListenV2MessagesListenV2ConnectedModelInfoItems(
            global::System.Guid uuid,
            string name)
        {
            this.Uuid = uuid;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ChannelsListenV2MessagesListenV2ConnectedModelInfoItems" /> class.
        /// </summary>
        public ChannelsListenV2MessagesListenV2ConnectedModelInfoItems()
        {
        }

    }
}