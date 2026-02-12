using GatesTestApp.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace GatesTestApp.Controllers
{
    public class UserController : Controller
    {
        HttpClient client = new HttpClient();
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult AddUser()
        {
            return View(new User());
        }

        [HttpGet]
        public async Task<ActionResult<List<User>>> GetUsers()
        {
            try
            {
                var response = await client.GetFromJsonAsync<List<User>>($"https://localhost:7249/api/User");
                if (response == null)
                {
                    return View(new List<User>());
                }
                else
                {
                    return View(response);
                }
                

            }catch (Exception ex)
            {
                return View(new List<User>());
            }
         }

        [HttpGet]
        public async Task<ActionResult<User>> GetUser(int id)
        {
            try
            {
                var response = await client.GetFromJsonAsync<User>($"https://localhost:7249/api/User/{id}");
                if (response == null)
                {
                    return View(new User());
                }
                else
                {
                    return View(response);
                }


            }
            catch (Exception ex)
            {
                return View(new User());
            }
        }



        [HttpDelete]
        public async Task<ActionResult<User>> DeleteUser(int id)
        {
            try
            {
                var response = await client.DeleteFromJsonAsync<User>($"https://localhost:7249/api/User/{id}");
                if (response == null)
                {
                    return View(new User());
                }
                else
                {
                    return View(response);
                }


            }
            catch (Exception ex)
            {
                return View(new User());
            }
        }
        [HttpPost]
        public async Task<ActionResult> AddUser(User user)
        {

            if(!ModelState.IsValid)
            {
                // Re-render form with validation errors
                return View(user);
            }

            try
            {
                var response = await client.PostAsJsonAsync($"https://localhost:7249/api/User", user);
                if (response.IsSuccessStatusCode)
                {
                    ViewBag.Message = "user successfully added!";
                    return RedirectToAction(nameof(Index));
                }
                ViewBag.Message = "Error trying to add user";
                return View(user);
            }
            catch (Exception ex)
            {
                ViewBag.Message = ex.Message;
                return View(new User());
            }
        }
    }
}
