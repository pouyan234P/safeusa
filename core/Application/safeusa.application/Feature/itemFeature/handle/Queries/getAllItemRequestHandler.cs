using AutoMapper;
using MediatR;
using safeusa.application.DTO.Items;
using safeusa.application.Feature.itemFeature.request.Queries;
using safeusa.application.IRepository;
using safeusa.domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.application.Feature.itemFeature.handle.Queries
{
    public class getAllItemRequestHandler : IRequestHandler<getAllItemRequest, IEnumerable<getItemDTO>>
    {
        private readonly IItemRepository _repository;
        private readonly IMapper _mapper;

        public getAllItemRequestHandler(IItemRepository repository,IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<getItemDTO>> Handle(getAllItemRequest request, CancellationToken cancellationToken)
        {
            var item = await _repository.getAllbyUserID(request.id);
            var itemdtgo=_mapper.Map<IEnumerable<getItemDTO>>(item);
            return itemdtgo;
        }
    }
}
