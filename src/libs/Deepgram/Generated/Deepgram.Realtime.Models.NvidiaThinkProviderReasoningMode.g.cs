
#nullable enable

namespace Deepgram.Realtime
{
    /// <summary>
    /// Sent to the model as reasoning_effort. Use it only with models that support reasoning effort
    /// </summary>
    public enum NvidiaThinkProviderReasoningMode
    {
        /// <summary>
        ///
        /// </summary>
        High,
        /// <summary>
        ///
        /// </summary>
        Low,
        /// <summary>
        ///
        /// </summary>
        Medium,
        /// <summary>
        ///
        /// </summary>
        Minimal,
        /// <summary>
        ///
        /// </summary>
        None,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class NvidiaThinkProviderReasoningModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this NvidiaThinkProviderReasoningMode value)
        {
            return value switch
            {
                NvidiaThinkProviderReasoningMode.High => "high",
                NvidiaThinkProviderReasoningMode.Low => "low",
                NvidiaThinkProviderReasoningMode.Medium => "medium",
                NvidiaThinkProviderReasoningMode.Minimal => "minimal",
                NvidiaThinkProviderReasoningMode.None => "none",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static NvidiaThinkProviderReasoningMode? ToEnum(string value)
        {
            return value switch
            {
                "high" => NvidiaThinkProviderReasoningMode.High,
                "low" => NvidiaThinkProviderReasoningMode.Low,
                "medium" => NvidiaThinkProviderReasoningMode.Medium,
                "minimal" => NvidiaThinkProviderReasoningMode.Minimal,
                "none" => NvidiaThinkProviderReasoningMode.None,
                _ => null,
            };
        }
    }
}