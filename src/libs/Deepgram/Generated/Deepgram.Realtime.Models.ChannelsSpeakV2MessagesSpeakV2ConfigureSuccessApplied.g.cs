
#nullable enable

namespace Deepgram.Realtime
{
    /// <summary>
    /// Synthesis configuration. A field is present only when it has been set on this session.
    /// </summary>
    public sealed partial class ChannelsSpeakV2MessagesSpeakV2ConfigureSuccessApplied
    {
        /// <summary>
        /// Speech-rate multiplier. `1.0` is the model's nominal rate; lower is slower. The accepted range depends on the model, within `0.5` to `1.5` in `0.05` increments. A value outside the model's range is rejected with `SPEED_OUT_OF_RANGE`, whose description names that range; a value inside it but off the `0.05` increment with `SPEED_INCREMENT_INVALID`. Models and languages without runtime speed control reject any value with `SPEED_NOT_SUPPORTED`. A speed other than `1.0` cannot be combined with inline pronunciation controls; see [Speed, Pause, Pronunciation](/docs/tts-voice-controls).<br/>
        /// Default Value: 1
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("speed")]
        public double? Speed { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ChannelsSpeakV2MessagesSpeakV2ConfigureSuccessApplied" /> class.
        /// </summary>
        /// <param name="speed">
        /// Speech-rate multiplier. `1.0` is the model's nominal rate; lower is slower. The accepted range depends on the model, within `0.5` to `1.5` in `0.05` increments. A value outside the model's range is rejected with `SPEED_OUT_OF_RANGE`, whose description names that range; a value inside it but off the `0.05` increment with `SPEED_INCREMENT_INVALID`. Models and languages without runtime speed control reject any value with `SPEED_NOT_SUPPORTED`. A speed other than `1.0` cannot be combined with inline pronunciation controls; see [Speed, Pause, Pronunciation](/docs/tts-voice-controls).<br/>
        /// Default Value: 1
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ChannelsSpeakV2MessagesSpeakV2ConfigureSuccessApplied(
            double? speed)
        {
            this.Speed = speed;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ChannelsSpeakV2MessagesSpeakV2ConfigureSuccessApplied" /> class.
        /// </summary>
        public ChannelsSpeakV2MessagesSpeakV2ConfigureSuccessApplied()
        {
        }

    }
}