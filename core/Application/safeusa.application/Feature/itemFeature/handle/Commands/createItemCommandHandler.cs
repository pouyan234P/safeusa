using AutoMapper;
using MediatR;
using safeusa.application.Feature.itemFeature.request.Commands;
using safeusa.application.IRepository;
using safeusa.application.Responses;
using safeusa.application.Services;
using safeusa.domain;

namespace safeusa.application.Feature.itemFeature.handle.Commands
{
    public class createItemCommandHandler : IRequestHandler<createItemCommand, baseCommandResponse>
    {
        private readonly IItemRepository _repository;
        private readonly recallMatchingService _matching;
        private readonly IMapper _mapper;

        public createItemCommandHandler(IItemRepository repository, recallMatchingService matching, IMapper mapper)
        {
            _repository = repository;
            _matching = matching;
            _mapper = mapper;
        }

        public async Task<baseCommandResponse> Handle(createItemCommand request, CancellationToken cancellationToken)
        {
            var item = _mapper.Map<Item>(request.itemDTO, opt => opt.Items["UserId"] = request.UserId);
            await _repository.addItem(item);

            // Check the new item against existing recalls right away, so the user sees an alert immediately.
            var found = await _matching.MatchItem(item);

            return new baseCommandResponse
            {
                Success = true,
                id = item.Id,
                publicId = item.PublicId,
                Message = found == 0 ? "Item added. No recalls found." : $"Item added. {found} recall(s) found."
            };
        }
    }
}
