
#nullable enable

namespace Deepgram
{
    public partial class AudioClient
    {


        private static readonly global::Deepgram.EndPointSecurityRequirement s_Generate2SecurityRequirement0 =
            new global::Deepgram.EndPointSecurityRequirement
            {
                Authorizations = new global::Deepgram.EndPointAuthorizationRequirement[]
                {                    new global::Deepgram.EndPointAuthorizationRequirement
                    {
                        Type = "Http",
                        SchemeId = "HttpToken",
                        Location = "Header",
                        Name = "Token",
                        FriendlyName = "Token",
                    },
                },
            };
        private static readonly global::Deepgram.EndPointSecurityRequirement[] s_Generate2SecurityRequirements =
            new global::Deepgram.EndPointSecurityRequirement[]
            {                s_Generate2SecurityRequirement0,
            };
        partial void PrepareGenerate2Arguments(
            global::System.Net.Http.HttpClient httpClient,
            ref string? callback,
            ref global::Deepgram.V2SpeakPostParametersCallbackMethod? callbackMethod,
            ref bool? mipOptOut,
            ref global::Deepgram.V2SpeakPostParametersTag? tag,
            ref global::Deepgram.V2SpeakPostParametersBitRate? bitRate,
            ref global::Deepgram.V2SpeakPostParametersContainer? container,
            ref global::Deepgram.V2SpeakPostParametersEncoding? encoding,
            ref global::Deepgram.V2SpeakPostParametersExpressivity? expressivity,
            ref string model,
            ref bool? normalizeVolume,
            ref global::Deepgram.V2SpeakPostParametersSampleRate? sampleRate,
            ref double? speed,
            ref global::Deepgram.V2SpeakPostParametersPriority? priority,
            global::Deepgram.SpeakV2Request request);
        partial void PrepareGenerate2Request(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            string? callback,
            global::Deepgram.V2SpeakPostParametersCallbackMethod? callbackMethod,
            bool? mipOptOut,
            global::Deepgram.V2SpeakPostParametersTag? tag,
            global::Deepgram.V2SpeakPostParametersBitRate? bitRate,
            global::Deepgram.V2SpeakPostParametersContainer? container,
            global::Deepgram.V2SpeakPostParametersEncoding? encoding,
            global::Deepgram.V2SpeakPostParametersExpressivity? expressivity,
            string model,
            bool? normalizeVolume,
            global::Deepgram.V2SpeakPostParametersSampleRate? sampleRate,
            double? speed,
            global::Deepgram.V2SpeakPostParametersPriority? priority,
            global::Deepgram.SpeakV2Request request);
        partial void ProcessGenerate2Response(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessGenerate2ResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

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
        public async global::System.Threading.Tasks.Task<global::Deepgram.SpeakV2AcceptedResponse> Generate2Async(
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
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await Generate2AsResponseAsync(
                model: model,

                request: request,
                callback: callback,
                callbackMethod: callbackMethod,
                mipOptOut: mipOptOut,
                tag: tag,
                bitRate: bitRate,
                container: container,
                encoding: encoding,
                expressivity: expressivity,
                normalizeVolume: normalizeVolume,
                sampleRate: sampleRate,
                speed: speed,
                priority: priority,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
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
        public async global::System.Threading.Tasks.Task<global::Deepgram.AutoSDKHttpResponse<global::Deepgram.SpeakV2AcceptedResponse>> Generate2AsResponseAsync(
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
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            request = request ?? throw new global::System.ArgumentNullException(nameof(request));

            PrepareArguments(
                client: HttpClient);
            PrepareGenerate2Arguments(
                httpClient: HttpClient,
                callback: ref callback,
                callbackMethod: ref callbackMethod,
                mipOptOut: ref mipOptOut,
                tag: ref tag,
                bitRate: ref bitRate,
                container: ref container,
                encoding: ref encoding,
                expressivity: ref expressivity,
                model: ref model,
                normalizeVolume: ref normalizeVolume,
                sampleRate: ref sampleRate,
                speed: ref speed,
                priority: ref priority,
                request: request);


            var __authorizations = global::Deepgram.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_Generate2SecurityRequirements,
                operationName: "Generate2Async");

            using var __timeoutCancellationTokenSource = global::Deepgram.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::Deepgram.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::Deepgram.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: true);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::Deepgram.PathBuilder(
                                path: "/v2/speak",
                                baseUri: HttpClient.BaseAddress ?? new global::System.Uri("https://api.deepgram.com/", global::System.UriKind.RelativeOrAbsolute));
                            __pathBuilder
                                .AddOptionalParameter("callback", callback)
                                .AddOptionalParameter("callback_method", callbackMethod?.ToValueString())
                                .AddOptionalParameter("mip_opt_out", mipOptOut?.ToString().ToLowerInvariant())
                                .AddOptionalParameter("tag", tag?.Match(
                static x => (global::System.Collections.Generic.IEnumerable<string?>)new string?[] { x },
                static x => (global::System.Collections.Generic.IEnumerable<string?>)global::System.Linq.Enumerable.Select(x, static item => item),
                validate: false), delimiter: ",", explode: true)
                                .AddOptionalParameter("bit_rate", bitRate?.ToString())
                                .AddOptionalParameter("container", container?.ToString())
                                .AddOptionalParameter("encoding", encoding?.ToString())
                                .AddOptionalParameter("expressivity", expressivity?.ToValueString())
                                .AddRequiredParameter("model", model)
                                .AddOptionalParameter("normalize_volume", normalizeVolume?.ToString().ToLowerInvariant())
                                .AddOptionalParameter("sample_rate", sampleRate?.ToString())
                                .AddOptionalParameter("speed", speed?.ToString())
                                .AddOptionalParameter("priority", priority?.ToValueString())
                                ;
                            var __path = __pathBuilder.ToString();
                __path = global::Deepgram.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Post,
                    requestUri: new global::System.Uri(__path, global::System.UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
                __httpRequest.Version = global::System.Net.HttpVersion.Version11;
                __httpRequest.VersionPolicy = global::System.Net.Http.HttpVersionPolicy.RequestVersionOrHigher;
#endif

            foreach (var __authorization in __authorizations)
            {
                if (__authorization.Type == "Http" ||
                    __authorization.Type == "OAuth2" ||
                    __authorization.Type == "OpenIdConnect")
                {
                    __httpRequest.Headers.Authorization = new global::System.Net.Http.Headers.AuthenticationHeaderValue(
                        scheme: __authorization.Name,
                        parameter: __authorization.Value);
                }
                else if (__authorization.Type == "ApiKey" &&
                         __authorization.Location == "Header")
                {
                    __httpRequest.Headers.Add(__authorization.Name, __authorization.Value);
                }
            }
                            var __httpRequestContentBody = request.ToJson(JsonSerializerContext);
                            var __httpRequestContent = new global::System.Net.Http.StringContent(
                                content: __httpRequestContentBody,
                                encoding: global::System.Text.Encoding.UTF8,
                                mediaType: "application/json");
                            __httpRequest.Content = __httpRequestContent;
                global::Deepgram.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareGenerate2Request(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    callback: callback,
                    callbackMethod: callbackMethod,
                    mipOptOut: mipOptOut,
                    tag: tag,
                    bitRate: bitRate,
                    container: container,
                    encoding: encoding,
                    expressivity: expressivity,
                    model: model,
                    normalizeVolume: normalizeVolume,
                    sampleRate: sampleRate,
                    speed: speed,
                    priority: priority,
                    request: request);

                return __httpRequest;
            }

            global::System.Net.Http.HttpRequestMessage? __httpRequest = null;
            global::System.Net.Http.HttpResponseMessage? __response = null;
            var __attemptNumber = 0;
            try
            {
                for (var __attempt = 1; __attempt <= __maxAttempts; __attempt++)
                {
                    __attemptNumber = __attempt;
                    __httpRequest = __CreateHttpRequest();
                    await global::Deepgram.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::Deepgram.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "Generate2",
                                methodName: "Generate2Async",
                                pathTemplate: "\"/v2/speak\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                    try
                    {
                        __response = await HttpClient.SendAsync(
                request: __httpRequest,
                completionOption: global::Deepgram.AutoSDKRequestOptionsSupport.GetCompletionOption(clientOptions: Options, requestOptions: requestOptions, fallbackValue: global::System.Net.Http.HttpCompletionOption.ResponseContentRead),
                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                    }
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {
                        var __retryDelay = global::Deepgram.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::Deepgram.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::Deepgram.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "Generate2",
                                methodName: "Generate2Async",
                                pathTemplate: "\"/v2/speak\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: __exception,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: __willRetry,
                                retryDelay: __willRetry ? __retryDelay : (global::System.TimeSpan?)null,
                                retryReason: "exception",
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        if (!__willRetry)
                        {
                            throw;
                        }

                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::Deepgram.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    if (__response != null &&
                        (requestOptions?.OnResponseHeadersAsync is not null ||
                         Options.OnResponseHeadersAsync is not null))
                    {
                        try
                        {
                            await global::Deepgram.AutoSDKRequestOptionsSupport.OnResponseHeadersAsync(
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                response: __response,
                                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        }
                        catch
                        {
                            __response.Dispose();
                            __response = null;
                            throw;
                        }
                    }

                    if (__response != null &&
                        __attempt < __maxAttempts &&
                        global::Deepgram.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::Deepgram.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::Deepgram.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::Deepgram.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "Generate2",
                                methodName: "Generate2Async",
                                pathTemplate: "\"/v2/speak\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: true,
                                retryDelay: __retryDelay,
                                retryReason: "status:" + ((int)__response.StatusCode).ToString(global::System.Globalization.CultureInfo.InvariantCulture),
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        __response.Dispose();
                        __response = null;
                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::Deepgram.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    break;
                }

                if (__response == null)
                {
                    throw new global::System.InvalidOperationException("No response received.");
                }

                using (__response)
                {

                ProcessResponse(
                    client: HttpClient,
                    response: __response);
                ProcessGenerate2Response(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::Deepgram.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::Deepgram.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "Generate2",
                                methodName: "Generate2Async",
                                pathTemplate: "\"/v2/speak\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                else
                {
                    await global::Deepgram.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::Deepgram.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "Generate2",
                                methodName: "Generate2Async",
                                pathTemplate: "\"/v2/speak\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                            // Invalid Request. Inline control violations return a structured error whose `err_code` names the rule: `CONTROL_COMBINATION_INVALID` (pronunciation combined with speed or pause, or all three together), `PAUSE_SPEED_CAP_EXCEEDED` (a pause marker with `speed` above `1.15`), `BREAK_OUT_OF_RANGE` (a pause outside 500-3000 ms), `BREAK_INCREMENT_INVALID` (a pause off the 100 ms grid), `BREAKS_LIMIT_EXCEEDED` (more than 8 pause markers, or two pauses with no text between them), `BREAK_SYNTAX_INVALID` (a malformed pause marker, such as a simple marker without backslashes or an escaped structured marker), plus the existing pronunciation and speed codes. A `speed` of `1.0` does not count as a speed control for the combination rules. See [Speed, Pause, Pronunciation](/docs/tts-voice-controls).
                            if ((int)__response.StatusCode == 400)
                            {
                                string? __content_400 = null;
                                global::System.Exception? __exception_400 = null;
                                global::Deepgram.ErrorResponse? __value_400 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::Deepgram.ErrorResponse.FromJson(__content_400, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::Deepgram.ErrorResponse.FromJson(__content_400, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_400 = __ex;
                                }


                                throw global::Deepgram.ApiException<global::Deepgram.ErrorResponse?>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_400 is { Length: > 0 } ? __content_400 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_400,
                                    responseBody: __content_400,
                                    responseObject: __value_400,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                            if (__effectiveReadResponseAsString)
                            {
                                var __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                ProcessResponseContent(
                                    client: HttpClient,
                                    response: __response,
                                    content: ref __content);
                                ProcessGenerate2ResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::Deepgram.SpeakV2AcceptedResponse.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::Deepgram.AutoSDKHttpResponse<global::Deepgram.SpeakV2AcceptedResponse>(
                                        statusCode: __response.StatusCode,
                                        headers: global::Deepgram.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    throw global::Deepgram.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }
                            else
                            {
                                try
                                {
                                    __response.EnsureSuccessStatusCode();
                                    using var __content = await __response.Content.ReadAsStreamAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);

                                    var __value = await global::Deepgram.SpeakV2AcceptedResponse.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::Deepgram.AutoSDKHttpResponse<global::Deepgram.SpeakV2AcceptedResponse>(
                                        statusCode: __response.StatusCode,
                                        headers: global::Deepgram.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    string? __content = null;
                                    try
                                    {
                                        __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                            __effectiveCancellationToken
                #endif
                                        ).ConfigureAwait(false);
                                    }
                                    catch (global::System.Exception)
                                    {
                                    }

                                    throw global::Deepgram.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }

                }
            }
            finally
            {
                __httpRequest?.Dispose();
            }
        }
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
        public async global::System.Threading.Tasks.Task<global::Deepgram.SpeakV2AcceptedResponse> Generate2Async(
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
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __request = new global::Deepgram.SpeakV2Request
            {
                Text = text,
            };

            return await Generate2Async(
                callback: callback,
                callbackMethod: callbackMethod,
                mipOptOut: mipOptOut,
                tag: tag,
                bitRate: bitRate,
                container: container,
                encoding: encoding,
                expressivity: expressivity,
                model: model,
                normalizeVolume: normalizeVolume,
                sampleRate: sampleRate,
                speed: speed,
                priority: priority,
                request: __request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken).ConfigureAwait(false);
        }
    }
}