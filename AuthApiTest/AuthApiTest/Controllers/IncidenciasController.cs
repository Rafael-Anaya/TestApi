using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using AuthApiTest.Models;
using AuthApiTest.Models.DTOs;

namespace AuthApiTest.Controllers
{
    [Route("v1/incidencias")]
    [ApiController]
    [Authorize]
    public class IncidenciasController : Controller
    {
        private readonly AuthApiContext _context;

        public IncidenciasController(AuthApiContext context)
        {
            _context = context;
        }

        // =========================================
        // GET: v1/incidencias
        // =========================================
        [HttpGet]
        public async Task<IActionResult> List()
        {
            var data = await _context.Incidencias
                .Where(x => x.Estado != "Eliminado")
                .Include(x => x.Categoria)
                .Include(x => x.Severidad)
                .Include(x => x.Usuario)
                .ToListAsync();

            if (!data.Any())
            {
                return Ok(new
                {
                    isSuccess = true,
                    message = "No hay incidencias disponibles",
                    value = new List<Incidencia>()
                });
            }

            return Ok(new
            {
                isSuccess = true,
                value = data
            });
        }

        // =========================================
        // GET: v1/incidencias/{id}
        // =========================================
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var incidencia = await _context.Incidencias
                .Include(x => x.Categoria)
                .Include(x => x.Severidad)
                .Include(x => x.Usuario)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (incidencia == null)
                return NotFound(new { message = "Incidencia no encontrada" });

            return Ok(new { isSuccess = true, value = incidencia });
        }

        // =========================================
        // POST: v1/incidencias
        // =========================================
        [HttpPost]
        public async Task<IActionResult> Create(IncidenciaDTO dto)
        {
            if (string.IsNullOrEmpty(dto.Titulo))
                return BadRequest("El título es obligatorio");

            if (dto.Descripcion.Length < 10)
                return BadRequest("La descripción debe tener mínimo 10 caracteres");

            if (!await _context.CatCategorias.AnyAsync(x => x.Id == dto.CategoriaId))
                return BadRequest("Categoría inválida");

            if (!await _context.CatSeveridad.AnyAsync(x => x.Id == dto.SeveridadId))
                return BadRequest("Severidad inválida");

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var incidencia = new Incidencia
            {
                Titulo = dto.Titulo,
                Descripcion = dto.Descripcion,
                CategoriaId = dto.CategoriaId,
                SeveridadId = dto.SeveridadId,
                Estado = "Pendiente",
                UsuarioCreacion = userId,
                FechaRegistro = DateTime.Now
            };


            await _context.Incidencias.AddAsync(incidencia);
            await _context.SaveChangesAsync(); // triggers hacen el resto

            return Ok(new { isSuccess = true, value = incidencia });
        }

        // =========================================
        // PUT: v1/incidencias/{id}/estado
        // =========================================
        [HttpPut("{id}/estado")]
        public async Task<IActionResult> UpdateEstado(int id, UpdateEstadoDTO dto)
        {
            var incidencia = await _context.Incidencias.FindAsync(id);

            if (incidencia == null)
                return NotFound(new { message = "Incidencia no encontrada" });

            var estadoAnterior = incidencia.Estado;

            incidencia.Estado = dto.Estado;

            _context.Incidencias.Update(incidencia);
            await _context.SaveChangesAsync();

            // Registrar bitácora con comentario opcional
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC sp_InsertarBitacoraIncidencia @p0,@p1,@p2,@p3,@p4,@p5",
                incidencia.Id,
                "Cambio de estado",
                estadoAnterior,
                dto.Estado,
                dto.Comentario,
                incidencia.UsuarioCreacion
            );

            // Recargar incidencia completa (como GET BY ID)
            var incidenciaActualizada = await _context.Incidencias
                .Include(x => x.Categoria)
                .Include(x => x.Severidad)
                .Include(x => x.Usuario)
                .FirstOrDefaultAsync(x => x.Id == id);

            return Ok(new
            {
                isSuccess = true,
                value = incidenciaActualizada
            });
        }

        // =========================================
        // DELETE: v1/incidencias/{id}
        // =========================================
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var incidencia = await _context.Incidencias.FindAsync(id);

            if (incidencia == null)
                return NotFound(new { message = "Incidencia no encontrada" });

            incidencia.Estado = "Eliminado";

            _context.Incidencias.Update(incidencia);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                isSuccess = true,
                message = "Incidencia eliminada correctamente"
            });
        }

    }
}
