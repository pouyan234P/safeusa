using MediatR;
using safeusa.application.DTO.RecallMatches;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.application.Feature.recallMatchFeature.request.Queries
{
    public class getAllRecallMatchRequest: IRequest<IEnumerable<getRecallMatch>>
    {
        public int id { get; set; }
    }
}
