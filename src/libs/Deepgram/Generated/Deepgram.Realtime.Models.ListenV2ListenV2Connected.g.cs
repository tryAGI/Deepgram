
#nullable enable

namespace Deepgram.Realtime
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListenV2ListenV2Connected
    {
        /// <summary>
        /// Message type identifier
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Deepgram.Realtime.JsonConverters.ChannelsListenV2MessagesListenV2ConnectedTypeJsonConverter))]
        public global::Deepgram.Realtime.ChannelsListenV2MessagesListenV2ConnectedType Type { get; set; }

        /// <summary>
        /// The unique identifier of the request
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("request_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid RequestId { get; set; }

        /// <summary>
        /// Starts at `0` and increments for each message the server sends<br/>
        /// to the client.  This includes messages of other types, like<br/>
        /// `TurnInfo` messages.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sequence_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int SequenceId { get; set; }

        /// <summary>
        /// The models serving this request. When you request a bare model name,<br/>
        /// such as `flux-general-en`, this reports the exact versioned model<br/>
        /// that served the stream. This field is omitted when no model<br/>
        /// information is available.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model_info")]
        public global::System.Collections.Generic.IList<global::Deepgram.Realtime.ChannelsListenV2MessagesListenV2ConnectedModelInfoItems>? ModelInfo { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListenV2ListenV2Connected" /> class.
        /// </summary>
        /// <param name="requestId">
        /// The unique identifier of the request
        /// </param>
        /// <param name="sequenceId">
        /// Starts at `0` and increments for each message the server sends<br/>
        /// to the client.  This includes messages of other types, like<br/>
        /// `TurnInfo` messages.
        /// </param>
        /// <param name="type">
        /// Message type identifier
        /// </param>
        /// <param name="modelInfo">
        /// The models serving this request. When you request a bare model name,<br/>
        /// such as `flux-general-en`, this reports the exact versioned model<br/>
        /// that served the stream. This field is omitted when no model<br/>
        /// information is available.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListenV2ListenV2Connected(
            global::System.Guid requestId,
            int sequenceId,
            global::Deepgram.Realtime.ChannelsListenV2MessagesListenV2ConnectedType type,
            global::System.Collections.Generic.IList<global::Deepgram.Realtime.ChannelsListenV2MessagesListenV2ConnectedModelInfoItems>? modelInfo)
        {
            this.Type = type;
            this.RequestId = requestId;
            this.SequenceId = sequenceId;
            this.ModelInfo = modelInfo;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListenV2ListenV2Connected" /> class.
        /// </summary>
        public ListenV2ListenV2Connected()
        {
        }

    }
}