
#nullable enable

namespace Deepgram.Realtime
{
    /// <summary>
    /// Defines the AI model used to process submitted audio. Pass a bare name to<br/>
    /// use the current default version for that model family, or a versioned name<br/>
    /// to pin an exact model. Only the bare name and the exact versions listed<br/>
    /// here are accepted. Shorter forms, such as `flux-general-en-v1`, are<br/>
    /// rejected with a `400`, and so is a version that is not published. The<br/>
    /// `Connected` message reports which model served the request.
    /// </summary>
    public enum ListenV2Model
    {
        /// <summary>
        ///
        /// </summary>
        FluxGeneralEn,
        /// <summary>
        ///
        /// </summary>
        FluxGeneralEnV10,
        /// <summary>
        ///
        /// </summary>
        FluxGeneralEnV15,
        /// <summary>
        ///
        /// </summary>
        FluxGeneralMulti,
        /// <summary>
        ///
        /// </summary>
        FluxGeneralMultiV10,
        /// <summary>
        ///
        /// </summary>
        FluxGeneralMultiV15,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListenV2ModelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListenV2Model value)
        {
            return value switch
            {
                ListenV2Model.FluxGeneralEn => "flux-general-en",
                ListenV2Model.FluxGeneralEnV10 => "flux-general-en-v1.0",
                ListenV2Model.FluxGeneralEnV15 => "flux-general-en-v1.5",
                ListenV2Model.FluxGeneralMulti => "flux-general-multi",
                ListenV2Model.FluxGeneralMultiV10 => "flux-general-multi-v1.0",
                ListenV2Model.FluxGeneralMultiV15 => "flux-general-multi-v1.5",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListenV2Model? ToEnum(string value)
        {
            return value switch
            {
                "flux-general-en" => ListenV2Model.FluxGeneralEn,
                "flux-general-en-v1.0" => ListenV2Model.FluxGeneralEnV10,
                "flux-general-en-v1.5" => ListenV2Model.FluxGeneralEnV15,
                "flux-general-multi" => ListenV2Model.FluxGeneralMulti,
                "flux-general-multi-v1.0" => ListenV2Model.FluxGeneralMultiV10,
                "flux-general-multi-v1.5" => ListenV2Model.FluxGeneralMultiV15,
                _ => null,
            };
        }
    }
}