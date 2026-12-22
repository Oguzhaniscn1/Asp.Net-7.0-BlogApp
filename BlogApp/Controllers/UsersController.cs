using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata;
using System.Security.Claims;
using BlogApp.Data.Abstract;
using BlogApp.Data.Concrete.EfCore;
using BlogApp.Entity;
using BlogApp.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace BlogApp.Controllers
{

    public class UsersController : Controller
    {

        private readonly IUserRepository _userRepository;
        private readonly PasswordHasher<User> _passwordHasher = new();
        public UsersController(IUserRepository userRepository)
        {
            _userRepository=userRepository;
        }

       
        public IActionResult Login()
        {
            if(User.Identity!.IsAuthenticated)
            {
                return RedirectToAction("Index","Posts");
            }
            return View();
        }

        public IActionResult Register()
        {

            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if(ModelState.IsValid)
            {
                var user=await _userRepository.Users.FirstOrDefaultAsync(x=>x.UserName==model.UserName||x.Email==model.Email);
                if(user==null)
                {
                    var newUser = new User{
                        UserName=model.UserName,
                        Name=model.Name,
                        Email=model.Email,
                        Image="p2.jpg"
                    };
                    newUser.Password = _passwordHasher.HashPassword(newUser, model.Password!);
                    _userRepository.CreateUser(newUser);
                    return RedirectToAction("Login");
                }
                else
                {
                    ModelState.AddModelError("","username veya email kullanımda.");
                }
                
            }
            return View(model);
        }


        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Login");
        }




        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if(ModelState.IsValid)
            {
                var isUser=_userRepository.Users.FirstOrDefault(x=>x.Email==model.Email);

                if(isUser?.Password!=null && _passwordHasher.VerifyHashedPassword(isUser, isUser.Password, model.Password!) != PasswordVerificationResult.Failed)
                {
                    var userClaims=new List<Claim>();
                    userClaims.Add(new Claim(ClaimTypes.NameIdentifier, isUser.UserId.ToString()));
                    userClaims.Add(new Claim(ClaimTypes.Name, isUser.UserName??""));
                    userClaims.Add(new Claim(ClaimTypes.GivenName, isUser.UserName??""));
                    userClaims.Add(new Claim(ClaimTypes.UserData, isUser.Image??""));


                    if(isUser.Email=="info@oguzhaniscn.com")
                    {
                        userClaims.Add(new Claim(ClaimTypes.Role, "Admin"));

                    }

                    var claimsIdentity=new ClaimsIdentity(userClaims,CookieAuthenticationDefaults.AuthenticationScheme);
                    var authProperties=new AuthenticationProperties
                    {
                        IsPersistent=true
                    };
                    await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,new ClaimsPrincipal(claimsIdentity),authProperties);

                    return RedirectToAction("Index","Posts");
                }
                else
                {
                ModelState.AddModelError("","kullanıcı adı veya sifre yanlış");
                }
            }




            return View(model);
        }




    }


}