using ejercicio3taller3.Data;
using ejercicio3taller3.models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ejercicio3taller3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoController : ControllerBase
    {
        private readonly AppDbContext _db;

        public ProductoController(AppDbContext db)
        {
            _db = db;
        }

        // GET: api/Producto
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Producto>>> Get()
        {
            var productos = await _db.Productos
                .Include(p => p.Category)           // ← Trae también la categoría para que veas el nombre
                .ToListAsync();

            return Ok(productos);
        }

        // GET: api/Producto/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Producto>> GetById(int id)
        {
            var producto = await _db.Productos
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (producto == null)
            {
                return NotFound(new { mensaje = "Producto no encontrado" });
            }

            return Ok(producto);
        }

        // POST: api/Producto  (Crear)
        [HttpPost]
        public async Task<ActionResult<Producto>> Post([FromBody] Producto producto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _db.Productos.Add(producto);
            await _db.SaveChangesAsync();

            // Devuelve 201 Created + la URL del nuevo producto
            return CreatedAtAction(nameof(GetById), new { id = producto.Id }, producto);
        }

        // PUT: api/Producto/5  (Editar)
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Producto producto)
        {
            if (id != producto.Id)
            {
                return BadRequest(new { mensaje = "El ID de la URL no coincide con el ID del cuerpo" });
            }

            _db.Entry(producto).State = EntityState.Modified;

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductoExists(id))
                {
                    return NotFound(new { mensaje = "Producto no encontrado" });
                }
                throw;
            }

            return NoContent(); // 204 No Content (estándar REST)
        }

        // DELETE: api/Producto/5  (Eliminar)
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var producto = await _db.Productos.FindAsync(id);

            if (producto == null)
            {
                return NotFound(new { mensaje = "Producto no encontrado" });
            }

            _db.Productos.Remove(producto);
            await _db.SaveChangesAsync();

            return NoContent(); // 204 No Content
        }

        // Método auxiliar privado
        private bool ProductoExists(int id)
        {
            return _db.Productos.Any(e => e.Id == id);
        }
    }
}