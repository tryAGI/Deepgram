#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Deepgram.Realtime
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ThinkSettingsV1Provider : global::System.IEquatable<ThinkSettingsV1Provider>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Deepgram.Realtime.OpenAiThinkProvider? OpenAiThinkProvider { get; init; }
#else
        public global::Deepgram.Realtime.OpenAiThinkProvider? OpenAiThinkProvider { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(OpenAiThinkProvider))]
#endif
        public bool IsOpenAiThinkProvider => OpenAiThinkProvider != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOpenAiThinkProvider(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Deepgram.Realtime.OpenAiThinkProvider? value)
        {
            value = OpenAiThinkProvider;
            return IsOpenAiThinkProvider;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Deepgram.Realtime.OpenAiThinkProvider PickOpenAiThinkProvider() => OpenAiThinkProvider is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'OpenAiThinkProvider' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Deepgram.Realtime.AwsBedrockThinkProvider? AwsBedrockThinkProvider { get; init; }
#else
        public global::Deepgram.Realtime.AwsBedrockThinkProvider? AwsBedrockThinkProvider { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AwsBedrockThinkProvider))]
#endif
        public bool IsAwsBedrockThinkProvider => AwsBedrockThinkProvider != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAwsBedrockThinkProvider(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Deepgram.Realtime.AwsBedrockThinkProvider? value)
        {
            value = AwsBedrockThinkProvider;
            return IsAwsBedrockThinkProvider;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Deepgram.Realtime.AwsBedrockThinkProvider PickAwsBedrockThinkProvider() => AwsBedrockThinkProvider is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AwsBedrockThinkProvider' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Deepgram.Realtime.AnthropicThinkProvider? AnthropicThinkProvider { get; init; }
#else
        public global::Deepgram.Realtime.AnthropicThinkProvider? AnthropicThinkProvider { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AnthropicThinkProvider))]
#endif
        public bool IsAnthropicThinkProvider => AnthropicThinkProvider != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAnthropicThinkProvider(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Deepgram.Realtime.AnthropicThinkProvider? value)
        {
            value = AnthropicThinkProvider;
            return IsAnthropicThinkProvider;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Deepgram.Realtime.AnthropicThinkProvider PickAnthropicThinkProvider() => AnthropicThinkProvider is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AnthropicThinkProvider' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Deepgram.Realtime.GoogleThinkProvider? GoogleThinkProvider { get; init; }
#else
        public global::Deepgram.Realtime.GoogleThinkProvider? GoogleThinkProvider { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GoogleThinkProvider))]
#endif
        public bool IsGoogleThinkProvider => GoogleThinkProvider != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGoogleThinkProvider(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Deepgram.Realtime.GoogleThinkProvider? value)
        {
            value = GoogleThinkProvider;
            return IsGoogleThinkProvider;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Deepgram.Realtime.GoogleThinkProvider PickGoogleThinkProvider() => GoogleThinkProvider is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GoogleThinkProvider' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Deepgram.Realtime.GroqThinkProvider? GroqThinkProvider { get; init; }
#else
        public global::Deepgram.Realtime.GroqThinkProvider? GroqThinkProvider { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GroqThinkProvider))]
#endif
        public bool IsGroqThinkProvider => GroqThinkProvider != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGroqThinkProvider(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Deepgram.Realtime.GroqThinkProvider? value)
        {
            value = GroqThinkProvider;
            return IsGroqThinkProvider;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Deepgram.Realtime.GroqThinkProvider PickGroqThinkProvider() => GroqThinkProvider is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GroqThinkProvider' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Deepgram.Realtime.NvidiaThinkProvider? NvidiaThinkProvider { get; init; }
#else
        public global::Deepgram.Realtime.NvidiaThinkProvider? NvidiaThinkProvider { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(NvidiaThinkProvider))]
#endif
        public bool IsNvidiaThinkProvider => NvidiaThinkProvider != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickNvidiaThinkProvider(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Deepgram.Realtime.NvidiaThinkProvider? value)
        {
            value = NvidiaThinkProvider;
            return IsNvidiaThinkProvider;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Deepgram.Realtime.NvidiaThinkProvider PickNvidiaThinkProvider() => NvidiaThinkProvider is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'NvidiaThinkProvider' but the value was {ToString()}.");

        /// <summary>
        /// Deepgram-hosted language models for the Voice Agent think stage.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Deepgram.Realtime.DeepgramThinkProvider? DeepgramThinkProvider { get; init; }
#else
        public global::Deepgram.Realtime.DeepgramThinkProvider? DeepgramThinkProvider { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(DeepgramThinkProvider))]
