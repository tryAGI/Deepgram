
#nullable enable

namespace Deepgram.Realtime
{
    /// <summary>
    /// The REST API version for NVIDIA's chat completions API (OpenAI-compatible)
    /// </summary>
    public enum NvidiaThinkProviderVersion
    {
        /// <summary>
        ///
        /// </summary>
        V1,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class NvidiaThinkProviderVersionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this NvidiaThinkProviderVersion value)
        {
            return value switch
            {
                NvidiaThinkProviderVersion.V1 => "v1",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static NvidiaThinkProviderVersion? ToEnum(string value)
        {
            return value switch
            {
                "v1" => NvidiaThinkProviderVersion.V1,
                _ => null,
            };
        }
    }
}