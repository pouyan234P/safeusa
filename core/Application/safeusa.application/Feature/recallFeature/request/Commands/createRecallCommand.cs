<<<<<<< HEAD
﻿using MediatR;
using safeusa.application.DTO.Recalls;
=======
using MediatR;
using safeusa.application.DTO;
>>>>>>> fb66dee1e818c1a8315d156a445b8670641d0779
using safeusa.application.Responses;

namespace safeusa.application.Feature.recallFeature.request.Commands
{
    /// <summary>Admin adds a recall by hand (later the sync job uses the same command).</summary>
    public class createRecallCommand : IRequest<baseCommandResponse>
    {
        public setRecallDTO recallDTO { get; set; } = new();
    }
}
