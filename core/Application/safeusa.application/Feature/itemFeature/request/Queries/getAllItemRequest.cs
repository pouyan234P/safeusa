<<<<<<< HEAD
﻿using MediatR;
using safeusa.application.DTO.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
=======
using MediatR;
using safeusa.application.DTO;
>>>>>>> fb66dee1e818c1a8315d156a445b8670641d0779

namespace safeusa.application.Feature.itemFeature.request.Queries
{
    public class getAllItemRequest : IRequest<IEnumerable<getItemDTO>>
    {
        public int UserId { get; set; }        // from the token
    }
}
