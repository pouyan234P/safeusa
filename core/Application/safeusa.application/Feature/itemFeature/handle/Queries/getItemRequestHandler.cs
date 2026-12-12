using AutoMapper;
using MediatR;
using safeusa.application.DTO;
using safeusa.application.Exceptions;
using safeusa.application.Feature.itemFeature.request.Queries;
using safeusa.application.IRepository;

namespace safeusa.application.Feature.itemFeature.handle.Queries
{
    public class getItemRequestHandler : IRequestHandler<getItemRequest, getItemDTO>
    {
        private readonly IItemRepository _repository;
        private readonly IMapper _mapper;

        public getItemRequestHandler(IItemRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<getItemDTO> Handle(getItemRequest request, CancellationToken cancellationToken)
        {
            // Only finds the item if it belongs to this user: another user's item gives 404.
            var item = await _repository.getByPublicId(request.PublicId, request.UserId)
                       ?? throw new NotFoundException("Item");
            return _mapper.Map<getItemDTO>(item);
        }
    }
}
