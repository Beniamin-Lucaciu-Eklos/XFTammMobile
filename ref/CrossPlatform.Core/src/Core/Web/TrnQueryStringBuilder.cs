using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.CrossPlatform.Core.Web
{
    public class TrnQueryStringBuilder
    {
        private readonly List<Tuple<string, string>> _items = new List<Tuple<string, string>>();

        /// <summary>
        /// Add
        /// </summary>
        /// <param name="queryStringBuilder">TrnQueryStringBuilder queryStringBuilder</param>
        /// <returns></returns>
        public TrnQueryStringBuilder Add(TrnQueryStringBuilder queryStringBuilder)
        {
            queryStringBuilder.Items.Each(item => _items.Add(item));
            return this;
        }

        /// <summary>
        /// AddQuery
        /// </summary>
        /// <param name="key">string key</param>
        /// <param name="value">string value</param>
        /// <returns></returns>
        public TrnQueryStringBuilder AddQuery(string key, string value)
        {
            _items.Add(new Tuple<string, string>(key, value));
            return this;
        }

        /// <summary>
        /// AddQueryIfNotNullOrEmpty
        /// </summary>
        /// <param name="key">string key</param>
        /// <param name="value">string value</param>
        /// <returns></returns>
        public TrnQueryStringBuilder AddQueryIfNotNullOrEmpty(string key, string value)
        {
            if (!value.IsNullOrEmpty())
                AddQuery(key, value);

            return this;
        }

        /// <summary>
        /// Clear
        /// </summary>
        /// <returns>TrnQueryStringBuilder</returns>
        public TrnQueryStringBuilder Clear()
        {
            _items.Clear();
            return this;
        }

        private string DoIt()
        {
            string queryString;

            if (_items.Count > 0)
            {
                var variablesAndValues = _items.Select(x => $"{x.Item1}={x.Item2}");
                queryString = $"?{string.Join("&", variablesAndValues)}";
            }
            else
                queryString = null;

            return queryString;
        }

        /// <summary>
        /// Items
        /// </summary>
        public IReadOnlyList<Tuple<string, string>> Items => _items;

        /// <summary>
        /// ToString
        /// </summary>
        /// <returns>formatted string of Items</returns>
        public override string ToString()
        {
            try
            {
                return DoIt();
            }
            catch
            {
                return base.ToString();
            }
        }
    }
}
