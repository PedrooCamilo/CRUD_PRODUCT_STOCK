namespace Desafio.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Desafio.Data; 
using Desafio.Models; 

[ApiController]
[Route("api/[controller]")]
public class CategoriasController : ControllerBase
{
    private readonly AppDbContext _appDbContext;

    public CategoriasController(AppDbContext context)
    {
        _appDbContext = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Categoria>>> GetCategorias(
        [FromQuery] string search,
        [FromQuery] string sort,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] bool onlyActive = true)
    {

        IQueryable<Categoria> query = _appDbContext.Categorias;

        if (onlyActive)
        {
            query = query.Where(c => c.Ativo);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(c => c.Nome.Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(sort))
        {
            var isDescending = sort.StartsWith("-");
            var sortField = isDescending ? sort.Substring(1) : sort;

            query = (sortField.ToLower()) switch
            {
                "nome" => isDescending
                    ? query.OrderByDescending(c => c.Nome)
                    : query.OrderBy(c => c.Nome),
                "criadoem" => isDescending
                    ? query.OrderByDescending(c => c.CriadoEm)
                    : query.OrderBy(c => c.CriadoEm),
                _ => query.OrderBy(c => c.Id) 
            };
        }
        else
        {
            query = query.OrderBy(c => c.Nome); 
        }

        var categorias = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
            
        return Ok(categorias);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Categoria>> GetCategoria(int id)
    {
        var categoria = await _appDbContext.Categorias.FindAsync(id);

        if (categoria == null)
        {
            return NotFound("Categoria não encontrada.");
        }

        return Ok(categoria);
    }
    
    [HttpGet("{id}/produtos")]
    public async Task<ActionResult<Categoria>> GetCategoriaComProdutos(int id)
    {

        var categoria = await _appDbContext.Categorias
            .Include(c => c.Produtos)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (categoria == null)
        {
            return NotFound("categoria não encontrada.");
        }

        return Ok(categoria);
    }

    [HttpPost]
    public async Task<ActionResult<Categoria>> PostCategoria(Categoria categoria)
    {
        if (string.IsNullOrWhiteSpace(categoria.Nome) || categoria.Nome.Length < 3)
        {
           return BadRequest("O nome da categoria é obrigatório e deve ter pelo menos 3 caracteres.");
        }
        
        _appDbContext.Categorias.Add(categoria);
        await _appDbContext.SaveChangesAsync();

        return CreatedAtAction(nameof(GetCategoria), new { id = categoria.Id }, categoria);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutCategoria(int id, Categoria categoria)
    {
        if (id != categoria.Id)
        {
            return BadRequest("O ID da rota deve ser o mesmo do objeto.");
        }

        _appDbContext.Entry(categoria).State = EntityState.Modified;

        try
        {
            await _appDbContext.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_appDbContext.Categorias.Any(e => e.Id == id))
            {
                return NotFound("Categoria não encontrada.");
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCategoria(int id)
    {
        var categoria = await _appDbContext.Categorias.FindAsync(id);
        if (categoria == null)
        {
            return NotFound("Categoria não encontrada.");
        }

        _appDbContext.Categorias.Remove(categoria);
        await _appDbContext.SaveChangesAsync();

        return NoContent();
    }
}