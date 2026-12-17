
#nullable enable

namespace Deepgram.Realtime
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListenV2ListenV2Configure
    {
        /// <summary>
        /// Message type identifier
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Deepgram.Realtime.JsonConverters.ListenV2ListenV2ConfigureTypeJsonConverter))]
        public global::Deepgram.Realtime.ListenV2ListenV2ConfigureType Type { get; set; }

        /// <summary>
        /// Updates each parameter, if it is supplied. If a particular threshold parameter<br/>
        /// is not supplied, the configuration continues using the currently configured value.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("thresholds")]
        public global::Deepgram.Realtime.ChannelsListenV2MessagesListenV2ConfigureThresholds? Thresholds { get; set; }

        /// <summary>
        /// Keyterm prompting improves recognition of specialized terminology.<br/>
        /// `keyterm` accepts plain terms only. Unlike the legacy `keywords` feature,<br/>
        /// it does not support weights or intensifiers. Appending one<br/>
        /// (for example, `keyterm=term:0.15`) is not rejected—the weight is<br/>
        /// silently ignored and the entire value is treated as a literal keyterm.<br/>
        /// To boost multiple separate keyterms, repeat the `keyterm` parameter<br/>
        /// (for example, `keyterm=term1&amp;keyterm=term2`). To boost one multi-word<br/>
        /// phrase as a single keyterm, join the words with `%20` or `+`<br/>
        /// (for example, `keyterm=customer%20service`). Do not separate keyterms<br/>
        /// with commas, semicolons, or line breaks.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("keyterms")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Deepgram.Realtime.JsonConverters.ListenV2KeytermJsonConverter))]
        public global::Deepgram.Realtime.ListenV2Keyterm? Keyterms { get; set; }

        /// <summary>
        /// Language hints to constrain and prioritize language detection.<br/>
        /// Only valid on Flux Multilingual models (`flux-general-multi` and its<br/>
        /// versioned names). If this field is not supplied, the session will<br/>
        /// continue to use the currently configured value.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("language_hints")]
        public global::System.Collections.Generic.IList<string>? LanguageHints { get; set; }

        /// <summary>
        /// Numerals converts numbers from written format to numerical format. Applies to transcripts Flux STT sends after it processes the update.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("numerals")]
        public bool? Numerals { get; set; }

        /// <summary>
        /// Set to `true` to redact keyterms sent in this and later Configure messages from this connection's usage records. Does not redact keyterms in the connection URL; set the `redact_usage` query parameter for that. Once on, it stays on for the rest of the connection; `false` has no effect.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("redact_usage")]
        public bool? RedactUsage { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListenV2ListenV2Configure" /> class.
        /// </summary>
        /// <param name="type">
        /// Message type identifier
        /// </param>
        /// <param name="thresholds">
        /// Updates each parameter, if it is supplied. If a particular threshold parameter<br/>
        /// is not supplied, the configuration continues using the currently configured value.
        /// </param>
        /// <param name="keyterms">
        /// Keyterm prompting improves recognition of specialized terminology.<br/>
        /// `keyterm` accepts plain terms only. Unlike the legacy `keywords` feature,<br/>
        /// it does not support weights or intensifiers. Appending one<br/>
        /// (for example, `keyterm=term:0.15`) is not rejected—the weight is<br/>
        /// silently ignored and the entire value is treated as a literal keyterm.<br/>
        /// To boost multiple separate keyterms, repeat the `keyterm` parameter<br/>
        /// (for example, `keyterm=term1&amp;keyterm=term2`). To boost one multi-word<br/>
        /// phrase as a single keyterm, join the words with `%20` or `+`<br/>
        /// (for example, `keyterm=customer%20service`). Do not separate keyterms<br/>
        /// with commas, semicolons, or line breaks.
        /// </param>
        /// <param name="languageHints">
        /// Language hints to constrain and prioritize language detection.<br/>
        /// Only valid on Flux Multilingual models (`flux-general-multi` and its<br/>
        /// versioned names). If this field is not supplied, the session will<br/>
        /// continue to use the currently configured value.
        /// </param>
        /// <param name="numerals">
        /// Numerals converts numbers from written format to numerical format. Applies to transcripts Flux STT sends after it processes the update.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="redactUsage">
        /// Set to `true` to redact keyterms sent in this and later Configure messages from this connection's usage records. Does not redact keyterms in the connection URL; set the `redact_usage` query parameter for that. Once on, it stays on for the rest of the connection; `false` has no effect.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListenV2ListenV2Configure(
            global::Deepgram.Realtime.ListenV2ListenV2ConfigureType type,
            global::Deepgram.Realtime.ChannelsListenV2MessagesListenV2ConfigureThresholds? thresholds,
            global::Deepgram.Realtime.ListenV2Keyterm? keyterms,
            global::System.Collections.Generic.IList<string>? languageHints,
            bool? numerals,
            bool? redactUsage)
        {
            this.Type = type;
            this.Thresholds = thresholds;
            this.Keyterms = keyterms;
            this.LanguageHints = languageHints;
            this.Numerals = numerals;
            this.RedactUsage = redactUsage;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListenV2ListenV2Configure" /> class.
        /// </summary>
        public ListenV2ListenV2Configure()
        {
        }

    }
}