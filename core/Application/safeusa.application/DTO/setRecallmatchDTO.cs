using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.application.DTO
{
    public class setRecallmatchDTO
    {
        public int ItemId { get; set; }
        public int RecallId { get; set; }
        public int Status { get; set; }
        public DateTime MatchedAt { get; set; }
    }
}
