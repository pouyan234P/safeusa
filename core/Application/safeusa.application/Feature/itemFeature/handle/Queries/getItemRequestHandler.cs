using AutoMapper;
using MediatR;
<<<<<<< HEAD:core/Application/safeusa.application/Feature/itemFeature/handle/Queries/getItemRequestHandlerRequest.cs
using safeusa.application.DTO.Items;
=======
using safeusa.application.DTO;
using safeusa.application.Exceptions;
>>>>>>> fb66dee1e818c1a8315d156a445b8670641d0779:core/Application/safeusa.application/Feature/itemFeature/handle/Queries/getItemRequestHandler.cs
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
