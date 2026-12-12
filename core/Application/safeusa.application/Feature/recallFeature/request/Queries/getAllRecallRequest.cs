using MediatR;
using safeusa.application.DTO.Recalls;
using safeusa.domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.application.Feature.recallFeature.request.Queries
{
    public class getAllRecallRequest: IRequest<IEnumerable<getRecall>>
    {
    }
}
