using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace DavetiyeWeb.Services;

public static class YonetimOturumu
{
    public static Task GirisYapAsync(HttpContext http, YoneticiDeposu yonetici)
    {
        var kimlik = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.Name, yonetici.KullaniciAdi),
            new Claim("damga", yonetici.Damga)
        ], CookieAuthenticationDefaults.AuthenticationScheme);
        return http.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(kimlik),
            new AuthenticationProperties { IsPersistent = false });
    }

    public static string Ip(HttpContext http) => http.Connection.RemoteIpAddress?.ToString() ?? "bilinmiyor";
}
