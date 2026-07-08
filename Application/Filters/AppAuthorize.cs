using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using SwimGo.Application.Dto;
using SwimGo.Application.Services.Interfaces;
using SwimGo.Core.Entities;
using SwimGo.Core.Global;
using SwimGo.Infrastructure.Identity;
using System.Linq;
using System.Threading.Tasks;
using SwimGo.Core.Global.Enum;
using Newtonsoft.Json;

namespace SwimGo.Application.Filters
{
    //Extenting from AuthorizeAttribute or Attribute is upto user choice.
    //You can consider using AuthorizeAttribute if you want to use the predefined properties and functions from Authorize Attribute.
    public class AppAuthorize : AuthorizeAttribute, IAsyncAuthorizationFilter
    {
        public string Permissions { get; set; } //Permission string to get from controller

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            //The below line can be used if you are reading permissions from token
            //var permissionsFromToken=context.HttpContext.User.Claims.Where(x=>x.Type=="Permissions").Select(x=>x.Value).ToList()

            //Identity.Name will have windows logged in user id, in case of Windows Authentication
            //Indentity.Name will have user name passed from token, in case of JWT Authenntication and having claim type "ClaimTypes.Name"
            var userName = context.HttpContext.User.Identity.Name;
            var userId = context.HttpContext.User.Identities.FirstOrDefault().FindFirst("userId").Value;

            var type = context.HttpContext.User.Identities.FirstOrDefault().FindFirst("type").Value;
            long accountUserId = 0;
            long.TryParse(context.HttpContext.User.Identities.FirstOrDefault().FindFirst("accountUserId")?.Value,out accountUserId);

            var lang = context.HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "lang").Value;

            var globalInfo = context.HttpContext.RequestServices.GetService<GlobalInfo>();
            var assignedClubClaim = context.HttpContext.User.Identities.FirstOrDefault().FindFirst("assignedclubs")?.Value;
            var assignedClubIds = new List<long>();
            if (assignedClubClaim !=null)
                 assignedClubIds = JsonConvert.DeserializeObject<List<long>>(assignedClubClaim);
            globalInfo.SetValues(userName, userId, lang, Enum.Parse<UserTypeEnum>(type),assignedClubIds, accountUserId);

            var userManager = context.HttpContext.RequestServices.GetService<ApplicationUserManager>();

            //check if user blocked
            if (await userManager.IsStopped(userId))
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            var requiredPermissions = Permissions?.Split(','); //Multiple permissiosn can be received from controller, delimiter "," is used to get individual values

            bool hasAllowAnonymous = 
                context.ActionDescriptor.EndpointMetadata
                            .Any(em => em.GetType() == typeof(AllowAnonymousAttribute));

            if (!hasAllowAnonymous && requiredPermissions?.Length > 0)
            {
                var grantedPermissions = await userManager.GetUserPermission(globalInfo.UserId);
                if(!grantedPermissions.Any(x=> requiredPermissions.Contains(x)))
                {
                    context.Result = new UnauthorizedResult();
                    return;
                }
            }

            return;
        }

    }
}