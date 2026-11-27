using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.domain.enums
{
    public enum MatchMethod
    {
        Vin = 1,            // confirmed by VIN lookup
        Upc = 2,
        ModelNumber = 3,
        MakeModelYear = 4   // possible match only
    }
}
