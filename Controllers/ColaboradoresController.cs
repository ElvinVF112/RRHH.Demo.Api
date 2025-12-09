using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RRHH.Demo.Api.Data;
using RRHH.Demo.Api.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RRHH.Demo.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ColaboradoresController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ColaboradoresController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Colaboradores
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Colaborador>>> Get()
        {
            var lista = await _context.Colaboradores.ToListAsync();
            return Ok(lista);
        }

        // GET: api/Colaboradores/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Colaborador>> GetById(int id)
        {
            var colaborador = await _context.Colaboradores.FirstOrDefaultAsync(c => c.Id == id);

            if (colaborador == null)
                return NotFound();

            return Ok(colaborador);
        }
    }
}
