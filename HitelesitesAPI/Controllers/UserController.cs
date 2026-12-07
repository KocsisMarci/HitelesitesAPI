using HitelesitesAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HitelesitesAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private HitelesitContext _context;

        public UserController(HitelesitContext context) {
            _context = context;
        }


        [HttpPost("NewUser")]


        public async Task<IActionResult> NewUser([FromBody] User user)
        {
            try
            {
                if (user == null) {
                    return BadRequest("Nem lehet üres adatokkal felhasználót létrehozni.");
                }

                await _context.Users.AddAsync(user);

                await _context.SaveChangesAsync();


                return StatusCode(200, new {Message="A usert sikeresen mentettük. ", Obj=user});
            }

            catch (Exception ex) {
                return StatusCode(400, new { Message = "Hiba a létrehozás közben: " + ex.Message, Obj = user});
            }
        }


        [HttpPut("ModUser")]

        public async Task<IActionResult> ModUser([FromBody] User user) {
            try
            {
                var modUser = _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == user.Id);
                
                if (modUser == null)
                {
                    return BadRequest("Nem létező user. ");
                }

                _context.Users.Update(user);

                await _context.SaveChangesAsync();


                return StatusCode(200, new { Message = "A usert sikeresen módosítottuk. ", Obj = user });
            }

            catch (Exception ex)
            {
                return StatusCode(400, new { Message = "Hiba a módosítás közben: " + ex.Message, Obj = user });
            }
        }



        [HttpDelete("DelUser")]

        public async Task<IActionResult> DelUser([FromQuery] int id){
            try
            {
                var delUser = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);

                if (delUser == null)
                {
                    return BadRequest("Nem létező user. ");
                }
                else
                {
                    _context.Users.Remove(delUser);

                    await _context.SaveChangesAsync();


                    return StatusCode(200, new { Message = "A usert sikeresen töröltük. ", Obj = delUser });
                }
            }

            catch (Exception ex)
            {
                return StatusCode(400, new { Message = "Hiba a törlés közben: " + ex.Message});
            }
        }


        [HttpGet("ById/{id}")]

        public async Task<IActionResult> ById([FromQuery] int id) {
            try
            {
                var current = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);

                if (current == null)
                {
                    return BadRequest("Nem létező user. ");
                }

                return StatusCode(200, current);
            }

            catch (Exception ex)
            {
                return StatusCode(400, new { Message = "Hiba a kérés végrehajtása közben: " + ex.Message });
            }
        }
    }
}
