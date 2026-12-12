<<<<<<< HEAD
﻿using MediatR;
using safeusa.application.DTO.Items;
=======
using MediatR;
using safeusa.application.DTO;
>>>>>>> fb66dee1e818c1a8315d156a445b8670641d0779
using safeusa.application.Responses;

namespace safeusa.application.Feature.itemFeature.request.Commands
{
    public class createItemCommand : IRequest<baseCommandResponse>
    {
        public setItemDTO itemDTO { get; set; } = new();
        public int UserId { get; set; }        // set from the JWT token, never from the client
    }
}
