using AutoMapper;
using ConfigarutionPorject.Entities.Auth;
using ConfigarutionPorject.Entities.DTOs;

namespace ConfigarutionPorject.Profiles
{
    public class AuthProfile:Profile
    {
        public AuthProfile()
        {

            CreateMap<RegisterDto,AppUser<Guid>>();
             
        }
    }
}
