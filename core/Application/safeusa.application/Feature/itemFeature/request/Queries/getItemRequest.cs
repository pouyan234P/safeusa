using MediatR;
using safeusa.application.DTO.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.application.Feature.itemFeature.request.Queries
{
    public class getItemRequest: IRequest<getItemDTO>
    {
        public required int id { get; set; }
    }
}
