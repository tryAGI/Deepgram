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
        /// OpenAI models
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItems0? AgentThinkModelsV1ResponseModelsItems0 { get; init; }
#else
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItems0? AgentThinkModelsV1ResponseModelsItems0 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AgentThinkModelsV1ResponseModelsItems0))]
#endif
        public bool IsAgentThinkModelsV1ResponseModelsItems0 => AgentThinkModelsV1ResponseModelsItems0 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAgentThinkModelsV1ResponseModelsItems0(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Deepgram.AgentThinkModelsV1ResponseModelsItems0? value)
        {
            value = AgentThinkModelsV1ResponseModelsItems0;
            return IsAgentThinkModelsV1ResponseModelsItems0;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItems0 PickAgentThinkModelsV1ResponseModelsItems0() => AgentThinkModelsV1ResponseModelsItems0 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AgentThinkModelsV1ResponseModelsItems0' but the value was {ToString()}.");

        /// <summary>
        /// Anthropic models
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItems1? AgentThinkModelsV1ResponseModelsItems1 { get; init; }
#else
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItems1? AgentThinkModelsV1ResponseModelsItems1 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AgentThinkModelsV1ResponseModelsItems1))]
#endif
        public bool IsAgentThinkModelsV1ResponseModelsItems1 => AgentThinkModelsV1ResponseModelsItems1 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAgentThinkModelsV1ResponseModelsItems1(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Deepgram.AgentThinkModelsV1ResponseModelsItems1? value)
        {
            value = AgentThinkModelsV1ResponseModelsItems1;
            return IsAgentThinkModelsV1ResponseModelsItems1;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItems1 PickAgentThinkModelsV1ResponseModelsItems1() => AgentThinkModelsV1ResponseModelsItems1 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AgentThinkModelsV1ResponseModelsItems1' but the value was {ToString()}.");

        /// <summary>
        /// Google models
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItems2? AgentThinkModelsV1ResponseModelsItems2 { get; init; }
#else
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItems2? AgentThinkModelsV1ResponseModelsItems2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AgentThinkModelsV1ResponseModelsItems2))]
#endif
        public bool IsAgentThinkModelsV1ResponseModelsItems2 => AgentThinkModelsV1ResponseModelsItems2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAgentThinkModelsV1ResponseModelsItems2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Deepgram.AgentThinkModelsV1ResponseModelsItems2? value)
        {
            value = AgentThinkModelsV1ResponseModelsItems2;
            return IsAgentThinkModelsV1ResponseModelsItems2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItems2 PickAgentThinkModelsV1ResponseModelsItems2() => AgentThinkModelsV1ResponseModelsItems2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AgentThinkModelsV1ResponseModelsItems2' but the value was {ToString()}.");

        /// <summary>
        /// Groq models
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItems3? AgentThinkModelsV1ResponseModelsItems3 { get; init; }
#else
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItems3? AgentThinkModelsV1ResponseModelsItems3 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AgentThinkModelsV1ResponseModelsItems3))]
#endif
        public bool IsAgentThinkModelsV1ResponseModelsItems3 => AgentThinkModelsV1ResponseModelsItems3 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAgentThinkModelsV1ResponseModelsItems3(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Deepgram.AgentThinkModelsV1ResponseModelsItems3? value)
        {
            value = AgentThinkModelsV1ResponseModelsItems3;
            return IsAgentThinkModelsV1ResponseModelsItems3;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItems3 PickAgentThinkModelsV1ResponseModelsItems3() => AgentThinkModelsV1ResponseModelsItems3 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AgentThinkModelsV1ResponseModelsItems3' but the value was {ToString()}.");

        /// <summary>
        /// AWS Bedrock models (custom models accepted)
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItems4? AgentThinkModelsV1ResponseModelsItems4 { get; init; }
#else
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItems4? AgentThinkModelsV1ResponseModelsItems4 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AgentThinkModelsV1ResponseModelsItems4))]
#endif
        public bool IsAgentThinkModelsV1ResponseModelsItems4 => AgentThinkModelsV1ResponseModelsItems4 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAgentThinkModelsV1ResponseModelsItems4(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Deepgram.AgentThinkModelsV1ResponseModelsItems4? value)
        {
            value = AgentThinkModelsV1ResponseModelsItems4;
            return IsAgentThinkModelsV1ResponseModelsItems4;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItems4 PickAgentThinkModelsV1ResponseModelsItems4() => AgentThinkModelsV1ResponseModelsItems4 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AgentThinkModelsV1ResponseModelsItems4' but the value was {ToString()}.");

        /// <summary>
        /// NVIDIA models
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItems5? AgentThinkModelsV1ResponseModelsItems5 { get; init; }
#else
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItems5? AgentThinkModelsV1ResponseModelsItems5 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AgentThinkModelsV1ResponseModelsItems5))]
#endif
        public bool IsAgentThinkModelsV1ResponseModelsItems5 => AgentThinkModelsV1ResponseModelsItems5 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAgentThinkModelsV1ResponseModelsItems5(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Deepgram.AgentThinkModelsV1ResponseModelsItems5? value)
        {
            value = AgentThinkModelsV1ResponseModelsItems5;
            return IsAgentThinkModelsV1ResponseModelsItems5;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItems5 PickAgentThinkModelsV1ResponseModelsItems5() => AgentThinkModelsV1ResponseModelsItems5 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AgentThinkModelsV1ResponseModelsItems5' but the value was {ToString()}.");

        /// <summary>
        /// Deepgram models (Early Access)
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItems6? AgentThinkModelsV1ResponseModelsItems6 { get; init; }
#else
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItems6? AgentThinkModelsV1ResponseModelsItems6 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AgentThinkModelsV1ResponseModelsItems6))]
#endif
        public bool IsAgentThinkModelsV1ResponseModelsItems6 => AgentThinkModelsV1ResponseModelsItems6 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAgentThinkModelsV1ResponseModelsItems6(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Deepgram.AgentThinkModelsV1ResponseModelsItems6? value)
        {
            value = AgentThinkModelsV1ResponseModelsItems6;
            return IsAgentThinkModelsV1ResponseModelsItems6;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Deepgram.AgentThinkModelsV1ResponseModelsItems6 PickAgentThinkModelsV1ResponseModelsItems6() => AgentThinkModelsV1ResponseModelsItems6 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AgentThinkModelsV1ResponseModelsItems6' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator AgentThinkModelsV1ResponseModelsItems(global::Deepgram.AgentThinkModelsV1ResponseModelsItems0 value) => new AgentThinkModelsV1ResponseModelsItems((global::Deepgram.AgentThinkModelsV1ResponseModelsItems0?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Deepgram.AgentThinkModelsV1ResponseModelsItems0?(AgentThinkModelsV1ResponseModelsItems @this) => @this.AgentThinkModelsV1ResponseModelsItems0;

        /// <summary>
        ///
        /// </summary>
        public AgentThinkModelsV1ResponseModelsItems(global::Deepgram.AgentThinkModelsV1ResponseModelsItems0? value)
        {
            AgentThinkModelsV1ResponseModelsItems0 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AgentThinkModelsV1ResponseModelsItems FromAgentThinkModelsV1ResponseModelsItems0(global::Deepgram.AgentThinkModelsV1ResponseModelsItems0? value) => new AgentThinkModelsV1ResponseModelsItems(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AgentThinkModelsV1ResponseModelsItems(global::Deepgram.AgentThinkModelsV1ResponseModelsItems1 value) => new AgentThinkModelsV1ResponseModelsItems((global::Deepgram.AgentThinkModelsV1ResponseModelsItems1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Deepgram.AgentThinkModelsV1ResponseModelsItems1?(AgentThinkModelsV1ResponseModelsItems @this) => @this.AgentThinkModelsV1ResponseModelsItems1;

        /// <summary>
        ///
        /// </summary>
        public AgentThinkModelsV1ResponseModelsItems(global::Deepgram.AgentThinkModelsV1ResponseModelsItems1? value)
        {
            AgentThinkModelsV1ResponseModelsItems1 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AgentThinkModelsV1ResponseModelsItems FromAgentThinkModelsV1ResponseModelsItems1(global::Deepgram.AgentThinkModelsV1ResponseModelsItems1? value) => new AgentThinkModelsV1ResponseModelsItems(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AgentThinkModelsV1ResponseModelsItems(global::Deepgram.AgentThinkModelsV1ResponseModelsItems2 value) => new AgentThinkModelsV1ResponseModelsItems((global::Deepgram.AgentThinkModelsV1ResponseModelsItems2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Deepgram.AgentThinkModelsV1ResponseModelsItems2?(AgentThinkModelsV1ResponseModelsItems @this) => @this.AgentThinkModelsV1ResponseModelsItems2;

        /// <summary>
        ///
        /// </summary>
        public AgentThinkModelsV1ResponseModelsItems(global::Deepgram.AgentThinkModelsV1ResponseModelsItems2? value)
        {
            AgentThinkModelsV1ResponseModelsItems2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AgentThinkModelsV1ResponseModelsItems FromAgentThinkModelsV1ResponseModelsItems2(global::Deepgram.AgentThinkModelsV1ResponseModelsItems2? value) => new AgentThinkModelsV1ResponseModelsItems(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AgentThinkModelsV1ResponseModelsItems(global::Deepgram.AgentThinkModelsV1ResponseModelsItems3 value) => new AgentThinkModelsV1ResponseModelsItems((global::Deepgram.AgentThinkModelsV1ResponseModelsItems3?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Deepgram.AgentThinkModelsV1ResponseModelsItems3?(AgentThinkModelsV1ResponseModelsItems @this) => @this.AgentThinkModelsV1ResponseModelsItems3;

        /// <summary>
        ///
        /// </summary>
        public AgentThinkModelsV1ResponseModelsItems(global::Deepgram.AgentThinkModelsV1ResponseModelsItems3? value)
        {
            AgentThinkModelsV1ResponseModelsItems3 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AgentThinkModelsV1ResponseModelsItems FromAgentThinkModelsV1ResponseModelsItems3(global::Deepgram.AgentThinkModelsV1ResponseModelsItems3? value) => new AgentThinkModelsV1ResponseModelsItems(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AgentThinkModelsV1ResponseModelsItems(global::Deepgram.AgentThinkModelsV1ResponseModelsItems4 value) => new AgentThinkModelsV1ResponseModelsItems((global::Deepgram.AgentThinkModelsV1ResponseModelsItems4?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Deepgram.AgentThinkModelsV1ResponseModelsItems4?(AgentThinkModelsV1ResponseModelsItems @this) => @this.AgentThinkModelsV1ResponseModelsItems4;

        /// <summary>
        ///
        /// </summary>
        public AgentThinkModelsV1ResponseModelsItems(global::Deepgram.AgentThinkModelsV1ResponseModelsItems4? value)
        {
            AgentThinkModelsV1ResponseModelsItems4 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AgentThinkModelsV1ResponseModelsItems FromAgentThinkModelsV1ResponseModelsItems4(global::Deepgram.AgentThinkModelsV1ResponseModelsItems4? value) => new AgentThinkModelsV1ResponseModelsItems(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AgentThinkModelsV1ResponseModelsItems(global::Deepgram.AgentThinkModelsV1ResponseModelsItems5 value) => new AgentThinkModelsV1ResponseModelsItems((global::Deepgram.AgentThinkModelsV1ResponseModelsItems5?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Deepgram.AgentThinkModelsV1ResponseModelsItems5?(AgentThinkModelsV1ResponseModelsItems @this) => @this.AgentThinkModelsV1ResponseModelsItems5;

        /// <summary>
        ///
        /// </summary>
        public AgentThinkModelsV1ResponseModelsItems(global::Deepgram.AgentThinkModelsV1ResponseModelsItems5? value)
        {
            AgentThinkModelsV1ResponseModelsItems5 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AgentThinkModelsV1ResponseModelsItems FromAgentThinkModelsV1ResponseModelsItems5(global::Deepgram.AgentThinkModelsV1ResponseModelsItems5? value) => new AgentThinkModelsV1ResponseModelsItems(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AgentThinkModelsV1ResponseModelsItems(global::Deepgram.AgentThinkModelsV1ResponseModelsItems6 value) => new AgentThinkModelsV1ResponseModelsItems((global::Deepgram.AgentThinkModelsV1ResponseModelsItems6?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Deepgram.AgentThinkModelsV1ResponseModelsItems6?(AgentThinkModelsV1ResponseModelsItems @this) => @this.AgentThinkModelsV1ResponseModelsItems6;

        /// <summary>
        ///
        /// </summary>
        public AgentThinkModelsV1ResponseModelsItems(global::Deepgram.AgentThinkModelsV1ResponseModelsItems6? value)
        {
            AgentThinkModelsV1ResponseModelsItems6 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AgentThinkModelsV1ResponseModelsItems FromAgentThinkModelsV1ResponseModelsItems6(global::Deepgram.AgentThinkModelsV1ResponseModelsItems6? value) => new AgentThinkModelsV1ResponseModelsItems(value);

        /// <summary>
        ///
        /// </summary>
        public AgentThinkModelsV1ResponseModelsItems(
            global::Deepgram.AgentThinkModelsV1ResponseModelsItems0? agentThinkModelsV1ResponseModelsItems0,
            global::Deepgram.AgentThinkModelsV1ResponseModelsItems1? agentThinkModelsV1ResponseModelsItems1,
            global::Deepgram.AgentThinkModelsV1ResponseModelsItems2? agentThinkModelsV1ResponseModelsItems2,
            global::Deepgram.AgentThinkModelsV1ResponseModelsItems3? agentThinkModelsV1ResponseModelsItems3,
            global::Deepgram.AgentThinkModelsV1ResponseModelsItems4? agentThinkModelsV1ResponseModelsItems4,
            global::Deepgram.AgentThinkModelsV1ResponseModelsItems5? agentThinkModelsV1ResponseModelsItems5,
            global::Deepgram.AgentThinkModelsV1ResponseModelsItems6? agentThinkModelsV1ResponseModelsItems6
            )
        {
            AgentThinkModelsV1ResponseModelsItems0 = agentThinkModelsV1ResponseModelsItems0;
            AgentThinkModelsV1ResponseModelsItems1 = agentThinkModelsV1ResponseModelsItems1;
            AgentThinkModelsV1ResponseModelsItems2 = agentThinkModelsV1ResponseModelsItems2;
            AgentThinkModelsV1ResponseModelsItems3 = agentThinkModelsV1ResponseModelsItems3;
            AgentThinkModelsV1ResponseModelsItems4 = agentThinkModelsV1ResponseModelsItems4;
            AgentThinkModelsV1ResponseModelsItems5 = agentThinkModelsV1ResponseModelsItems5;
            AgentThinkModelsV1ResponseModelsItems6 = agentThinkModelsV1ResponseModelsItems6;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            AgentThinkModelsV1ResponseModelsItems6 as object ??
            AgentThinkModelsV1ResponseModelsItems5 as object ??
            AgentThinkModelsV1ResponseModelsItems4 as object ??
            AgentThinkModelsV1ResponseModelsItems3 as object ??
            AgentThinkModelsV1ResponseModelsItems2 as object ??
            AgentThinkModelsV1ResponseModelsItems1 as object ??
            AgentThinkModelsV1ResponseModelsItems0 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            AgentThinkModelsV1ResponseModelsItems0?.ToString() ??
            AgentThinkModelsV1ResponseModelsItems1?.ToString() ??
            AgentThinkModelsV1ResponseModelsItems2?.ToString() ??
            AgentThinkModelsV1ResponseModelsItems3?.ToString() ??
            AgentThinkModelsV1ResponseModelsItems4?.ToString() ??
            AgentThinkModelsV1ResponseModelsItems5?.ToString() ??
            AgentThinkModelsV1ResponseModelsItems6?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsAgentThinkModelsV1ResponseModelsItems0 && !IsAgentThinkModelsV1ResponseModelsItems1 && !IsAgentThinkModelsV1ResponseModelsItems2 && !IsAgentThinkModelsV1ResponseModelsItems3 && !IsAgentThinkModelsV1ResponseModelsItems4 && !IsAgentThinkModelsV1ResponseModelsItems5 && !IsAgentThinkModelsV1ResponseModelsItems6 || !IsAgentThinkModelsV1ResponseModelsItems0 && IsAgentThinkModelsV1ResponseModelsItems1 && !IsAgentThinkModelsV1ResponseModelsItems2 && !IsAgentThinkModelsV1ResponseModelsItems3 && !IsAgentThinkModelsV1ResponseModelsItems4 && !IsAgentThinkModelsV1ResponseModelsItems5 && !IsAgentThinkModelsV1ResponseModelsItems6 || !IsAgentThinkModelsV1ResponseModelsItems0 && !IsAgentThinkModelsV1ResponseModelsItems1 && IsAgentThinkModelsV1ResponseModelsItems2 && !IsAgentThinkModelsV1ResponseModelsItems3 && !IsAgentThinkModelsV1ResponseModelsItems4 && !IsAgentThinkModelsV1ResponseModelsItems5 && !IsAgentThinkModelsV1ResponseModelsItems6 || !IsAgentThinkModelsV1ResponseModelsItems0 && !IsAgentThinkModelsV1ResponseModelsItems1 && !IsAgentThinkModelsV1ResponseModelsItems2 && IsAgentThinkModelsV1ResponseModelsItems3 && !IsAgentThinkModelsV1ResponseModelsItems4 && !IsAgentThinkModelsV1ResponseModelsItems5 && !IsAgentThinkModelsV1ResponseModelsItems6 || !IsAgentThinkModelsV1ResponseModelsItems0 && !IsAgentThinkModelsV1ResponseModelsItems1 && !IsAgentThinkModelsV1ResponseModelsItems2 && !IsAgentThinkModelsV1ResponseModelsItems3 && IsAgentThinkModelsV1ResponseModelsItems4 && !IsAgentThinkModelsV1ResponseModelsItems5 && !IsAgentThinkModelsV1ResponseModelsItems6 || !IsAgentThinkModelsV1ResponseModelsItems0 && !IsAgentThinkModelsV1ResponseModelsItems1 && !IsAgentThinkModelsV1ResponseModelsItems2 && !IsAgentThinkModelsV1ResponseModelsItems3 && !IsAgentThinkModelsV1ResponseModelsItems4 && IsAgentThinkModelsV1ResponseModelsItems5 && !IsAgentThinkModelsV1ResponseModelsItems6 || !IsAgentThinkModelsV1ResponseModelsItems0 && !IsAgentThinkModelsV1ResponseModelsItems1 && !IsAgentThinkModelsV1ResponseModelsItems2 && !IsAgentThinkModelsV1ResponseModelsItems3 && !IsAgentThinkModelsV1ResponseModelsItems4 && !IsAgentThinkModelsV1ResponseModelsItems5 && IsAgentThinkModelsV1ResponseModelsItems6;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Deepgram.AgentThinkModelsV1ResponseModelsItems0, TResult>? agentThinkModelsV1ResponseModelsItems0 = null,
            global::System.Func<global::Deepgram.AgentThinkModelsV1ResponseModelsItems1, TResult>? agentThinkModelsV1ResponseModelsItems1 = null,
            global::System.Func<global::Deepgram.AgentThinkModelsV1ResponseModelsItems2, TResult>? agentThinkModelsV1ResponseModelsItems2 = null,
            global::System.Func<global::Deepgram.AgentThinkModelsV1ResponseModelsItems3, TResult>? agentThinkModelsV1ResponseModelsItems3 = null,
            global::System.Func<global::Deepgram.AgentThinkModelsV1ResponseModelsItems4, TResult>? agentThinkModelsV1ResponseModelsItems4 = null,
            global::System.Func<global::Deepgram.AgentThinkModelsV1ResponseModelsItems5, TResult>? agentThinkModelsV1ResponseModelsItems5 = null,
            global::System.Func<global::Deepgram.AgentThinkModelsV1ResponseModelsItems6, TResult>? agentThinkModelsV1ResponseModelsItems6 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (AgentThinkModelsV1ResponseModelsItems0 is { } __value0 && agentThinkModelsV1ResponseModelsItems0 != null)
            {
                return agentThinkModelsV1ResponseModelsItems0(__value0);
            }
            else if (AgentThinkModelsV1ResponseModelsItems1 is { } __value1 && agentThinkModelsV1ResponseModelsItems1 != null)
            {
                return agentThinkModelsV1ResponseModelsItems1(__value1);
            }
            else if (AgentThinkModelsV1ResponseModelsItems2 is { } __value2 && agentThinkModelsV1ResponseModelsItems2 != null)
            {
                return agentThinkModelsV1ResponseModelsItems2(__value2);
            }
            else if (AgentThinkModelsV1ResponseModelsItems3 is { } __value3 && agentThinkModelsV1ResponseModelsItems3 != null)
            {
                return agentThinkModelsV1ResponseModelsItems3(__value3);
            }
            else if (AgentThinkModelsV1ResponseModelsItems4 is { } __value4 && agentThinkModelsV1ResponseModelsItems4 != null)
            {
                return agentThinkModelsV1ResponseModelsItems4(__value4);
            }
            else if (AgentThinkModelsV1ResponseModelsItems5 is { } __value5 && agentThinkModelsV1ResponseModelsItems5 != null)
            {
                return agentThinkModelsV1ResponseModelsItems5(__value5);
            }
            else if (AgentThinkModelsV1ResponseModelsItems6 is { } __value6 && agentThinkModelsV1ResponseModelsItems6 != null)
            {
                return agentThinkModelsV1ResponseModelsItems6(__value6);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Deepgram.AgentThinkModelsV1ResponseModelsItems0>? agentThinkModelsV1ResponseModelsItems0 = null,

            global::System.Action<global::Deepgram.AgentThinkModelsV1ResponseModelsItems1>? agentThinkModelsV1ResponseModelsItems1 = null,

            global::System.Action<global::Deepgram.AgentThinkModelsV1ResponseModelsItems2>? agentThinkModelsV1ResponseModelsItems2 = null,

            global::System.Action<global::Deepgram.AgentThinkModelsV1ResponseModelsItems3>? agentThinkModelsV1ResponseModelsItems3 = null,

            global::System.Action<global::Deepgram.AgentThinkModelsV1ResponseModelsItems4>? agentThinkModelsV1ResponseModelsItems4 = null,

            global::System.Action<global::Deepgram.AgentThinkModelsV1ResponseModelsItems5>? agentThinkModelsV1ResponseModelsItems5 = null,

            global::System.Action<global::Deepgram.AgentThinkModelsV1ResponseModelsItems6>? agentThinkModelsV1ResponseModelsItems6 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (AgentThinkModelsV1ResponseModelsItems0 is { } __value0)
            {
                agentThinkModelsV1ResponseModelsItems0?.Invoke(__value0);
            }
            else if (AgentThinkModelsV1ResponseModelsItems1 is { } __value1)
            {
                agentThinkModelsV1ResponseModelsItems1?.Invoke(__value1);
            }
            else if (AgentThinkModelsV1ResponseModelsItems2 is { } __value2)
            {
                agentThinkModelsV1ResponseModelsItems2?.Invoke(__value2);
            }
            else if (AgentThinkModelsV1ResponseModelsItems3 is { } __value3)
            {
                agentThinkModelsV1ResponseModelsItems3?.Invoke(__value3);
            }
            else if (AgentThinkModelsV1ResponseModelsItems4 is { } __value4)
            {
                agentThinkModelsV1ResponseModelsItems4?.Invoke(__value4);
            }
            else if (AgentThinkModelsV1ResponseModelsItems5 is { } __value5)
            {
                agentThinkModelsV1ResponseModelsItems5?.Invoke(__value5);
            }
            else if (AgentThinkModelsV1ResponseModelsItems6 is { } __value6)
            {
                agentThinkModelsV1ResponseModelsItems6?.Invoke(__value6);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Deepgram.AgentThinkModelsV1ResponseModelsItems0>? agentThinkModelsV1ResponseModelsItems0 = null,
            global::System.Action<global::Deepgram.AgentThinkModelsV1ResponseModelsItems1>? agentThinkModelsV1ResponseModelsItems1 = null,
            global::System.Action<global::Deepgram.AgentThinkModelsV1ResponseModelsItems2>? agentThinkModelsV1ResponseModelsItems2 = null,
            global::System.Action<global::Deepgram.AgentThinkModelsV1ResponseModelsItems3>? agentThinkModelsV1ResponseModelsItems3 = null,
            global::System.Action<global::Deepgram.AgentThinkModelsV1ResponseModelsItems4>? agentThinkModelsV1ResponseModelsItems4 = null,
            global::System.Action<global::Deepgram.AgentThinkModelsV1ResponseModelsItems5>? agentThinkModelsV1ResponseModelsItems5 = null,
            global::System.Action<global::Deepgram.AgentThinkModelsV1ResponseModelsItems6>? agentThinkModelsV1ResponseModelsItems6 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (AgentThinkModelsV1ResponseModelsItems0 is { } __value0)
            {
                agentThinkModelsV1ResponseModelsItems0?.Invoke(__value0);
            }
            else if (AgentThinkModelsV1ResponseModelsItems1 is { } __value1)
            {
                agentThinkModelsV1ResponseModelsItems1?.Invoke(__value1);
            }
            else if (AgentThinkModelsV1ResponseModelsItems2 is { } __value2)
            {
                agentThinkModelsV1ResponseModelsItems2?.Invoke(__value2);
            }
            else if (AgentThinkModelsV1ResponseModelsItems3 is { } __value3)
            {
                agentThinkModelsV1ResponseModelsItems3?.Invoke(__value3);
            }
            else if (AgentThinkModelsV1ResponseModelsItems4 is { } __value4)
            {
                agentThinkModelsV1ResponseModelsItems4?.Invoke(__value4);
            }
            else if (AgentThinkModelsV1ResponseModelsItems5 is { } __value5)
            {
                agentThinkModelsV1ResponseModelsItems5?.Invoke(__value5);
            }
            else if (AgentThinkModelsV1ResponseModelsItems6 is { } __value6)
            {
                agentThinkModelsV1ResponseModelsItems6?.Invoke(__value6);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                AgentThinkModelsV1ResponseModelsItems0,
                typeof(global::Deepgram.AgentThinkModelsV1ResponseModelsItems0),
                AgentThinkModelsV1ResponseModelsItems1,
                typeof(global::Deepgram.AgentThinkModelsV1ResponseModelsItems1),
                AgentThinkModelsV1ResponseModelsItems2,
                typeof(global::Deepgram.AgentThinkModelsV1ResponseModelsItems2),
                AgentThinkModelsV1ResponseModelsItems3,
                typeof(global::Deepgram.AgentThinkModelsV1ResponseModelsItems3),
                AgentThinkModelsV1ResponseModelsItems4,
                typeof(global::Deepgram.AgentThinkModelsV1ResponseModelsItems4),
                AgentThinkModelsV1ResponseModelsItems5,
                typeof(global::Deepgram.AgentThinkModelsV1ResponseModelsItems5),
                AgentThinkModelsV1ResponseModelsItems6,
                typeof(global::Deepgram.AgentThinkModelsV1ResponseModelsItems6),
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
                global::System.Collections.Generic.EqualityComparer<global::Deepgram.AgentThinkModelsV1ResponseModelsItems0?>.Default.Equals(AgentThinkModelsV1ResponseModelsItems0, other.AgentThinkModelsV1ResponseModelsItems0) &&
                global::System.Collections.Generic.EqualityComparer<global::Deepgram.AgentThinkModelsV1ResponseModelsItems1?>.Default.Equals(AgentThinkModelsV1ResponseModelsItems1, other.AgentThinkModelsV1ResponseModelsItems1) &&
                global::System.Collections.Generic.EqualityComparer<global::Deepgram.AgentThinkModelsV1ResponseModelsItems2?>.Default.Equals(AgentThinkModelsV1ResponseModelsItems2, other.AgentThinkModelsV1ResponseModelsItems2) &&
                global::System.Collections.Generic.EqualityComparer<global::Deepgram.AgentThinkModelsV1ResponseModelsItems3?>.Default.Equals(AgentThinkModelsV1ResponseModelsItems3, other.AgentThinkModelsV1ResponseModelsItems3) &&
                global::System.Collections.Generic.EqualityComparer<global::Deepgram.AgentThinkModelsV1ResponseModelsItems4?>.Default.Equals(AgentThinkModelsV1ResponseModelsItems4, other.AgentThinkModelsV1ResponseModelsItems4) &&
                global::System.Collections.Generic.EqualityComparer<global::Deepgram.AgentThinkModelsV1ResponseModelsItems5?>.Default.Equals(AgentThinkModelsV1ResponseModelsItems5, other.AgentThinkModelsV1ResponseModelsItems5) &&
                global::System.Collections.Generic.EqualityComparer<global::Deepgram.AgentThinkModelsV1ResponseModelsItems6?>.Default.Equals(AgentThinkModelsV1ResponseModelsItems6, other.AgentThinkModelsV1ResponseModelsItems6)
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
