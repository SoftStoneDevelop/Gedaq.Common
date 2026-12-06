using System;

namespace Gedaq.Common.Enums
{
    [Flags]
    public enum QueryType
    {
        Read = 1,

        NonQuery = 1 << 1,

        Scalar = 1 << 2
    }
}