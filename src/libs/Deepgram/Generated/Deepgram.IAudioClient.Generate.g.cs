#nullable enable

namespace Deepgram
{
    public partial interface IAudioClient
    {
        /// <summary>
        /// Text to Speech transformation<br/>
        /// Convert text into natural-sounding speech using Deepgram's TTS REST API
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
        /// <param name="model">
        /// Default Value: aura-asteria-en
        /// </param>
        /// <param name="sampleRate">
        /// Default Value: 24000
        /// </param>
        /// <param name="speed">
        /// Default Value: 1
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Deepgram.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> GenerateAsync(

            global::Deepgram.SpeakV1Request request,
            string? callback = default,
            global::Deepgram.V1SpeakPostParametersCallbackMethod? callbackMethod = default,
            bool? mipOptOut = default,
            global::Deepgram.V1SpeakPostParametersTag? tag = default,
            global::Deepgram.V1SpeakPostParametersBitRate? bitRate = default,
            global::Deepgram.V1SpeakPostParametersContainer? container = default,
            global::Deepgram.V1SpeakPostParametersEncoding? encoding = default,
            global::Deepgram.V1SpeakPostParametersModel? model = default,
            global::Deepgram.V1SpeakPostParametersSampleRate? sampleRate = default,
            double? speed = default,
            global::Deepgram.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Text to Speech transformation<br/>
        /// Convert text into natural-sounding speech using Deepgram's TTS REST API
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
        /// <param name="model">
        /// Default Value: aura-asteria-en
        /// </param>
        /// <param name="sampleRate">
        /// Default Value: 24000
        /// </param>
        /// <param name="speed">
        /// Default Value: 1
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Deepgram.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.IO.Stream> GenerateAsStreamAsync(

            global::Deepgram.SpeakV1Request request,
            string? callback = default,
            global::Deepgram.V1SpeakPostParametersCallbackMethod? callbackMethod = default,
            bool? mipOptOut = default,
            global::Deepgram.V1SpeakPostParametersTag? tag = default,
            global::Deepgram.V1SpeakPostParametersBitRate? bitRate = default,
            global::Deepgram.V1SpeakPostParametersContainer? container = default,
            global::Deepgram.V1SpeakPostParametersEncoding? encoding = default,
            global::Deepgram.V1SpeakPostParametersModel? model = default,
            global::Deepgram.V1SpeakPostParametersSampleRate? sampleRate = default,
            double? speed = default,
            global::Deepgram.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Text to Speech transformation<br/>
        /// Convert text into natural-sounding speech using Deepgram's TTS REST API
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
        /// <param name="model">
        /// Default Value: aura-asteria-en
        /// </param>
        /// <param name="sampleRate">
        /// Default Value: 24000
        /// </param>
        /// <param name="speed">
        /// Default Value: 1
        /// </param>
        /// <param name="request"></param>
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Deepgram.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Deepgram.AutoSDKHttpResponse<global::System.IO.Stream>> GenerateAsStreamAsResponseAsync(

            global::Deepgram.SpeakV1Request request,
            string? callback = default,
            global::Deepgram.V1SpeakPostParametersCallbackMethod? callbackMethod = default,
            bool? mipOptOut = default,
            global::Deepgram.V1SpeakPostParametersTag? tag = default,
            global::Deepgram.V1SpeakPostParametersBitRate? bitRate = default,
            global::Deepgram.V1SpeakPostParametersContainer? container = default,
            global::Deepgram.V1SpeakPostParametersEncoding? encoding = default,
            global::Deepgram.V1SpeakPostParametersModel? model = default,
            global::Deepgram.V1SpeakPostParametersSampleRate? sampleRate = default,
            double? speed = default,
            global::Deepgram.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Text to Speech transformation<br/>
        /// Convert text into natural-sounding speech using Deepgram's TTS REST API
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
        /// <param name="model">
        /// Default Value: aura-asteria-en
        /// </param>
        /// <param name="sampleRate">
        /// Default Value: 24000
        /// </param>
        /// <param name="speed">
        /// Default Value: 1
        /// </param>
        /// <param name="request"></param>
        /// <param name="destination">The buffer writer the response body is written to without materializing a byte array.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <exception cref="global::Deepgram.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> GenerateWriteToAsync(

            global::Deepgram.SpeakV1Request request,
            global::System.Buffers.IBufferWriter<byte> destination,
            string? callback = default,
            global::Deepgram.V1SpeakPostParametersCallbackMethod? callbackMethod = default,
            bool? mipOptOut = default,
            global::Deepgram.V1SpeakPostParametersTag? tag = default,
            global::Deepgram.V1SpeakPostParametersBitRate? bitRate = default,
            global::Deepgram.V1SpeakPostParametersContainer? container = default,
            global::Deepgram.V1SpeakPostParametersEncoding? encoding = default,
            global::Deepgram.V1SpeakPostParametersModel? model = default,
            global::Deepgram.V1SpeakPostParametersSampleRate? sampleRate = default,
            double? speed = default,
            global::Deepgram.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Text to Speech transformation<br/>
        /// Convert text into natural-sounding speech using Deepgram's TTS REST API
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
        /// <param name="model">
        /// Default Value: aura-asteria-en
        /// </param>
        /// <param name="sampleRate">
        /// Default Value: 24000
        /// </param>
        /// <param name="speed">
        /// Default Value: 1
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Deepgram.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Deepgram.AutoSDKHttpResponse<byte[]>> GenerateAsResponseAsync(

            global::Deepgram.SpeakV1Request request,
            string? callback = default,
            global::Deepgram.V1SpeakPostParametersCallbackMethod? callbackMethod = default,
            bool? mipOptOut = default,
            global::Deepgram.V1SpeakPostParametersTag? tag = default,
            global::Deepgram.V1SpeakPostParametersBitRate? bitRate = default,
            global::Deepgram.V1SpeakPostParametersContainer? container = default,
            global::Deepgram.V1SpeakPostParametersEncoding? encoding = default,
            global::Deepgram.V1SpeakPostParametersModel? model = default,
            global::Deepgram.V1SpeakPostParametersSampleRate? sampleRate = default,
            double? speed = default,
            global::Deepgram.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Text to Speech transformation<br/>
        /// Convert text into natural-sounding speech using Deepgram's TTS REST API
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
        /// <param name="model">
        /// Default Value: aura-asteria-en
        /// </param>
        /// <param name="sampleRate">
        /// Default Value: 24000
        /// </param>
        /// <param name="speed">
        /// Default Value: 1
        /// </param>
        /// <param name="text">
        /// Text to convert to speech. The limit is 2,000 characters per REST request. Requests that exceed the limit return HTTP `413`. Split longer inputs at sentence boundaries into chunks of 2,000 characters or fewer and send each chunk in a separate request.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<byte[]> GenerateAsync(
            string text,
            string? callback = default,
            global::Deepgram.V1SpeakPostParametersCallbackMethod? callbackMethod = default,
            bool? mipOptOut = default,
            global::Deepgram.V1SpeakPostParametersTag? tag = default,
            global::Deepgram.V1SpeakPostParametersBitRate? bitRate = default,
            global::Deepgram.V1SpeakPostParametersContainer? container = default,
            global::Deepgram.V1SpeakPostParametersEncoding? encoding = default,
            global::Deepgram.V1SpeakPostParametersModel? model = default,
            global::Deepgram.V1SpeakPostParametersSampleRate? sampleRate = default,
            double? speed = default,
            global::Deepgram.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}