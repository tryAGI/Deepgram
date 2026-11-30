
#nullable enable

namespace Deepgram.Realtime
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class NvidiaThinkProvider
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Deepgram.Realtime.JsonConverters.NvidiaThinkProviderTypeJsonConverter))]
        public global::Deepgram.Realtime.NvidiaThinkProviderType Type { get; set; }

        /// <summary>
        /// The REST API version for NVIDIA's chat completions API (OpenAI-compatible)
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Deepgram.Realtime.JsonConverters.NvidiaThinkProviderVersionJsonConverter))]
        public global::Deepgram.Realtime.NvidiaThinkProviderVersion? Version { get; set; }

        /// <summary>
        /// NVIDIA model to use. The Deepgram-managed model is nvidia/nemotron-3.5-lightning-30b-a3b; GET /v1/agent/settings/think/models lists the public provider and model catalog. With a custom endpoint, use any model that endpoint serves.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Model { get; set; }

        /// <summary>
        /// NVIDIA temperature (0-2)
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("temperature")]
        public double? Temperature { get; set; }

        /// <summary>
        /// Sent to the model as reasoning_effort. Use it only with models that support reasoning effort
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reasoning_mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Deepgram.Realtime.JsonConverters.NvidiaThinkProviderReasoningModeJsonConverter))]
        public global::Deepgram.Realtime.NvidiaThinkProviderReasoningMode? ReasoningMode { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="NvidiaThinkProvider" /> class.
        /// </summary>
        /// <param name="model">
        /// NVIDIA model to use. The Deepgram-managed model is nvidia/nemotron-3.5-lightning-30b-a3b; GET /v1/agent/settings/think/models lists the public provider and model catalog. With a custom endpoint, use any model that endpoint serves.
        /// </param>
        /// <param name="type"></param>
        /// <param name="version">
        /// The REST API version for NVIDIA's chat completions API (OpenAI-compatible)
        /// </param>
        /// <param name="temperature">
        /// NVIDIA temperature (0-2)
        /// </param>
        /// <param name="reasoningMode">
        /// Sent to the model as reasoning_effort. Use it only with models that support reasoning effort
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public NvidiaThinkProvider(
            string model,
            global::Deepgram.Realtime.NvidiaThinkProviderType type,
            global::Deepgram.Realtime.NvidiaThinkProviderVersion? version,
            double? temperature,
            global::Deepgram.Realtime.NvidiaThinkProviderReasoningMode? reasoningMode)
        {
            this.Type = type;
            this.Version = version;
            this.Model = model ?? throw new global::System.ArgumentNullException(nameof(model));
            this.Temperature = temperature;
            this.ReasoningMode = reasoningMode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NvidiaThinkProvider" /> class.
        /// </summary>
        public NvidiaThinkProvider()
        {
        }

    }
}