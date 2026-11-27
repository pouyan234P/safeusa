using AutoMapper;
using MediatR;
using safeusa.application.Feature.recallFeature.request.Commands;
using safeusa.application.IRepository;
using safeusa.application.Responses;
using safeusa.domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.application.Feature.recallFeature.handle.Commands
{
    public class createRecallCommandHandler : IRequestHandler<createRecallCommand, baseCommandResponse>
    {
        private readonly IRecallRepository _repository;
        private readonly IMapper _mapper;

        public createRecallCommandHandler(IRecallRepository repository,IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<baseCommandResponse> Handle(createRecallCommand request, CancellationToken cancellationToken)
        {
            var response = new baseCommandResponse();
            var recalldto=_mapper.Map<Recall>(request.recallDTO);
            var result=await _repository.addRecall(recalldto);
            if(result==true)
            {
                response.Success= true;
                response.Message = "created successfully";
                response.id = 1;
            }
            return response;
        }
    }
}
