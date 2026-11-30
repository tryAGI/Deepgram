
#nullable enable

namespace Deepgram.Realtime
{
    /// <summary>
    ///
    /// </summary>
    public enum NvidiaThinkProviderType
    {
        /// <summary>
        ///
        /// </summary>
        Nvidia,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class NvidiaThinkProviderTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this NvidiaThinkProviderType value)
        {
            return value switch
            {
                NvidiaThinkProviderType.Nvidia => "nvidia",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static NvidiaThinkProviderType? ToEnum(string value)
        {
            return value switch
            {
                "nvidia" => NvidiaThinkProviderType.Nvidia,
                _ => null,
            };
        }
    }
}