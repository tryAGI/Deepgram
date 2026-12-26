
namespace Deepgram;

public sealed partial class MediaClient
{
    /// <summary>
    /// Transcribe pre-recorded audio taken as borrowed memory: the
    /// bytes are streamed to the transport as the raw request body of
    /// <c>POST /v1/listen</c> without the SDK copying them into a
    /// <see cref="byte"/> array.
    /// </summary>
    /// <remarks>
    /// The generated client only exposes the URL-based form of this
    /// endpoint (a JSON body naming an audio URL); the binary-upload form,
    /// where the audio itself is the request body with its media type as
    /// <paramref name="contentType"/>, is not in the generated surface. This
    /// handwritten overload adds it for callers holding the audio in rented
    /// or segmented memory. The common knobs are parameters; every other
    /// <c>/v1/listen</c> query parameter can be passed through
    /// <see cref="AutoSDKRequestOptions.QueryParameters"/>.
    /// The audio memory is borrowed: the SDK only reads it while a request
    /// attempt is being sent, never retains or copies it, so it must stay alive
    /// and unmodified until the returned task completes, including any
    /// retries, where each attempt builds a fresh request and content over the
    /// same memory. Authorization, headers, query parameters, timeout, hooks
    /// and retry policy match the generated overload, which is unchanged.
    /// </remarks>
    /// <param name="audio">The borrowed audio bytes.</param>
    /// <param name="contentType">Media type of the audio, for example "audio/wav" or "audio/mpeg".</param>
    /// <param name="model">Optional model query parameter.</param>
    /// <param name="language">Optional language query parameter.</param>
    /// <param name="smartFormat">Optional smart_format query parameter.</param>
    /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout and retries.</param>
    /// <param name="cancellationToken">The token to cancel the operation with.</param>
    /// <exception cref="ApiException">The server returned a non-success status code.</exception>
    public async Task<ListenV1MediaTranscribeResponse200> TranscribeAsync(
        ReadOnlyMemory<byte> audio,
        string contentType,
        string? model = default,
        string? language = default,
        bool? smartFormat = default,
        AutoSDKRequestOptions? requestOptions = default,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(contentType);

        PrepareArguments(client: HttpClient);
        // The generated PrepareTranscribeArguments/PrepareTranscribeRequest
        // partial methods describe the URL-based request, so they are not
        // invoked for this binary-upload overload.
        // PrepareArguments/PrepareRequest still run.
        var authorizations = EndPointSecurityResolver.ResolveAuthorizations(
            availableAuthorizations: Authorizations,
            securityRequirements: s_TranscribeSecurityRequirements,
            operationName: nameof(TranscribeAsync));

        using var timeoutCancellationTokenSource =
            AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
        var effectiveCancellationToken =
            timeoutCancellationTokenSource?.Token ?? cancellationToken;
        var maxAttempts = AutoSDKRequestOptionsSupport.GetMaxAttempts(
            clientOptions: Options,
            requestOptions: requestOptions,
            supportsRetry: true);

        HttpRequestMessage CreateHttpRequest()
        {
            var pathBuilder = new PathBuilder(
                path: "/v1/listen",
                baseUri: HttpClient.BaseAddress ?? new Uri(DefaultBaseUrl));
            pathBuilder
                .AddOptionalParameter("model", model)
                .AddOptionalParameter("language", language)
                .AddOptionalParameter(
                    "smart_format", smartFormat is null ? null : smartFormat.Value ? "true" : "false");
            var path = AutoSDKRequestOptionsSupport.AppendQueryParameters(
                path: pathBuilder.ToString(),
                clientParameters: Options.QueryParameters,
                requestParameters: requestOptions?.QueryParameters);

            var httpRequest = new HttpRequestMessage(
                method: HttpMethod.Post,
                requestUri: new Uri(path, UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
            httpRequest.Version = System.Net.HttpVersion.Version11;
            httpRequest.VersionPolicy = HttpVersionPolicy.RequestVersionOrHigher;
#endif
            foreach (var authorization in authorizations)
            {
                if (authorization.Type == "Http" ||
                    authorization.Type == "OAuth2" ||
                    authorization.Type == "OpenIdConnect")
                {
                    httpRequest.Headers.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue(
                            scheme: authorization.Name,
                            parameter: authorization.Value);
                }
                else if (authorization.Type == "ApiKey" &&
                         authorization.Location == "Header")
                {
                    httpRequest.Headers.Add(authorization.Name, authorization.Value);
                }
            }

            httpRequest.Content = CreateContent();
            AutoSDKRequestOptionsSupport.ApplyHeaders(
                request: httpRequest,
                clientHeaders: Options.Headers,
                requestHeaders: requestOptions?.Headers);

            PrepareRequest(client: HttpClient, request: httpRequest);

            return httpRequest;
        }

        HttpContent CreateContent()
        {
            return new BorrowedRawContent(audio, contentType);
        }

        AutoSDKHookContext HookContext(
            HttpRequestMessage httpRequest,
            HttpResponseMessage? response,
            Exception? exception,
            int attempt,
            bool willRetry,
            TimeSpan? retryDelay,
            string retryReason) =>
            AutoSDKRequestOptionsSupport.CreateHookContext(
                operationId: "Transcribe",
                methodName: nameof(TranscribeAsync),
                pathTemplate: "/v1/listen",
                httpMethod: "POST",
                baseUri: BaseUri,
                request: httpRequest,
                response: response,
                exception: exception,
                clientOptions: Options,
                requestOptions: requestOptions,
                attempt: attempt,
                maxAttempts: maxAttempts,
                willRetry: willRetry,
                retryDelay: retryDelay,
                retryReason: retryReason,
                cancellationToken: effectiveCancellationToken);

        for (var attempt = 1; ; attempt++)
        {
            using var httpRequest = CreateHttpRequest();
            await AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                clientOptions: Options,
                context: HookContext(
                    httpRequest, null, null, attempt,
                    willRetry: false, retryDelay: null, retryReason: string.Empty))
                .ConfigureAwait(false);

            HttpResponseMessage httpResponse;
            try
            {
                httpResponse = await HttpClient.SendAsync(
                    request: httpRequest,
                    completionOption: HttpCompletionOption.ResponseContentRead,
                    cancellationToken: effectiveCancellationToken).ConfigureAwait(false);
            }
#pragma warning disable CA1031 // The hook must observe every send failure; the original exception is rethrown or retried.
            catch (Exception exception)
#pragma warning restore CA1031
            {
                var willRetry = attempt < maxAttempts &&
                    exception is HttpRequestException &&
                    !effectiveCancellationToken.IsCancellationRequested;
                var retryDelay = willRetry
                    ? AutoSDKRequestOptionsSupport.GetRetryDelay(
                        clientOptions: Options,
                        requestOptions: requestOptions,
                        response: null,
                        attempt: attempt)
                    : (TimeSpan?)null;
                await AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                    clientOptions: Options,
                    context: HookContext(
                        httpRequest, null, exception, attempt,
                        willRetry, retryDelay, retryReason: "exception"))
                    .ConfigureAwait(false);
                if (!willRetry)
                {
                    throw;
                }

                await AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                    retryDelay: retryDelay ?? TimeSpan.Zero,
                    cancellationToken: effectiveCancellationToken).ConfigureAwait(false);
                continue;
            }

            using (httpResponse)
            {
                if (attempt < maxAttempts &&
                    AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(httpResponse.StatusCode))
                {
                    var retryDelay = AutoSDKRequestOptionsSupport.GetRetryDelay(
                        clientOptions: Options,
                        requestOptions: requestOptions,
                        response: httpResponse,
                        attempt: attempt);
                    await AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                        clientOptions: Options,
                        context: HookContext(
                            httpRequest, httpResponse, null, attempt,
                            willRetry: true, retryDelay,
                            retryReason: "status:" + ((int)httpResponse.StatusCode)
                                .ToString(System.Globalization.CultureInfo.InvariantCulture)))
                        .ConfigureAwait(false);
                    await AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                        retryDelay: retryDelay,
                        cancellationToken: effectiveCancellationToken).ConfigureAwait(false);
                    continue;
                }

