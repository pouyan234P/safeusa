using MediatR;
using safeusa.application.DTO.RecallMatches;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.application.Feature.recallMatchFeature.request.Queries
{
    public class getRecallMatchRequest:IRequest<getRecallMatch>
    {
        public required int id { get; set; }
    }
}
