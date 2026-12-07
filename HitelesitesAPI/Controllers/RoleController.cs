using HitelesitesAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HitelesitesAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {

        public HitelesitContext _context;

        public RoleController(HitelesitContext context) {
            _context = context;
        }

        [HttpPost("NewRole")]


        public async Task<IActionResult> NewRole([FromBody] Role role)
        {
            try
            {
                if (role == null)
                {
                    return BadRequest("Nem lehet üres adatokkal jogosultságot létrehozni.");
                }

                await _context.Roles.AddAsync(role);

                await _context.SaveChangesAsync();


                return StatusCode(200, new { Message = "A szerepkört sikeresen mentettük. ", Obj = role });
            }

            catch (Exception ex)
            {
                return StatusCode(400, new { Message = "Hiba a létrehozás közben: " + ex.Message, Obj = role });
            }
        }


        [HttpPut("ModRole")]

        public async Task<IActionResult> ModRole([FromBody] Role role)
        {
            try
            {
                var modRole = _context.Roles.AsNoTracking().FirstOrDefaultAsync(u => u.Id == role.Id);

                if (modRole == null)
                {
                    return BadRequest("Nem létező Role. ");
                }

                _context.Roles.Update(role);

                await _context.SaveChangesAsync();


                return StatusCode(200, new { Message = "A Rolet sikeresen módosítottuk. ", Obj = 
                   role});
            }

            catch (Exception ex)
            {
                return StatusCode(400, new { Message = "Hiba a módosítás közben: " + ex.Message, Obj = role });
            }
        }



        [HttpDelete("DelRole")]

        public async Task<IActionResult> DelRole([FromQuery] int id)
        {
            try
            {
                var delRole = await _context.Roles.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);

                if (delRole == null)
                {
                    return BadRequest("Nem létező szerepkör");
                }
                else
                {
                    _context.Roles.Remove(delRole);

                    await _context.SaveChangesAsync();


                    return StatusCode(200, new { Message = "A szerepkört sikeresen töröltük. ", Obj = delRole });
                }
            }

            catch (Exception ex)
            {
                return StatusCode(400, new { Message = "Hiba a törlés közben: " + ex.Message });
            }
        }


        [HttpGet("ById/{id}")]

        public async Task<IActionResult> ById([FromQuery] int id)
        {
            try
            {
                var current = await _context.Roles.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);

                if (current == null)
                {
                    return BadRequest("Nem létező szerepkör");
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
