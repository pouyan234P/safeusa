using AutoMapper;
using MediatR;
using safeusa.application.DTO.Recalls;
using safeusa.application.Feature.recallFeature.request.Queries;
using safeusa.application.IRepository;
using safeusa.domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.application.Feature.recallFeature.handle.Queries
{
    public class getRecallRequestHandler : IRequestHandler<getRecallRequest, getRecall>
    {
        private readonly IRecallRepository _repository;
        private readonly IMapper _mapper;

        public getRecallRequestHandler(IRecallRepository repository,IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<getRecall> Handle(getRecallRequest request, CancellationToken cancellationToken)
        {
            var recall = await _repository.Get(request.id);
            var recalldto=_mapper.Map<getRecall>(recall);
            return recalldto;
        }
    }
}
