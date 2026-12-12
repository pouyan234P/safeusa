<<<<<<< HEAD
﻿using MediatR;
using safeusa.application.DTO.Recalls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
=======
using MediatR;
using safeusa.application.DTO;
>>>>>>> fb66dee1e818c1a8315d156a445b8670641d0779

namespace safeusa.application.Feature.recallFeature.request.Queries
{
    public class getRecallRequest : IRequest<getRecall>
    {
        public Guid PublicId { get; set; }
    }
}
