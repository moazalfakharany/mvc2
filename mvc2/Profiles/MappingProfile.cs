using AutoMapper;
using AutoMapper.Execution;
using Microsoft.Extensions.Options;
using mvc2.ViewModels.Member;

namespace mvc2.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
           
        }
        private void MemberMapping()  
         {
            CreateMap<Member, MemberViewModel>()
            .ForMember(D => D.Gender, opt => opt.MapFrom(S=>S.Gender)
            }
    }
}
