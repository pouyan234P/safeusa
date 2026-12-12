using AutoMapper;
using safeusa.application.DTO.Items;
using safeusa.application.DTO.products;
using safeusa.application.DTO.RecallMatches;
using safeusa.application.DTO.Recalls;
using safeusa.application.DTO.User;
using safeusa.domain;

namespace safeusa.application.helper
{
    public class autoMapper : Profile
    {
        public autoMapper()
        {
            // Vin value object <-> string
            CreateMap<string, Vin>().ConvertUsing(s => Vin.FromOptional(s)!);
            CreateMap<Vin, string>().ConvertUsing(v => v == null ? null! : v.Value);

            // Item
            CreateMap<setItemDTO, Item>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.PublicId, o => o.Ignore())
                .ForMember(d => d.UserId, o => o.MapFrom((s, d, m, ctx) => (int)ctx.Items["UserId"]))
                .ForMember(d => d.AddedAt, o => o.MapFrom(_ => DateTime.UtcNow))
                .ForMember(d => d.LastCheckedAt, o => o.Ignore())
                .ForMember(d => d.RemovedAt, o => o.Ignore())
                .ForMember(d => d.Matches, o => o.Ignore())
                .ForMember(d => d.User, o => o.Ignore());

            CreateMap<Item, getItemDTO>()
                .ForMember(d => d.OpenRecallCount, o => o.MapFrom(s => s.Matches.Count(m => m.IsOpen)));

            // Recall
            CreateMap<setRecallProductDTO, RecallProduct>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.RecallId, o => o.Ignore())
                .ForMember(d => d.Recall, o => o.Ignore());
            CreateMap<RecallProduct, getRecallProductDTO>();

            CreateMap<setRecallDTO, Recall>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.PublicId, o => o.Ignore())
                .ForMember(d => d.Matches, o => o.Ignore())
                .ForMember(d => d.FirstSeenAt, o => o.Ignore())
                .ForMember(d => d.LastSyncedAt, o => o.Ignore());
            CreateMap<Recall, getRecall>();

            // RecallMatch (created by recallMatchingService, never mapped from client input)
            CreateMap<RecallMatch, getRecallMatch>()
                .ForMember(d => d.ItemName, o => o.MapFrom(s => s.Item.Name))
                .ForMember(d => d.ResolvedAt, o => o.MapFrom(s => s.Resolution == null ? (DateTime?)null : s.Resolution.ResolvedAt))
                .ForMember(d => d.FixedOn, o => o.MapFrom(s => s.Resolution == null ? null : s.Resolution.FixedOn))
                .ForMember(d => d.ResolutionNote, o => o.MapFrom(s => s.Resolution == null ? null : s.Resolution.Note));
            // ItemPublicId, RecallPublicId, RecallTitle, RecallHazard, RecallRemedy and
            // RecallRiskLevel map automatically (AutoMapper flattening).

            // User
            CreateMap<registerDTO, User>()
                .ForMember(d => d.UserName, o => o.MapFrom(s => string.IsNullOrWhiteSpace(s.Username) ? s.Email : s.Username))
                .ForMember(d => d.PhoneNumber, o => o.MapFrom(s => s.phoneNumber))
                .ForMember(d => d.CurrentStatus, o => o.MapFrom(_ => true))
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.userRoles, o => o.Ignore());

            CreateMap<updateUserDTO, User>()
                .ForAllMembers(o => o.Condition((src, dest, value) => value != null));

            CreateMap<User, getUserDTO>()
                .ForMember(d => d.Roles, o => o.Ignore());        // handlers fill this from UserManager.GetRolesAsync

            // Role
            CreateMap<setRoleDTO, Role>();
            CreateMap<Role, getRoleDTO>();
        }
    }
}