#endif
        public bool IsDeepgramThinkProvider => DeepgramThinkProvider != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickDeepgramThinkProvider(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Deepgram.Realtime.DeepgramThinkProvider? value)
        {
            value = DeepgramThinkProvider;
            return IsDeepgramThinkProvider;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Deepgram.Realtime.DeepgramThinkProvider PickDeepgramThinkProvider() => DeepgramThinkProvider is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'DeepgramThinkProvider' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ThinkSettingsV1Provider(global::Deepgram.Realtime.OpenAiThinkProvider value) => new ThinkSettingsV1Provider((global::Deepgram.Realtime.OpenAiThinkProvider?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Deepgram.Realtime.OpenAiThinkProvider?(ThinkSettingsV1Provider @this) => @this.OpenAiThinkProvider;

        /// <summary>
        ///
        /// </summary>
        public ThinkSettingsV1Provider(global::Deepgram.Realtime.OpenAiThinkProvider? value)
        {
            OpenAiThinkProvider = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ThinkSettingsV1Provider FromOpenAiThinkProvider(global::Deepgram.Realtime.OpenAiThinkProvider? value) => new ThinkSettingsV1Provider(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ThinkSettingsV1Provider(global::Deepgram.Realtime.AwsBedrockThinkProvider value) => new ThinkSettingsV1Provider((global::Deepgram.Realtime.AwsBedrockThinkProvider?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Deepgram.Realtime.AwsBedrockThinkProvider?(ThinkSettingsV1Provider @this) => @this.AwsBedrockThinkProvider;

        /// <summary>
        ///
        /// </summary>
        public ThinkSettingsV1Provider(global::Deepgram.Realtime.AwsBedrockThinkProvider? value)
        {
            AwsBedrockThinkProvider = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ThinkSettingsV1Provider FromAwsBedrockThinkProvider(global::Deepgram.Realtime.AwsBedrockThinkProvider? value) => new ThinkSettingsV1Provider(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ThinkSettingsV1Provider(global::Deepgram.Realtime.AnthropicThinkProvider value) => new ThinkSettingsV1Provider((global::Deepgram.Realtime.AnthropicThinkProvider?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Deepgram.Realtime.AnthropicThinkProvider?(ThinkSettingsV1Provider @this) => @this.AnthropicThinkProvider;

        /// <summary>
        ///
        /// </summary>
        public ThinkSettingsV1Provider(global::Deepgram.Realtime.AnthropicThinkProvider? value)
        {
            AnthropicThinkProvider = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ThinkSettingsV1Provider FromAnthropicThinkProvider(global::Deepgram.Realtime.AnthropicThinkProvider? value) => new ThinkSettingsV1Provider(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ThinkSettingsV1Provider(global::Deepgram.Realtime.GoogleThinkProvider value) => new ThinkSettingsV1Provider((global::Deepgram.Realtime.GoogleThinkProvider?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Deepgram.Realtime.GoogleThinkProvider?(ThinkSettingsV1Provider @this) => @this.GoogleThinkProvider;

        /// <summary>
        ///
        /// </summary>
        public ThinkSettingsV1Provider(global::Deepgram.Realtime.GoogleThinkProvider? value)
        {
            GoogleThinkProvider = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ThinkSettingsV1Provider FromGoogleThinkProvider(global::Deepgram.Realtime.GoogleThinkProvider? value) => new ThinkSettingsV1Provider(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ThinkSettingsV1Provider(global::Deepgram.Realtime.GroqThinkProvider value) => new ThinkSettingsV1Provider((global::Deepgram.Realtime.GroqThinkProvider?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Deepgram.Realtime.GroqThinkProvider?(ThinkSettingsV1Provider @this) => @this.GroqThinkProvider;

        /// <summary>
        ///
        /// </summary>
        public ThinkSettingsV1Provider(global::Deepgram.Realtime.GroqThinkProvider? value)
        {
            GroqThinkProvider = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ThinkSettingsV1Provider FromGroqThinkProvider(global::Deepgram.Realtime.GroqThinkProvider? value) => new ThinkSettingsV1Provider(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ThinkSettingsV1Provider(global::Deepgram.Realtime.NvidiaThinkProvider value) => new ThinkSettingsV1Provider((global::Deepgram.Realtime.NvidiaThinkProvider?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Deepgram.Realtime.NvidiaThinkProvider?(ThinkSettingsV1Provider @this) => @this.NvidiaThinkProvider;

        /// <summary>
        ///
        /// </summary>
        public ThinkSettingsV1Provider(global::Deepgram.Realtime.NvidiaThinkProvider? value)
        {
            NvidiaThinkProvider = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ThinkSettingsV1Provider FromNvidiaThinkProvider(global::Deepgram.Realtime.NvidiaThinkProvider? value) => new ThinkSettingsV1Provider(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ThinkSettingsV1Provider(global::Deepgram.Realtime.DeepgramThinkProvider value) => new ThinkSettingsV1Provider((global::Deepgram.Realtime.DeepgramThinkProvider?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Deepgram.Realtime.DeepgramThinkProvider?(ThinkSettingsV1Provider @this) => @this.DeepgramThinkProvider;

        /// <summary>
        ///
        /// </summary>
        public ThinkSettingsV1Provider(global::Deepgram.Realtime.DeepgramThinkProvider? value)
        {
            DeepgramThinkProvider = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ThinkSettingsV1Provider FromDeepgramThinkProvider(global::Deepgram.Realtime.DeepgramThinkProvider? value) => new ThinkSettingsV1Provider(value);

        /// <summary>
        ///
        /// </summary>
        public ThinkSettingsV1Provider(
            global::Deepgram.Realtime.OpenAiThinkProvider? openAiThinkProvider,
            global::Deepgram.Realtime.AwsBedrockThinkProvider? awsBedrockThinkProvider,
            global::Deepgram.Realtime.AnthropicThinkProvider? anthropicThinkProvider,
            global::Deepgram.Realtime.GoogleThinkProvider? googleThinkProvider,
            global::Deepgram.Realtime.GroqThinkProvider? groqThinkProvider,
            global::Deepgram.Realtime.NvidiaThinkProvider? nvidiaThinkProvider,
            global::Deepgram.Realtime.DeepgramThinkProvider? deepgramThinkProvider
            )
        {
            OpenAiThinkProvider = openAiThinkProvider;
            AwsBedrockThinkProvider = awsBedrockThinkProvider;
            AnthropicThinkProvider = anthropicThinkProvider;
            GoogleThinkProvider = googleThinkProvider;
            GroqThinkProvider = groqThinkProvider;
            NvidiaThinkProvider = nvidiaThinkProvider;
            DeepgramThinkProvider = deepgramThinkProvider;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            DeepgramThinkProvider as object ??
            NvidiaThinkProvider as object ??
            GroqThinkProvider as object ??
            GoogleThinkProvider as object ??
            AnthropicThinkProvider as object ??
            AwsBedrockThinkProvider as object ??
            OpenAiThinkProvider as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            OpenAiThinkProvider?.ToString() ??
            AwsBedrockThinkProvider?.ToString() ??
            AnthropicThinkProvider?.ToString() ??
            GoogleThinkProvider?.ToString() ??
            GroqThinkProvider?.ToString() ??
            NvidiaThinkProvider?.ToString() ??
            DeepgramThinkProvider?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsOpenAiThinkProvider && !IsAwsBedrockThinkProvider && !IsAnthropicThinkProvider && !IsGoogleThinkProvider && !IsGroqThinkProvider && !IsNvidiaThinkProvider && !IsDeepgramThinkProvider || !IsOpenAiThinkProvider && IsAwsBedrockThinkProvider && !IsAnthropicThinkProvider && !IsGoogleThinkProvider && !IsGroqThinkProvider && !IsNvidiaThinkProvider && !IsDeepgramThinkProvider || !IsOpenAiThinkProvider && !IsAwsBedrockThinkProvider && IsAnthropicThinkProvider && !IsGoogleThinkProvider && !IsGroqThinkProvider && !IsNvidiaThinkProvider && !IsDeepgramThinkProvider || !IsOpenAiThinkProvider && !IsAwsBedrockThinkProvider && !IsAnthropicThinkProvider && IsGoogleThinkProvider && !IsGroqThinkProvider && !IsNvidiaThinkProvider && !IsDeepgramThinkProvider || !IsOpenAiThinkProvider && !IsAwsBedrockThinkProvider && !IsAnthropicThinkProvider && !IsGoogleThinkProvider && IsGroqThinkProvider && !IsNvidiaThinkProvider && !IsDeepgramThinkProvider || !IsOpenAiThinkProvider && !IsAwsBedrockThinkProvider && !IsAnthropicThinkProvider && !IsGoogleThinkProvider && !IsGroqThinkProvider && IsNvidiaThinkProvider && !IsDeepgramThinkProvider || !IsOpenAiThinkProvider && !IsAwsBedrockThinkProvider && !IsAnthropicThinkProvider && !IsGoogleThinkProvider && !IsGroqThinkProvider && !IsNvidiaThinkProvider && IsDeepgramThinkProvider;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Deepgram.Realtime.OpenAiThinkProvider, TResult>? openAiThinkProvider = null,
            global::System.Func<global::Deepgram.Realtime.AwsBedrockThinkProvider, TResult>? awsBedrockThinkProvider = null,
            global::System.Func<global::Deepgram.Realtime.AnthropicThinkProvider, TResult>? anthropicThinkProvider = null,
            global::System.Func<global::Deepgram.Realtime.GoogleThinkProvider, TResult>? googleThinkProvider = null,
            global::System.Func<global::Deepgram.Realtime.GroqThinkProvider, TResult>? groqThinkProvider = null,
            global::System.Func<global::Deepgram.Realtime.NvidiaThinkProvider, TResult>? nvidiaThinkProvider = null,
            global::System.Func<global::Deepgram.Realtime.DeepgramThinkProvider, TResult>? deepgramThinkProvider = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (OpenAiThinkProvider is { } __value0 && openAiThinkProvider != null)
            {
                return openAiThinkProvider(__value0);
            }
            else if (AwsBedrockThinkProvider is { } __value1 && awsBedrockThinkProvider != null)
            {
                return awsBedrockThinkProvider(__value1);
            }
            else if (AnthropicThinkProvider is { } __value2 && anthropicThinkProvider != null)
            {
                return anthropicThinkProvider(__value2);
            }
            else if (GoogleThinkProvider is { } __value3 && googleThinkProvider != null)
            {
                return googleThinkProvider(__value3);
            }
            else if (GroqThinkProvider is { } __value4 && groqThinkProvider != null)
            {
                return groqThinkProvider(__value4);
            }
            else if (NvidiaThinkProvider is { } __value5 && nvidiaThinkProvider != null)
            {
                return nvidiaThinkProvider(__value5);
            }
            else if (DeepgramThinkProvider is { } __value6 && deepgramThinkProvider != null)
            {
                return deepgramThinkProvider(__value6);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Deepgram.Realtime.OpenAiThinkProvider>? openAiThinkProvider = null,

            global::System.Action<global::Deepgram.Realtime.AwsBedrockThinkProvider>? awsBedrockThinkProvider = null,

            global::System.Action<global::Deepgram.Realtime.AnthropicThinkProvider>? anthropicThinkProvider = null,

            global::System.Action<global::Deepgram.Realtime.GoogleThinkProvider>? googleThinkProvider = null,

            global::System.Action<global::Deepgram.Realtime.GroqThinkProvider>? groqThinkProvider = null,

            global::System.Action<global::Deepgram.Realtime.NvidiaThinkProvider>? nvidiaThinkProvider = null,

            global::System.Action<global::Deepgram.Realtime.DeepgramThinkProvider>? deepgramThinkProvider = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (OpenAiThinkProvider is { } __value0)
            {
                openAiThinkProvider?.Invoke(__value0);
            }
            else if (AwsBedrockThinkProvider is { } __value1)
            {
                awsBedrockThinkProvider?.Invoke(__value1);
            }
            else if (AnthropicThinkProvider is { } __value2)
            {
                anthropicThinkProvider?.Invoke(__value2);
            }
            else if (GoogleThinkProvider is { } __value3)
            {
                googleThinkProvider?.Invoke(__value3);
            }
            else if (GroqThinkProvider is { } __value4)
            {
                groqThinkProvider?.Invoke(__value4);
            }
            else if (NvidiaThinkProvider is { } __value5)
            {
                nvidiaThinkProvider?.Invoke(__value5);
            }
            else if (DeepgramThinkProvider is { } __value6)
            {
                deepgramThinkProvider?.Invoke(__value6);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Deepgram.Realtime.OpenAiThinkProvider>? openAiThinkProvider = null,
            global::System.Action<global::Deepgram.Realtime.AwsBedrockThinkProvider>? awsBedrockThinkProvider = null,
            global::System.Action<global::Deepgram.Realtime.AnthropicThinkProvider>? anthropicThinkProvider = null,
            global::System.Action<global::Deepgram.Realtime.GoogleThinkProvider>? googleThinkProvider = null,
            global::System.Action<global::Deepgram.Realtime.GroqThinkProvider>? groqThinkProvider = null,
            global::System.Action<global::Deepgram.Realtime.NvidiaThinkProvider>? nvidiaThinkProvider = null,
            global::System.Action<global::Deepgram.Realtime.DeepgramThinkProvider>? deepgramThinkProvider = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (OpenAiThinkProvider is { } __value0)
            {
                openAiThinkProvider?.Invoke(__value0);
            }
            else if (AwsBedrockThinkProvider is { } __value1)
            {
                awsBedrockThinkProvider?.Invoke(__value1);
            }
            else if (AnthropicThinkProvider is { } __value2)
            {
                anthropicThinkProvider?.Invoke(__value2);
            }
            else if (GoogleThinkProvider is { } __value3)
            {
                googleThinkProvider?.Invoke(__value3);
            }
            else if (GroqThinkProvider is { } __value4)
            {
                groqThinkProvider?.Invoke(__value4);
            }
            else if (NvidiaThinkProvider is { } __value5)
            {
                nvidiaThinkProvider?.Invoke(__value5);
            }
            else if (DeepgramThinkProvider is { } __value6)
            {
                deepgramThinkProvider?.Invoke(__value6);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                OpenAiThinkProvider,
                typeof(global::Deepgram.Realtime.OpenAiThinkProvider),
                AwsBedrockThinkProvider,
                typeof(global::Deepgram.Realtime.AwsBedrockThinkProvider),
                AnthropicThinkProvider,
                typeof(global::Deepgram.Realtime.AnthropicThinkProvider),
                GoogleThinkProvider,
                typeof(global::Deepgram.Realtime.GoogleThinkProvider),
                GroqThinkProvider,
                typeof(global::Deepgram.Realtime.GroqThinkProvider),
                NvidiaThinkProvider,
                typeof(global::Deepgram.Realtime.NvidiaThinkProvider),
                DeepgramThinkProvider,
                typeof(global::Deepgram.Realtime.DeepgramThinkProvider),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(ThinkSettingsV1Provider other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Deepgram.Realtime.OpenAiThinkProvider?>.Default.Equals(OpenAiThinkProvider, other.OpenAiThinkProvider) &&
                global::System.Collections.Generic.EqualityComparer<global::Deepgram.Realtime.AwsBedrockThinkProvider?>.Default.Equals(AwsBedrockThinkProvider, other.AwsBedrockThinkProvider) &&
                global::System.Collections.Generic.EqualityComparer<global::Deepgram.Realtime.AnthropicThinkProvider?>.Default.Equals(AnthropicThinkProvider, other.AnthropicThinkProvider) &&
                global::System.Collections.Generic.EqualityComparer<global::Deepgram.Realtime.GoogleThinkProvider?>.Default.Equals(GoogleThinkProvider, other.GoogleThinkProvider) &&
                global::System.Collections.Generic.EqualityComparer<global::Deepgram.Realtime.GroqThinkProvider?>.Default.Equals(GroqThinkProvider, other.GroqThinkProvider) &&
                global::System.Collections.Generic.EqualityComparer<global::Deepgram.Realtime.NvidiaThinkProvider?>.Default.Equals(NvidiaThinkProvider, other.NvidiaThinkProvider) &&
                global::System.Collections.Generic.EqualityComparer<global::Deepgram.Realtime.DeepgramThinkProvider?>.Default.Equals(DeepgramThinkProvider, other.DeepgramThinkProvider)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ThinkSettingsV1Provider obj1, ThinkSettingsV1Provider obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ThinkSettingsV1Provider>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ThinkSettingsV1Provider obj1, ThinkSettingsV1Provider obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ThinkSettingsV1Provider o && Equals(o);
        }
    }
}
