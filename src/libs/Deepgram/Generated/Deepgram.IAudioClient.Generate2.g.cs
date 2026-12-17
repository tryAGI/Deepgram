#nullable enable

namespace Deepgram
{
    public partial interface IAudioClient
    {
        /// <summary>
        /// Flux Text to Speech (batch)<br/>
        /// Synthesize a complete block of text into a single audio response using Deepgram's Flux TTS batch (REST) API. Use this for pre-rendering fixed audio (IVR prompts, notifications, narration) where the whole text is known up front and you don't need incremental playback or interruption.
        /// </summary>
        /// <param name="callback"></param>
        /// <param name="callbackMethod">
        /// Default Value: POST
        /// </param>
        /// <param name="mipOptOut">
        /// Default Value: false
        /// </param>
        /// <param name="tag"></param>
        /// <param name="bitRate">
        /// Default Value: 48000
        /// </param>
        /// <param name="container">
        /// Default Value: wav
        /// </param>
        /// <param name="encoding">
        /// Default Value: mp3
        /// </param>
        /// <param name="expressivity">
        /// Default Value: 0
        /// </param>
        /// <param name="model"></param>
        /// <param name="normalizeVolume">
        /// Default Value: true
        /// </param>
        /// <param name="sampleRate">
        /// Default Value: 24000
        /// </param>
        /// <param name="speed">
        /// Default Value: 1
        /// </param>
        /// <param name="priority"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Deepgram.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Deepgram.SpeakV2AcceptedResponse> Generate2Async(
            string model,

            global::Deepgram.SpeakV2Request request,
            string? callback = default,
            global::Deepgram.V2SpeakPostParametersCallbackMethod? callbackMethod = default,
            bool? mipOptOut = default,
            global::Deepgram.V2SpeakPostParametersTag? tag = default,
            global::Deepgram.V2SpeakPostParametersBitRate? bitRate = default,
            global::Deepgram.V2SpeakPostParametersContainer? container = default,
            global::Deepgram.V2SpeakPostParametersEncoding? encoding = default,
            global::Deepgram.V2SpeakPostParametersExpressivity? expressivity = default,
            bool? normalizeVolume = default,
            global::Deepgram.V2SpeakPostParametersSampleRate? sampleRate = default,
            double? speed = default,
            global::Deepgram.V2SpeakPostParametersPriority? priority = default,
            global::Deepgram.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Flux Text to Speech (batch)<br/>
        /// Synthesize a complete block of text into a single audio response using Deepgram's Flux TTS batch (REST) API. Use this for pre-rendering fixed audio (IVR prompts, notifications, narration) where the whole text is known up front and you don't need incremental playback or interruption.
        /// </summary>
        /// <param name="callback"></param>
        /// <param name="callbackMethod">
        /// Default Value: POST
        /// </param>
        /// <param name="mipOptOut">
        /// Default Value: false
        /// </param>
        /// <param name="tag"></param>
        /// <param name="bitRate">
        /// Default Value: 48000
        /// </param>
        /// <param name="container">
        /// Default Value: wav
        /// </param>
        /// <param name="encoding">
        /// Default Value: mp3
        /// </param>
        /// <param name="expressivity">
        /// Default Value: 0
        /// </param>
        /// <param name="model"></param>
        /// <param name="normalizeVolume">
        /// Default Value: true
        /// </param>
        /// <param name="sampleRate">
        /// Default Value: 24000
        /// </param>
        /// <param name="speed">
        /// Default Value: 1
        /// </param>
        /// <param name="priority"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Deepgram.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Deepgram.AutoSDKHttpResponse<global::Deepgram.SpeakV2AcceptedResponse>> Generate2AsResponseAsync(
            string model,

            global::Deepgram.SpeakV2Request request,
            string? callback = default,
            global::Deepgram.V2SpeakPostParametersCallbackMethod? callbackMethod = default,
            bool? mipOptOut = default,
            global::Deepgram.V2SpeakPostParametersTag? tag = default,
            global::Deepgram.V2SpeakPostParametersBitRate? bitRate = default,
            global::Deepgram.V2SpeakPostParametersContainer? container = default,
            global::Deepgram.V2SpeakPostParametersEncoding? encoding = default,
            global::Deepgram.V2SpeakPostParametersExpressivity? expressivity = default,
            bool? normalizeVolume = default,
            global::Deepgram.V2SpeakPostParametersSampleRate? sampleRate = default,
            double? speed = default,
            global::Deepgram.V2SpeakPostParametersPriority? priority = default,
            global::Deepgram.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Flux Text to Speech (batch)<br/>
        /// Synthesize a complete block of text into a single audio response using Deepgram's Flux TTS batch (REST) API. Use this for pre-rendering fixed audio (IVR prompts, notifications, narration) where the whole text is known up front and you don't need incremental playback or interruption.
        /// </summary>
        /// <param name="callback"></param>
        /// <param name="callbackMethod">
        /// Default Value: POST
        /// </param>
        /// <param name="mipOptOut">
        /// Default Value: false
        /// </param>
        /// <param name="tag"></param>
        /// <param name="bitRate">
        /// Default Value: 48000
        /// </param>
        /// <param name="container">
        /// Default Value: wav
        /// </param>
        /// <param name="encoding">
        /// Default Value: mp3
        /// </param>
        /// <param name="expressivity">
        /// Default Value: 0
        /// </param>
        /// <param name="model"></param>
        /// <param name="normalizeVolume">
        /// Default Value: true
        /// </param>
        /// <param name="sampleRate">
        /// Default Value: 24000
        /// </param>
        /// <param name="speed">
        /// Default Value: 1
        /// </param>
        /// <param name="priority"></param>
        /// <param name="text">
        /// Text to convert to speech. The limit is 2,000 characters per REST request. Requests that exceed the limit return HTTP `413`. Split longer inputs at sentence boundaries into chunks of 2,000 characters or fewer and send each chunk in a separate request. For English, German, Dutch, French, Hindi, Italian, Japanese, Portuguese, Russian and Spanish, the server normalizes the text (numbers, dates, abbreviations) before synthesis; the other languages are in Early Access without text normalization, so write numbers and dates out in words. May contain inline pause controls (`\{pause:500ms\}`, 500-3000 ms in 100 ms steps, at most 8 per request) and inline pronunciation controls (`\{"word": "...", "pronounce": "&lt;IPA&gt;"\}`, Early Access). Pronunciation cannot be combined with pause or with a `speed` other than `1.0`, and `speed` is capped at `1.15` when a pause is present. See [Speed, Pause, Pronunciation](/docs/tts-voice-controls).
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Deepgram.SpeakV2AcceptedResponse> Generate2Async(
            string model,
            string text,
            string? callback = default,
            global::Deepgram.V2SpeakPostParametersCallbackMethod? callbackMethod = default,
            bool? mipOptOut = default,
            global::Deepgram.V2SpeakPostParametersTag? tag = default,
            global::Deepgram.V2SpeakPostParametersBitRate? bitRate = default,
            global::Deepgram.V2SpeakPostParametersContainer? container = default,
            global::Deepgram.V2SpeakPostParametersEncoding? encoding = default,
            global::Deepgram.V2SpeakPostParametersExpressivity? expressivity = default,
            bool? normalizeVolume = default,
            global::Deepgram.V2SpeakPostParametersSampleRate? sampleRate = default,
            double? speed = default,
            global::Deepgram.V2SpeakPostParametersPriority? priority = default,
            global::Deepgram.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}