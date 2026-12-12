using MediatR;
using safeusa.application.Exceptions;
using safeusa.application.Feature.itemFeature.request.Commands;
using safeusa.application.IRepository;
using safeusa.application.Responses;
using safeusa.application.Services;
using safeusa.domain;

namespace safeusa.application.Feature.itemFeature.handle.Commands
{
    public class updateItemCommandHandler : IRequestHandler<updateItemCommand, baseCommandResponse>
    {
        private readonly IItemRepository _repository;
        private readonly recallMatchingService _matching;

        public updateItemCommandHandler(IItemRepository repository, recallMatchingService matching)
        {
            _repository = repository;
            _matching = matching;
        }

        public async Task<baseCommandResponse> Handle(updateItemCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.getByPublicId(request.PublicId, request.UserId)
                       ?? throw new NotFoundException("Item");

            var dto = request.itemDTO;
            item.Category = dto.Category;
            item.Name = dto.Name;
            item.Brand = dto.Brand;                 // the domain setters clean and normalize the values
            item.Model = dto.Model;
            item.Year = dto.Year;
            item.Vin = Vin.FromOptional(dto.Vin);
            item.Upc = dto.Upc;
            item.ModelNumber = dto.ModelNumber;
            item.SerialNumber = string.IsNullOrWhiteSpace(dto.SerialNumber) ? null : dto.SerialNumber.Trim();
            item.ManufactureDate = dto.ManufactureDate;

            await _repository.save();

            // The details changed, so new recalls may apply now.
            var found = await _matching.MatchItem(item);

            return new baseCommandResponse
            {
                Success = true,
                id = item.Id,
                publicId = item.PublicId,
                Message = found == 0 ? "Item updated." : $"Item updated. {found} new recall(s) found."
            };
        }
    }
}
