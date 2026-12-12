using MediatR;
using safeusa.application.DTO.Recalls;
using safeusa.application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.application.Feature.recallFeature.request.Commands
{
    public class createRecallCommand: IRequest<baseCommandResponse>
    {
        public setRecallDTO recallDTO { get; set; }
    }
}
