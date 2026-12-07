using HitelesitesAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HitelesitesAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]

    public class BefizetesController : ControllerBase
    {

        private HitelesitContext _context;

       public BefizetesController(HitelesitContext context) {
            _context = context;
        }

       
        [HttpGet("GetAll")]

        public async Task<IActionResult> GetAll()
        {
            try
            {
                var result = await _context.Befizetes.AsNoTracking().ToListAsync();
                return Ok(result);

            }


            catch (Exception ex) {
                return BadRequest("Hiba a művelet során\n" + ex.Message);
            }
        }
    }
}
