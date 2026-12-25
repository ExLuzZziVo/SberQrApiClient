#region

using System;
using System.Text.RegularExpressions;

#endregion

namespace SberQrApiClient.Helpers
{
    internal static partial class RegularExpressions
    {
        internal const string IdExpression = @"^[A-Za-z0-9_\\-]*$";

        internal static Regex IdRegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return IdRegex();
#else
                return IdRegex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(IdExpression, RegexOptions.None, 1000)]
        private static partial Regex IdRegex();
#else
        private static readonly Lazy<Regex> IdRegex = new(() =>
            new Regex(IdExpression, RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
#endif

        internal const string ClientQrPayloadExpression = @"^[A-Za-z0-9:\\/\&?.=]*$";

        internal static Regex ClientQrPayloadRegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return ClientQrPayloadRegex();
#else
                return ClientQrPayloadRegex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(ClientQrPayloadExpression, RegexOptions.None, 1000)]
        private static partial Regex ClientQrPayloadRegex();
#else
        private static readonly Lazy<Regex> ClientQrPayloadRegex = new(() =>
            new Regex(ClientQrPayloadExpression, RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
#endif

        internal const string MerchantIdExpression = @"^[A-Za-z0-9_\\-]{8}$";

        internal static Regex MerchantIdRegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return MerchantIdRegex();
#else
                return MerchantIdRegex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(MerchantIdExpression, RegexOptions.None, 1000)]
        private static partial Regex MerchantIdRegex();
#else
        private static readonly Lazy<Regex> MerchantIdRegex = new(() =>
            new Regex(MerchantIdExpression, RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
#endif
    }
}
