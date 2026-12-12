using MediatR;
using safeusa.application.Exceptions;
using safeusa.application.Feature.itemFeature.request.Commands;
using safeusa.application.IRepository;
using safeusa.application.Responses;

namespace safeusa.application.Feature.itemFeature.handle.Commands
{
    public class removeItemCommandHandler : IRequestHandler<removeItemCommand, baseCommandResponse>
    {
        private readonly IItemRepository _repository;

        public removeItemCommandHandler(IItemRepository repository)
        {
            _repository = repository;
        }

        public async Task<baseCommandResponse> Handle(removeItemCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.getByPublicId(request.PublicId, request.UserId)
                       ?? throw new NotFoundException("Item");

            // Soft delete: the item disappears for the user, but its recall history is kept.
            item.RemovedAt = DateTime.UtcNow;
            await _repository.save();

            return new baseCommandResponse { Success = true, publicId = item.PublicId, Message = "Item removed." };
        }
    }
}
