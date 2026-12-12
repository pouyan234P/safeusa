using AutoMapper;
using MediatR;
using safeusa.application.DTO.Items;
using safeusa.application.Feature.itemFeature.request.Queries;
using safeusa.application.IRepository;

namespace safeusa.application.Feature.itemFeature.handle.Queries
{
    public class getAllItemRequestHandler : IRequestHandler<getAllItemRequest, IEnumerable<getItemDTO>>
    {
        private readonly IItemRepository _repository;
        private readonly IMapper _mapper;

        public getAllItemRequestHandler(IItemRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<getItemDTO>> Handle(getAllItemRequest request, CancellationToken cancellationToken)
        {
            var items = await _repository.getAllbyUserID(request.UserId);
            return _mapper.Map<IEnumerable<getItemDTO>>(items);
        }
    }
}
