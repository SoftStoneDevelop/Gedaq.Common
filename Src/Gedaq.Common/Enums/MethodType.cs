using System;

namespace Gedaq.Common.Enums
{
    [Flags]
    public enum MethodType
    {
        Sync = 1,

        Async = 1 << 1
    }
}