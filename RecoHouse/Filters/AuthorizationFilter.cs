using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RecoHouse.Services.Interfaces;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace RecoHouse.Filters
{
    public class AuthorizationFilter : ActionFilterAttribute, IActionFilter
    {
        private readonly IConfiguration _configuration;
        private readonly ITokenService _tokenService;

        public AuthorizationFilter(IConfiguration configuration, ITokenService tokenService)
        {
            _configuration = configuration;
            _tokenService = tokenService;
        }
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var whiteLists = new List<string>
            {
                "/Login/Index",
            };

            var url = filterContext.HttpContext.Request.GetEncodedPathAndQuery().Split('?')[0];

            var isWhitlisted = whiteLists.Any(x => x.Equals(url, StringComparison.OrdinalIgnoreCase));

            if (isWhitlisted) return;

            if (!IsValidLogin(filterContext)) { Redirect(filterContext, "", "UnAuthorized", "Index"); return; }
        }

        private void Redirect(ActionExecutingContext filterContext, string Area, string Controller, string Action, string returnUrl = "")
        {
            filterContext.Result = new RedirectResult("/Login/Index");
            return;
        }

        public bool IsValidLogin(ActionExecutingContext filterContext)
        {
            string token = filterContext.HttpContext.Session.GetString("Token");

            if (token == null) { return false; }

            if (!_tokenService.ValidateToken(_configuration["Jwt:Key"].ToString(), _configuration["Jwt:Issuer"].ToString(), token))
            {
                return false;
            }

            return true;
        }

    }
}
