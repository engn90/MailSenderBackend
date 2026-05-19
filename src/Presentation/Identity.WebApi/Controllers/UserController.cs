using Identity.WebApi.Interfaces;
using Identity.WebApi.Models.ViewModels;
using MailSender.Application.Models.Common;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Identity.WebApi.Controllers
{
    public class UserController : BaseApiController
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService= userService;
        }


        [HttpPost]
        [Route("insertLdapUsersToIdentityAsync")]
        [ProducesResponseType(typeof(ApplicationResult<Empty>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> InsertLdapUsersToIdentityAsync()
        {
            var result = await _userService.InsertLdapUsersToIdentityAsync();
            return PrepareResult(result);
        }


        [HttpGet]
        [Route("getUserClaimsAsync")]
        [ProducesResponseType(typeof(ApplicationResult<List<ClaimVM>>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetUserClaimsAsync(int userId)
        {
            var result = await _userService.GetUserClaimsAsync(userId);
            return PrepareResult(result);
        }
    }
}
