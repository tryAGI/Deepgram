
#nullable enable

namespace Deepgram.Realtime
{
    /// <summary>
    /// Audio encoding format<br/>
    /// Default Value: linear16
    /// </summary>
    public enum ChannelsAgentV1MessagesAgentV1SettingsAudioInputEncoding
    {
        /// <summary>
        ///
        /// </summary>
        Alaw,
        /// <summary>
        ///
        /// </summary>
        Linear16,
        /// <summary>
        ///
        /// </summary>
        Linear32,
        /// <summary>
        ///
        /// </summary>
        Mulaw,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ChannelsAgentV1MessagesAgentV1SettingsAudioInputEncodingExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ChannelsAgentV1MessagesAgentV1SettingsAudioInputEncoding value)
        {
            return value switch
            {
                ChannelsAgentV1MessagesAgentV1SettingsAudioInputEncoding.Alaw => "alaw",
                ChannelsAgentV1MessagesAgentV1SettingsAudioInputEncoding.Linear16 => "linear16",
                ChannelsAgentV1MessagesAgentV1SettingsAudioInputEncoding.Linear32 => "linear32",
                ChannelsAgentV1MessagesAgentV1SettingsAudioInputEncoding.Mulaw => "mulaw",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ChannelsAgentV1MessagesAgentV1SettingsAudioInputEncoding? ToEnum(string value)
        {
            return value switch
            {
                "alaw" => ChannelsAgentV1MessagesAgentV1SettingsAudioInputEncoding.Alaw,
                "linear16" => ChannelsAgentV1MessagesAgentV1SettingsAudioInputEncoding.Linear16,
                "linear32" => ChannelsAgentV1MessagesAgentV1SettingsAudioInputEncoding.Linear32,
                "mulaw" => ChannelsAgentV1MessagesAgentV1SettingsAudioInputEncoding.Mulaw,
                _ => null,
            };
        }
    }
}