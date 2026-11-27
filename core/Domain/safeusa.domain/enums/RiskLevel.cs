using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.domain.enums
{
    public enum RiskLevel
    {
        Unknown = 0,
        Low = 1,            // e.g. FDA Class III
        Moderate = 2,       // e.g. FDA Class II
        Serious = 3         // e.g. FDA Class I, NHTSA safety recall, CPSC injury/death hazard
    }
}
