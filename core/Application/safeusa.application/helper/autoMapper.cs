using AutoMapper;
using safeusa.application.DTO;
using safeusa.domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace safeusa.application.helper
{
    public class autoMapper:Profile
    {
        public autoMapper()
        {
            CreateMap<setItemDTO, Item>();
            CreateMap<Item, getItemDTO>();
            CreateMap<setRecallDTO, Recall>();
            CreateMap<Recall, getRecall>();
            CreateMap<setRecallmatchDTO,RecallMatch>();
            CreateMap<RecallMatch, getRecallMatch>();
        }
    }
}
