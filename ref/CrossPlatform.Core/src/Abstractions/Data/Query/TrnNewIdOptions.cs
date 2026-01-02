using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;

namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    [ExcludeFromCodeCoverage]
    public class TrnNewIdOptions : ITrnAcquireService<TrnNewIdOptions>
    {
        private const bool DefaultHexFormat = true;
        private const int DefaultCount = 1;

        public TrnNewIdOptions Acquire(TrnNewIdOptions other)
        {
            if (other is not null && other != this)
            {
                Idn = other.Idn;
                Sequence = other.Sequence;
                Size = other.Size;
                HexFormat = other.HexFormat;
                Count = other.Count;
            }

            return this;
        }

        public string Idn { get; set; }

        public string Sequence { get; set; }

        public int Size { get; set; }

        public bool HexFormat { get; set; } = DefaultHexFormat;

        public int Count { get; set; } = DefaultCount;

        public virtual bool IsValid => Size > 0
                                        && Count > 0;

        public virtual bool IsEmpty => Idn.IsNullOrWhiteSpace()
                                        && Sequence.IsNullOrWhiteSpace()
                                        && Size == 0
                                        && HexFormat == DefaultHexFormat
                                        && Count == DefaultCount;
    }

    [ExcludeFromCodeCoverage]
    public class TrnNewIdOptionsBuilder : ITrnAcquireService<TrnNewIdOptions, TrnNewIdOptionsBuilder>
    {
        public TrnNewIdOptionsBuilder()
        {
            Values = new TrnNewIdOptions();
        }

        public TrnNewIdOptionsBuilder Acquire(TrnNewIdOptions other)
        {
            if (other is not null)
            {
                Values.Acquire(other);
            }

            return this;
        }

        public TrnNewIdOptionsBuilder Idn(string idn)
        {
            Values.Idn = idn;
            return this;
        }

        public TrnNewIdOptionsBuilder Sequence(string sequence)
        {
            Values.Sequence = sequence;
            return this;
        }

        public TrnNewIdOptionsBuilder Size(int size)
        {
            Values.Size = size;
            return this;
        }

        public TrnNewIdOptionsBuilder HexFormat(bool hexFormat)
        {
            Values.HexFormat = hexFormat;
            return this;
        }

        public TrnNewIdOptionsBuilder Count(int count)
        {
            Values.Count = count;
            return this;
        }

        public TrnNewIdOptions Values { get; protected set; }
    }

    [ExcludeFromCodeCoverage]
    public class TrnBulkNewIdOptions<T> : TrnNewIdOptions, ITrnAcquireService<TrnBulkNewIdOptions<T>>
        where T : class, new()
    {
        public TrnBulkNewIdOptions<T> Acquire(TrnBulkNewIdOptions<T> other)
        {
            if (other is not null && other != this)
            {
                base.Acquire(other);
                Property = other.Property;
            }

            return this;
        }

        public Expression<Func<T, string>> Property { get; set; }

        public override bool IsValid => base.IsValid && Property is not null;

        public override bool IsEmpty => base.IsEmpty && Property is null;
    }

    [ExcludeFromCodeCoverage]
    public class TrnBulkNewIdOptionsBuilder<T> : TrnNewIdOptionsBuilder where T : class, new()
    {
        public TrnBulkNewIdOptionsBuilder()
        {
            Values = new TrnBulkNewIdOptions<T>();
        }

        public TrnBulkNewIdOptionsBuilder<T> Acquire(TrnBulkNewIdOptions<T> other)
        {
            if (other is not null)
            {
                Values.Acquire(other);
            }

            return this;
        }

        public TrnBulkNewIdOptionsBuilder<T> Property(Expression<Func<T, string>> property)
        {
            Values.Property = property;
            return this;
        }

        public new TrnBulkNewIdOptionsBuilder<T> Idn(string idn)
        {
            Values.Idn = idn;
            return this;
        }

        public new TrnBulkNewIdOptionsBuilder<T> Sequence(string sequence)
        {
            Values.Sequence = sequence;
            return this;
        }

        public new TrnBulkNewIdOptionsBuilder<T> Size(int size)
        {
            Values.Size = size;
            return this;
        }

        public new TrnBulkNewIdOptionsBuilder<T> HexFormat(bool hexFormat)
        {
            Values.HexFormat = hexFormat;
            return this;
        }

        public new TrnBulkNewIdOptionsBuilder<T> Count(int count)
        {
            Values.Count = count;
            return this;
        }

        public new TrnBulkNewIdOptions<T> Values
        {
            get => (TrnBulkNewIdOptions<T>)base.Values;
            protected set => base.Values = value;
        }
    }
}