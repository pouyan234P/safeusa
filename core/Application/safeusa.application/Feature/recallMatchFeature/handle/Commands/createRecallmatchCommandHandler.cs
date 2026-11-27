using AutoMapper;
using MediatR;
using safeusa.application.Feature.recallMatchFeature.request.Commands;
using safeusa.application.IRepository;
using safeusa.application.Responses;
using safeusa.domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.application.Feature.recallMatchFeature.handle.Commands
{
    public class createRecallmatchCommandHandler : IRequestHandler<createRecallmatchCommand, baseCommandResponse>
    {
        private readonly IRecallmatchRepository _repository;
        private readonly IMapper _mapper;

        public createRecallmatchCommandHandler(IRecallmatchRepository repository,IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<baseCommandResponse> Handle(createRecallmatchCommand request, CancellationToken cancellationToken)
        {
            var response=new baseCommandResponse();
            var returndto = _mapper.Map<RecallMatch>(request.recallmatchDTO);
            var result=await _repository.addRecallmatch(returndto);
            if(result==true)
            {
                response.Success=true;
                response.Message = "created successfully";
                response.id = 1;
            }
            return response;
        }
    }
}
