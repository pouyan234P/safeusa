using MediatR;
using safeusa.application.DTO;
using safeusa.application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.application.Feature.itemFeature.request.Commands
{
    public class createItemCommand:IRequest<baseCommandResponse>
    {
        public setItemDTO itemDTO { get; set; }
    }
}
