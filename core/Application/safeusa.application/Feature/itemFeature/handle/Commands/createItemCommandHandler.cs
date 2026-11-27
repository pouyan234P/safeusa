using AutoMapper;
using MediatR;
using safeusa.application.Feature.itemFeature.request.Commands;
using safeusa.application.IRepository;
using safeusa.application.Responses;
using safeusa.domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.application.Feature.itemFeature.handle.Commands
{
    public class createItemCommandHandler : IRequestHandler<createItemCommand, baseCommandResponse>
    {
        private readonly IItemRepository _repository;
        private readonly IMapper _mapper;

        public createItemCommandHandler(IItemRepository repository,IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<baseCommandResponse> Handle(createItemCommand request, CancellationToken cancellationToken)
        {
            var response =new baseCommandResponse();
            var returndto=_mapper.Map<Item>(request.itemDTO, opt => opt.Items["UserId"] = request.UserId);
            var result=await _repository.addItem(returndto);
            if (result == true)
            {
                response.Success = true;
                response.Message = "created successfully";
                response.id = 1;
            }
            return response;
        }
    }
}
