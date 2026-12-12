using MediatR;
using safeusa.application.DTO.Items;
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
        public int UserId { get; set; }        // set from the JWT token, never from the client
    }
}
