using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Entities;
using Services;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Text.Json;
using WebApiShop.Properties;
namespace WebApiShop.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PasswordController : ControllerBase
    {
        PasswordService password = new PasswordService();

        [HttpPost]
        public ActionResult<Password> Post([FromBody] Password passwordFromUser)
        {
            Password password1=password.CheckPassword(passwordFromUser);
            return Ok(password1);
        }
    }
}
