using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.domain.enums
{
    public enum MatchStatus
    {
        Open = 1,
        Fixed = 2,
        Dismissed = 3       // user says "not my item" / false positive
    }
}
