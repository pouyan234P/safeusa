using MediatR;
using safeusa.application.DTO.Recalls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.application.Feature.recallFeature.request.Queries
{
    public class getRecallRequest: IRequest<getRecall>
    {
        public required int id { get; set; }
    }
}
