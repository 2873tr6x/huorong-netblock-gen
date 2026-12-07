using System;
using System.Globalization;
using System.Resources;
using System.Windows.Markup;

[assembly: NeutralResourcesLanguage("en")]

namespace HuorongNetBlock
{
    public sealed class TextsExtension : MarkupExtension
    {
        private static readonly ResourceManager Resources =
            new ResourceManager("HuorongNetBlock.Strings", typeof(TextsExtension).Assembly);

        public TextsExtension(string key)
        {
            Key = key;
        }

        public string Key { get; private set; }

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return Get(Key);
        }

        internal static string Get(string key)
        {
            return Resources.GetString(key, CultureInfo.CurrentUICulture);
        }

        internal static string Format(string key, params object[] values)
        {
            return string.Format(CultureInfo.CurrentCulture, Get(key), values);
        }
    }
}