                ProcessResponse(client: HttpClient, response: httpResponse);
                ProcessTranscribeResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: httpResponse);
                var content = httpResponse.Content is null
                    ? string.Empty
                    : await httpResponse.Content
                        .ReadAsStringAsync(effectiveCancellationToken)
                        .ConfigureAwait(false);
                ProcessResponseContent(
                    client: HttpClient,
                    response: httpResponse,
                    content: ref content);
                ProcessTranscribeResponseContent(
                    httpClient: HttpClient,
                    httpResponseMessage: httpResponse,
                    content: ref content);
                if (!httpResponse.IsSuccessStatusCode)
                {
                    await AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                        clientOptions: Options,
                        context: HookContext(
                            httpRequest, httpResponse, null, attempt,
                            willRetry: false, retryDelay: null, retryReason: string.Empty))
                        .ConfigureAwait(false);
                    throw ApiException.Create(
                        statusCode: httpResponse.StatusCode,
                        message: content.Length > 0
                            ? content
                            : httpResponse.ReasonPhrase ?? string.Empty,
                        innerException: null,
                        responseBody: content,
                        responseHeaders: httpResponse.Headers.ToDictionary(
                            h => h.Key,
                            h => h.Value));
                }

                await AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                    clientOptions: Options,
                    context: HookContext(
                        httpRequest, httpResponse, null, attempt,
                        willRetry: false, retryDelay: null, retryReason: string.Empty))
                    .ConfigureAwait(false);

                return ListenV1MediaTranscribeResponse200.FromJson(content, JsonSerializerContext)
                    ?? throw new InvalidOperationException(
                        $"Response deserialization failed for \"{content}\"");
            }
        }
    }
}
