#pragma warning disable IDE0130 // Namespace does not match folder structure

namespace System.Net
{
    internal static class SecurityProtocolTypeExtensions
    {
        // Additional constants not available in .NET Framework 4.0
        internal const SecurityProtocolType SystemDefault = 0x0;
        internal const SecurityProtocolType Tls11 = (SecurityProtocolType)0x300;
        internal const SecurityProtocolType Tls12 = (SecurityProtocolType)0xC00;
        internal const SecurityProtocolType Tls13 = (SecurityProtocolType)0x3000;
    }
}
