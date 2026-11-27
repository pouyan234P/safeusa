using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.domain.enums
{
    public enum RecallStatus
    {
        Active = 1,
        Completed = 2,      // FDA "Terminated", NHTSA campaign closed
        Unknown = 0
    }
}
