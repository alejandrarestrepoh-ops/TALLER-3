using ejercicio3taller3.Data;
using ejercicio3taller3.models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ejercicio3taller3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriaController : ControllerBase
    {
        private readonly AppDbContext _db;

        public CategoriaController(AppDbContext db)
        {
            _db = db;
        }

        //Metodo Get 
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Categoria>>> Get()
        {
            var categorias = await _db.Categorias.ToListAsync();
            return Ok(categorias);
        }

        [HttpGet("{id}")]

        public async Task<ActionResult<Categoria>> GetById(int id)
        {
            var categoria = await _db.Categorias.FindAsync(id);

            if (categoria == null)
            {
                return NotFound(new { mensaje = "Categoria no encontrada" });
            }

            return Ok(categoria);
        }
        // POST: api/Categoria  (Crear)
        [HttpPost]
        public async Task<ActionResult<Categoria>> Post([FromBody] Categoria categoria)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _db.Categorias.Add(categoria);
            await _db.SaveChangesAsync();

            // Devuelve 201 Created + la categoría recién creada
            return CreatedAtAction(nameof(GetById), new { id = categoria.Id }, categoria);
        }

        // PUT: api/Categoria/5  (Editar)
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Categoria categoria)
        {
            if (id != categoria.Id)
            {
                return BadRequest(new { mensaje = "El ID de la URL no coincide con el ID del cuerpo" });
            }

            _db.Entry(categoria).State = EntityState.Modified;

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CategoriaExists(id))
                {
                    return NotFound(new { mensaje = "Categoria no encontrada" });
                }
                throw;
            }

            return NoContent(); // 204 No Content (estándar en API)
        }

        // DELETE: api/Categoria/5  (Eliminar)
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var categoria = await _db.Categorias.FindAsync(id);

            if (categoria == null)
            {
                return NotFound(new { mensaje = "Categoria no encontrada" });
            }

            _db.Categorias.Remove(categoria);
            await _db.SaveChangesAsync();

            return NoContent(); // 204 No Content
        }

        // Método auxiliar (igual que en el MVC)
        private bool CategoriaExists(int id)
        {
            return _db.Categorias.Any(e => e.Id == id);
        }
    }
}