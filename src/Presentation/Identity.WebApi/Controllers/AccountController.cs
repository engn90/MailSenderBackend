using MailSender.Application.Models.Common;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using Identity.WebApi.Interfaces;
using Identity.WebApi.Models.Requests;
using Identity.WebApi.Models.ViewModels;
using Identity.WebApi.Models;

namespace Identity.WebApi.Controllers
{
    public class AccountController: BaseApiController
    {
        private readonly IAccountService _accountService;
        public AccountController(IAccountService accountService) 
        {
            _accountService = accountService;
        }

        [HttpPost]
        [Route("internalLogin")]
        [ProducesResponseType(typeof(ApplicationResult<InternalLoginVM>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> InternalLogin(InternalLoginRequest request)
        {
            var result = await _accountService.InternalLoginAsync(request);
            return PrepareResult(result);
        }

        [HttpGet]
        [Route("getLdapUsers")]
        [ProducesResponseType(typeof(ApplicationResult<List<LdapUser>>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetLdapUsers()
        {
            var result = _accountService.GetLdapUsers();
            return PrepareResult(result);
        }
    }
}
