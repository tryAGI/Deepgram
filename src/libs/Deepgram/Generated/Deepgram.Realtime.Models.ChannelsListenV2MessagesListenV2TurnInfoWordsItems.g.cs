
#nullable enable

namespace Deepgram.Realtime
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ChannelsListenV2MessagesListenV2TurnInfoWordsItems
    {
        /// <summary>
        /// The individual punctuated, properly-cased word from the transcript
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("word")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Word { get; set; }

        /// <summary>
        /// Confidence that this word was transcribed correctly
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("confidence")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Confidence { get; set; }

        /// <summary>
        /// The start time of the word
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start")]
        public double? Start { get; set; }

        /// <summary>
        /// The end time of the word
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end")]
        public double? End { get; set; }

        /// <summary>
        /// The language code attributed to this word. Only present when<br/>
        /// `flux-general-multi-v1.5` serves the stream.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("language")]
        public string? Language { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ChannelsListenV2MessagesListenV2TurnInfoWordsItems" /> class.
        /// </summary>
        /// <param name="word">
        /// The individual punctuated, properly-cased word from the transcript
        /// </param>
        /// <param name="confidence">
        /// Confidence that this word was transcribed correctly
        /// </param>
        /// <param name="start">
        /// The start time of the word
        /// </param>
        /// <param name="end">
        /// The end time of the word
        /// </param>
        /// <param name="language">
        /// The language code attributed to this word. Only present when<br/>
        /// `flux-general-multi-v1.5` serves the stream.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ChannelsListenV2MessagesListenV2TurnInfoWordsItems(
            string word,
            string confidence,
            double? start,
            double? end,
            string? language)
        {
            this.Word = word ?? throw new global::System.ArgumentNullException(nameof(word));
            this.Confidence = confidence ?? throw new global::System.ArgumentNullException(nameof(confidence));
            this.Start = start;
            this.End = end;
            this.Language = language;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ChannelsListenV2MessagesListenV2TurnInfoWordsItems" /> class.
        /// </summary>
        public ChannelsListenV2MessagesListenV2TurnInfoWordsItems()
        {
        }

    }
}