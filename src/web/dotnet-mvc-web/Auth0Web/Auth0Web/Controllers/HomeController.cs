using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Auth0Web.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;

namespace Auth0Web.Controllers;

public class HomeController : Controller
{
    [Authorize]
    public IActionResult Index()
    {
        return View(User.Claims.ToList());
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [Authorize]
    public async Task<IActionResult> AccessToken()
    {
        var accessToken = await HttpContext.GetTokenAsync("access_token");

        using var client = new HttpClient();

        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue(
                "Bearer", accessToken);

        var response = await client.GetAsync(
            "http://localhost:5102/api/profile");

        var result = await response.Content.ReadAsStringAsync();
        
        //var accessToken = await HttpContext.GetTokenAsync("access_token");
        ViewBag.Result = result;
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}