#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Deepgram
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct AgentThinkModelsV1ResponseModelsItems : global::System.IEquatable<AgentThinkModelsV1ResponseModelsItems>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItemsDiscriminatorProvider? Provider { get; }

        /// <summary>
        /// OpenAI models
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant1? OpenAi { get; init; }
#else
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant1? OpenAi { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(OpenAi))]
#endif
        public bool IsOpenAi => OpenAi != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOpenAi(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant1? value)
        {
            value = OpenAi;
            return IsOpenAi;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant1 PickOpenAi() => OpenAi is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'OpenAi' but the value was {ToString()}.");

        /// <summary>
        /// Anthropic models
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant2? Anthropic { get; init; }
#else
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant2? Anthropic { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Anthropic))]
#endif
        public bool IsAnthropic => Anthropic != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAnthropic(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant2? value)
        {
            value = Anthropic;
            return IsAnthropic;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant2 PickAnthropic() => Anthropic is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Anthropic' but the value was {ToString()}.");

        /// <summary>
        /// Google models
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant3? Google { get; init; }
#else
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant3? Google { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Google))]
#endif
        public bool IsGoogle => Google != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGoogle(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant3? value)
        {
            value = Google;
            return IsGoogle;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant3 PickGoogle() => Google is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Google' but the value was {ToString()}.");

        /// <summary>
        /// Groq models
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant4? Groq { get; init; }
#else
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant4? Groq { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Groq))]
#endif
        public bool IsGroq => Groq != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGroq(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant4? value)
        {
            value = Groq;
            return IsGroq;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant4 PickGroq() => Groq is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Groq' but the value was {ToString()}.");

        /// <summary>
        /// AWS Bedrock models (custom models accepted)
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant5? AwsBedrock { get; init; }
#else
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant5? AwsBedrock { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AwsBedrock))]
#endif
        public bool IsAwsBedrock => AwsBedrock != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAwsBedrock(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant5? value)
        {
            value = AwsBedrock;
            return IsAwsBedrock;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant5 PickAwsBedrock() => AwsBedrock is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AwsBedrock' but the value was {ToString()}.");

        /// <summary>
        /// NVIDIA models
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant6? Nvidia { get; init; }
#else
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant6? Nvidia { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Nvidia))]
#endif
        public bool IsNvidia => Nvidia != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickNvidia(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant6? value)
        {
            value = Nvidia;
            return IsNvidia;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant6 PickNvidia() => Nvidia is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Nvidia' but the value was {ToString()}.");

        /// <summary>
        /// Deepgram models (Early Access)
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant7? Deepgram { get; init; }
#else
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant7? Deepgram { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Deepgram))]
#endif
        public bool IsDeepgram => Deepgram != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickDeepgram(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant7? value)
        {
            value = Deepgram;
            return IsDeepgram;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant7 PickDeepgram() => Deepgram is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Deepgram' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator AgentThinkModelsV1ResponseModelsItems(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant1 value) => new AgentThinkModelsV1ResponseModelsItems((global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant1?(AgentThinkModelsV1ResponseModelsItems @this) => @this.OpenAi;

        /// <summary>
        ///
        /// </summary>
        public AgentThinkModelsV1ResponseModelsItems(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant1? value)
        {
            OpenAi = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AgentThinkModelsV1ResponseModelsItems FromOpenAi(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant1? value) => new AgentThinkModelsV1ResponseModelsItems(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AgentThinkModelsV1ResponseModelsItems(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant2 value) => new AgentThinkModelsV1ResponseModelsItems((global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant2?(AgentThinkModelsV1ResponseModelsItems @this) => @this.Anthropic;

        /// <summary>
        ///
        /// </summary>
        public AgentThinkModelsV1ResponseModelsItems(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant2? value)
        {
            Anthropic = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AgentThinkModelsV1ResponseModelsItems FromAnthropic(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant2? value) => new AgentThinkModelsV1ResponseModelsItems(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AgentThinkModelsV1ResponseModelsItems(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant3 value) => new AgentThinkModelsV1ResponseModelsItems((global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant3?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant3?(AgentThinkModelsV1ResponseModelsItems @this) => @this.Google;

        /// <summary>
        ///
        /// </summary>
        public AgentThinkModelsV1ResponseModelsItems(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant3? value)
        {
            Google = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AgentThinkModelsV1ResponseModelsItems FromGoogle(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant3? value) => new AgentThinkModelsV1ResponseModelsItems(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AgentThinkModelsV1ResponseModelsItems(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant4 value) => new AgentThinkModelsV1ResponseModelsItems((global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant4?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant4?(AgentThinkModelsV1ResponseModelsItems @this) => @this.Groq;

        /// <summary>
        ///
        /// </summary>
        public AgentThinkModelsV1ResponseModelsItems(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant4? value)
        {
            Groq = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AgentThinkModelsV1ResponseModelsItems FromGroq(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant4? value) => new AgentThinkModelsV1ResponseModelsItems(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AgentThinkModelsV1ResponseModelsItems(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant5 value) => new AgentThinkModelsV1ResponseModelsItems((global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant5?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant5?(AgentThinkModelsV1ResponseModelsItems @this) => @this.AwsBedrock;

        /// <summary>
        ///
        /// </summary>
        public AgentThinkModelsV1ResponseModelsItems(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant5? value)
        {
            AwsBedrock = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AgentThinkModelsV1ResponseModelsItems FromAwsBedrock(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant5? value) => new AgentThinkModelsV1ResponseModelsItems(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AgentThinkModelsV1ResponseModelsItems(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant6 value) => new AgentThinkModelsV1ResponseModelsItems((global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant6?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant6?(AgentThinkModelsV1ResponseModelsItems @this) => @this.Nvidia;

        /// <summary>
        ///
        /// </summary>
        public AgentThinkModelsV1ResponseModelsItems(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant6? value)
        {
            Nvidia = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AgentThinkModelsV1ResponseModelsItems FromNvidia(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant6? value) => new AgentThinkModelsV1ResponseModelsItems(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AgentThinkModelsV1ResponseModelsItems(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant7 value) => new AgentThinkModelsV1ResponseModelsItems((global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant7?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant7?(AgentThinkModelsV1ResponseModelsItems @this) => @this.Deepgram;

        /// <summary>
        ///
        /// </summary>
        public AgentThinkModelsV1ResponseModelsItems(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant7? value)
        {
            Deepgram = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AgentThinkModelsV1ResponseModelsItems FromDeepgram(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant7? value) => new AgentThinkModelsV1ResponseModelsItems(value);

        /// <summary>
        ///
        /// </summary>
        public AgentThinkModelsV1ResponseModelsItems(
            global::Deepgram.AgentThinkModelsV1ResponseModelsItemsDiscriminatorProvider? provider,
            global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant1? openAi,
            global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant2? anthropic,
            global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant3? google,
            global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant4? groq,
            global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant5? awsBedrock,
            global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant6? nvidia,
            global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant7? deepgram
            )
        {
            Provider = provider;

            OpenAi = openAi;
            Anthropic = anthropic;
            Google = google;
            Groq = groq;
            AwsBedrock = awsBedrock;
            Nvidia = nvidia;
            Deepgram = deepgram;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Deepgram as object ??
            Nvidia as object ??
            AwsBedrock as object ??
            Groq as object ??
            Google as object ??
            Anthropic as object ??
            OpenAi as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            OpenAi?.ToString() ??
            Anthropic?.ToString() ??
            Google?.ToString() ??
            Groq?.ToString() ??
            AwsBedrock?.ToString() ??
            Nvidia?.ToString() ??
            Deepgram?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsOpenAi && !IsAnthropic && !IsGoogle && !IsGroq && !IsAwsBedrock && !IsNvidia && !IsDeepgram || !IsOpenAi && IsAnthropic && !IsGoogle && !IsGroq && !IsAwsBedrock && !IsNvidia && !IsDeepgram || !IsOpenAi && !IsAnthropic && IsGoogle && !IsGroq && !IsAwsBedrock && !IsNvidia && !IsDeepgram || !IsOpenAi && !IsAnthropic && !IsGoogle && IsGroq && !IsAwsBedrock && !IsNvidia && !IsDeepgram || !IsOpenAi && !IsAnthropic && !IsGoogle && !IsGroq && IsAwsBedrock && !IsNvidia && !IsDeepgram || !IsOpenAi && !IsAnthropic && !IsGoogle && !IsGroq && !IsAwsBedrock && IsNvidia && !IsDeepgram || !IsOpenAi && !IsAnthropic && !IsGoogle && !IsGroq && !IsAwsBedrock && !IsNvidia && IsDeepgram;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant1, TResult>? openAi = null,
            global::System.Func<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant2, TResult>? anthropic = null,
            global::System.Func<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant3, TResult>? google = null,
            global::System.Func<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant4, TResult>? groq = null,
            global::System.Func<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant5, TResult>? awsBedrock = null,
            global::System.Func<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant6, TResult>? nvidia = null,
            global::System.Func<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant7, TResult>? deepgram = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (OpenAi is { } __value0 && openAi != null)
            {
                return openAi(__value0);
            }
            else if (Anthropic is { } __value1 && anthropic != null)
            {
                return anthropic(__value1);
            }
            else if (Google is { } __value2 && google != null)
            {
                return google(__value2);
            }
            else if (Groq is { } __value3 && groq != null)
            {
                return groq(__value3);
            }
            else if (AwsBedrock is { } __value4 && awsBedrock != null)
            {
                return awsBedrock(__value4);
            }
            else if (Nvidia is { } __value5 && nvidia != null)
            {
                return nvidia(__value5);
            }
            else if (Deepgram is { } __value6 && deepgram != null)
            {
                return deepgram(__value6);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant1>? openAi = null,

            global::System.Action<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant2>? anthropic = null,

            global::System.Action<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant3>? google = null,

            global::System.Action<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant4>? groq = null,

            global::System.Action<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant5>? awsBedrock = null,

            global::System.Action<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant6>? nvidia = null,

            global::System.Action<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant7>? deepgram = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (OpenAi is { } __value0)
            {
                openAi?.Invoke(__value0);
            }
            else if (Anthropic is { } __value1)
            {
                anthropic?.Invoke(__value1);
            }
            else if (Google is { } __value2)
            {
                google?.Invoke(__value2);
            }
            else if (Groq is { } __value3)
            {
                groq?.Invoke(__value3);
            }
            else if (AwsBedrock is { } __value4)
            {
                awsBedrock?.Invoke(__value4);
            }
            else if (Nvidia is { } __value5)
            {
                nvidia?.Invoke(__value5);
            }
            else if (Deepgram is { } __value6)
            {
                deepgram?.Invoke(__value6);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant1>? openAi = null,
            global::System.Action<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant2>? anthropic = null,
            global::System.Action<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant3>? google = null,
            global::System.Action<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant4>? groq = null,
            global::System.Action<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant5>? awsBedrock = null,
            global::System.Action<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant6>? nvidia = null,
            global::System.Action<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant7>? deepgram = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (OpenAi is { } __value0)
            {
                openAi?.Invoke(__value0);
            }
            else if (Anthropic is { } __value1)
            {
                anthropic?.Invoke(__value1);
            }
            else if (Google is { } __value2)
            {
                google?.Invoke(__value2);
            }
            else if (Groq is { } __value3)
            {
                groq?.Invoke(__value3);
            }
            else if (AwsBedrock is { } __value4)
            {
                awsBedrock?.Invoke(__value4);
            }
            else if (Nvidia is { } __value5)
            {
                nvidia?.Invoke(__value5);
            }
            else if (Deepgram is { } __value6)
            {
                deepgram?.Invoke(__value6);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                OpenAi,
                typeof(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant1),
                Anthropic,
                typeof(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant2),
                Google,
                typeof(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant3),
                Groq,
                typeof(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant4),
                AwsBedrock,
                typeof(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant5),
                Nvidia,
                typeof(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant6),
                Deepgram,
                typeof(global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant7),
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
        public bool Equals(AgentThinkModelsV1ResponseModelsItems other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant1?>.Default.Equals(OpenAi, other.OpenAi) &&
                global::System.Collections.Generic.EqualityComparer<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant2?>.Default.Equals(Anthropic, other.Anthropic) &&
                global::System.Collections.Generic.EqualityComparer<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant3?>.Default.Equals(Google, other.Google) &&
                global::System.Collections.Generic.EqualityComparer<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant4?>.Default.Equals(Groq, other.Groq) &&
                global::System.Collections.Generic.EqualityComparer<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant5?>.Default.Equals(AwsBedrock, other.AwsBedrock) &&
                global::System.Collections.Generic.EqualityComparer<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant6?>.Default.Equals(Nvidia, other.Nvidia) &&
                global::System.Collections.Generic.EqualityComparer<global::Deepgram.AgentThinkModelsV1ResponseModelsItemsVariant7?>.Default.Equals(Deepgram, other.Deepgram)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(AgentThinkModelsV1ResponseModelsItems obj1, AgentThinkModelsV1ResponseModelsItems obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<AgentThinkModelsV1ResponseModelsItems>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(AgentThinkModelsV1ResponseModelsItems obj1, AgentThinkModelsV1ResponseModelsItems obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is AgentThinkModelsV1ResponseModelsItems o && Equals(o);
        }
    }
}
