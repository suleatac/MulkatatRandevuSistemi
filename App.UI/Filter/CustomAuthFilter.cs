using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace App.UI.Filter
{
    public class CustomAuthFilter : IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            // Oturumdan "UserId" anahtarıyla kaydedilen değeri al.
            int? userId = context.HttpContext.Session.GetInt32("UserId");

            // Eğer değer null ise (kullanıcı giriş yapmamışsa)...
            if (userId == null)
            {
                // Kullanıcıyı giriş sayfasına yönlendir.
                context.Result = new RedirectToActionResult("Index", "Auth", null);
            }
        }
    }
}
