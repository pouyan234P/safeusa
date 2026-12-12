using AutoMapper;
using MediatR;
using safeusa.application.DTO.Items;
using safeusa.application.Feature.itemFeature.request.Queries;
using safeusa.application.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.application.Feature.itemFeature.handle.Queries
{
    public class getItemRequestHandlerRequest : IRequestHandler<getItemRequest, getItemDTO>
    {
        private readonly IItemRepository _repository;
        private readonly IMapper _mapper;

        public getItemRequestHandlerRequest(IItemRepository repository,IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<getItemDTO> Handle(getItemRequest request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get(request.id);
            var itemdto=_mapper.Map<getItemDTO>(item);
            return itemdto;
        }
    }
}
