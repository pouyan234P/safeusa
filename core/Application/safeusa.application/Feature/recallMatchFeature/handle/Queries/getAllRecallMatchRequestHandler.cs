using AutoMapper;
using MediatR;
using safeusa.application.DTO.RecallMatches;
using safeusa.application.Feature.recallMatchFeature.request.Queries;
using safeusa.application.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.application.Feature.recallMatchFeature.handle.Queries
{
    public class getAllRecallMatchRequestHandler : IRequestHandler<getAllRecallMatchRequest, IEnumerable<getRecallMatch>>
    {
        private readonly IRecallmatchRepository _repository;
        private readonly IMapper _mapper;

        public getAllRecallMatchRequestHandler(IRecallmatchRepository repository,IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<getRecallMatch>> Handle(getAllRecallMatchRequest request, CancellationToken cancellationToken)
        {
            var recallmatch = await _repository.GetAll();
            var recallmatchDTO=_mapper.Map<IEnumerable<getRecallMatch>>(recallmatch);
            return recallmatchDTO;
        }
    }
}
