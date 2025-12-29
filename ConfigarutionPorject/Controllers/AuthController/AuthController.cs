using AutoMapper;
using ConfigarutionPorject.Entities.Auth;
using ConfigarutionPorject.Entities.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ConfigarutionPorject.Controllers.AuthController
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
       private readonly UserManager<AppUser< Guid>> _userManager ;
        private readonly RoleManager<IdentityRole> _roleManager;
        IMapper _mapper;

        public AuthController(UserManager<AppUser<Guid>> userManager,
            RoleManager<IdentityRole> roleManager,
            IMapper mapper)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _mapper = mapper;
        }



        [HttpPost]

        public  async Task  <IActionResult> Register(RegisterDto register)
        {
           var user = _mapper.Map<AppUser<Guid>>(register);
            var result = await _userManager.CreateAsync(user, register.Password);
            if (!result.Succeeded)
            {
                return BadRequest(new
                {
                    errors = result.Errors,
                    code = 400
                });

            }

            if (!await _roleManager.RoleExistsAsync("User"))
            {
                await _roleManager.CreateAsync(new IdentityRole("User"));
            }


            var resultRole = await _userManager.AddToRoleAsync(user, "User");
            if (!resultRole.Succeeded)
            {
                return BadRequest(new
                {
                    errors = resultRole.Errors,
                    code = 400
                });
            }
            return Ok(new
            {
                message = "User registered successfully",
                code = 200
            });


        }
    }
}
