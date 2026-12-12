<<<<<<< HEAD
﻿using MediatR;
using safeusa.application.DTO.Recalls;
using safeusa.domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
=======
using MediatR;
using safeusa.application.DTO;
using safeusa.domain.enums;
>>>>>>> fb66dee1e818c1a8315d156a445b8670641d0779

namespace safeusa.application.Feature.recallFeature.request.Queries
{
    public class getAllRecallRequest : IRequest<IEnumerable<getRecall>>
    {
        public RecallCategory? Category { get; set; }   // null = all categories
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}
