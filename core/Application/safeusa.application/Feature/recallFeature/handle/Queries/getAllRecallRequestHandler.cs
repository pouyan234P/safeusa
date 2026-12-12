using AutoMapper;
using MediatR;
using safeusa.application.DTO.Recalls;
using safeusa.application.Feature.recallFeature.request.Queries;
using safeusa.application.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.application.Feature.recallFeature.handle.Queries
{
    public class getAllRecallRequestHandler : IRequestHandler<getAllRecallRequest, IEnumerable<getRecall>>
    {
        private readonly IRecallRepository _repository;
        private readonly IMapper _mapper;

        public getAllRecallRequestHandler(IRecallRepository repository,IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<getRecall>> Handle(getAllRecallRequest request, CancellationToken cancellationToken)
        {
            var recall = await _repository.GetAll();
            var recalldto=_mapper.Map<IEnumerable<getRecall>>(recall);
            return recalldto;
        }
    }
}
