using System;
using System.Text;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    public interface ITrnStringBuilder
    {
        int Length { get; }

        TrnStringBuilder Add<T>(string description, T value);
        TrnStringBuilder Add<T>(T value);
        TrnStringBuilder AddFormat(string format, params object[] args);
        TrnStringBuilder AddIf(Func<string> description, object value);
        TrnStringBuilder AddIf(object value);
        TrnStringBuilder AddIf<T>(bool condition, Func<string> description, Func<T> value);
        TrnStringBuilder AddIf<T>(bool condition, Func<string> description, Func<T> value, Func<string> elseDescription, Func<T> elseValue);
        TrnStringBuilder AddIf<T>(bool condition, Func<T> value);
        TrnStringBuilder AddIf<T>(bool condition, Func<T> value, Action<TrnStringBuilder> elseValue);
        TrnStringBuilder AddIf<T>(bool condition, Func<T> value, Func<T> elseValue);
        TrnStringBuilder AddIf<T>(Func<string> description, T value, Func<T> elseValue);
        TrnStringBuilder AddIf<T>(T value, Func<T> elseValue);
        TrnStringBuilder AddIfLazyValueCreated<T>(Lazy<T> value);
        TrnStringBuilder AddLine();
        TrnStringBuilder If(bool condition, Action<TrnStringBuilder> build);
        TrnStringBuilder Separator(string separator);
        TrnStringBuilder WithLines();
        TrnStringBuilder WithNoLines();
    }

    public class TrnStringBuilder : ITrnStringBuilder
    {
        private readonly StringBuilder _sb = new StringBuilder();
        private string _separator;
        private bool _withLines;

        public TrnStringBuilder()
            : this(null, null)
        {
        }

        public TrnStringBuilder(object value)
            : this(null, value)
        {
        }

        public TrnStringBuilder(string description, object value)
        {
            SafeInvoke(b => b.AddCore(description, value));
        }

        public virtual TrnStringBuilder Separator(string separator)
        {
            _separator = separator;
            return this;
        }

        public virtual TrnStringBuilder WithLines()
        {
            _withLines = true;
            return this;
        }

        public virtual TrnStringBuilder WithNoLines()
        {
            _withLines = false;
            return this;
        }

        public virtual TrnStringBuilder If(bool condition, Action<TrnStringBuilder> build)
        {
            return SafeInvokeIf(condition, b => build?.Invoke(b));
        }

        public TrnStringBuilder AddIf(Func<string> description, object value)
        {
            return SafeInvokeIf(!value.IsNullOrWhiteSpace(), b => b.Add(description(), value));
        }

        public virtual TrnStringBuilder AddIf(object value)
        {
            return SafeInvokeIf(!value.IsNullOrWhiteSpace(), b => AddCore(null, value));
        }

        public virtual TrnStringBuilder AddIf<T>(bool condition, Func<T> value)
        {
            return SafeInvokeIf(condition, b => b.AddCore(null, value()));
        }

        public virtual TrnStringBuilder AddIf<T>(T value, Func<T> elseValue)
        {
            return SafeInvokeIf(!value.IsNullOrWhiteSpace(), b => AddCore(null, elseValue()));
        }

        public virtual TrnStringBuilder AddIf<T>(Func<string> description,
                                                    T value,
                                                    Func<T> elseValue)
        {
            return AddIf(!value.IsNullOrWhiteSpace(), description, () => value, description, elseValue);
        }

        public virtual TrnStringBuilder AddIf<T>(bool condition, Func<T> value, Func<T> elseValue)
        {
            return SafeInvoke(b =>
            {
                if (condition)
                    AddCore(null, value());
                else
                    AddCore(null, elseValue());
            });
        }

        public virtual TrnStringBuilder AddIf<T>(bool condition, Func<T> value, Action<TrnStringBuilder> elseValue)
        {
            return SafeInvoke(b =>
            {
                if (condition)
                    AddCore(null, value());
                else
                {
                    elseValue(this);
                }
            });
        }

        public virtual TrnStringBuilder AddIf<T>(bool condition, Func<string> description, Func<T> value)
        {
            return SafeInvokeIf(condition, b => AddCore(description(), value()));
        }

        public virtual TrnStringBuilder AddIf<T>(bool condition,
                                                Func<string> description, Func<T> value,
                                                Func<string> elseDescription, Func<T> elseValue)
        {
            return SafeInvoke(b =>
            {
                if (condition)
                    AddCore(description(), value());
                else
                    AddCore(elseDescription(), elseValue());
            });
        }

        public virtual TrnStringBuilder AddIfLazyValueCreated<T>(Lazy<T> value)
        {
            return SafeInvokeIf(value.IsValueCreated, b => b.AddCore(null, value.Value));
        }

        public virtual TrnStringBuilder AddFormat(string format, params object[] args)
        {
            return SafeInvoke(b =>
            {
                try
                {
                    AddCore(null, string.Format(format, args));
                }
                catch (Exception ex)
                {
                    _ = ex;
                    AddCore(format, args);
                }
            });
        }

        public virtual TrnStringBuilder Add<T>(T value)
        {
            return SafeInvoke(b => b.AddCore(null, value));
        }

        public virtual TrnStringBuilder Add<T>(string description, T value)
        {
            return SafeInvoke(b => b.AddCore(description, value));
        }

        protected virtual void AddCore<T>(string description, T value)
        {
            var hasValue = !value.IsNullOrWhiteSpace();
            var hasDescription = !description.IsNullOrWhiteSpace();

            if (hasValue || hasDescription)
            {
                _sb.Append(GetSeparator());

                if (hasDescription)
                    _sb.Append(description);

                if (hasDescription && hasValue)
                    _sb.Append(":");

                if (hasValue)
                {
                    if (value is string text)
                        _sb.Append(text);
                    else
                        _sb.Append(value.ValueToString());
                }

                if (_withLines)
                    _sb.AppendLine();
            }
        }

        public virtual TrnStringBuilder AddLine()
        {
            _sb.AppendLine();
            return this;
        }

        public int Length => _sb.Length;

        protected virtual TrnStringBuilder SafeInvokeIf(bool condition, Action<TrnStringBuilder> build)
        {
            if (condition)
                SafeInvoke(build);

            return this;
        }

        protected virtual TrnStringBuilder SafeInvoke(Action<TrnStringBuilder> build)
        {
            try
            {
                build(this);
            }
            catch
            {
                //nothing to do here
            }
            return this;
        }

        protected virtual string GetSeparator()
        {
            return _sb.Length > 0 ? _separator : null;
        }

        public static implicit operator string(TrnStringBuilder sb)
        {
            return sb?.ToString();
        }

        public override string ToString()
        {
            return _sb.ToString();
        }
    }
}