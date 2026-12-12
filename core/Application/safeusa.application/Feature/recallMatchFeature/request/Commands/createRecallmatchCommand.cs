using MediatR;
using safeusa.application.DTO.RecallMatches;
using safeusa.application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.application.Feature.recallMatchFeature.request.Commands
{
    public class createRecallmatchCommand: IRequest<baseCommandResponse>
    {
        public setRecallmatchDTO recallmatchDTO { get; set; }
    }
}
