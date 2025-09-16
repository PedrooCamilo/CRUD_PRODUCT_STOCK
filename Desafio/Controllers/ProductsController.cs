namespace Desafio.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Desafio.Data;
using Desafio.Models;

[ApiController]
[Route("api/[controller]")] 
public class ProdutosController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProdutosController(AppDbContext context)
    {
        _context = context;
    }


    [HttpGet]
    public async Task<ActionResult<IEnumerable<Produto>>> GetProdutos(
        [FromQuery] string search,
        [FromQuery] string sort,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] bool onlyActive = true)
    {
  
        IQueryable<Produto> query = _context.Produtos.Include(p => p.Categoria);

        if (onlyActive)
        {
            query = query.Where(p => p.Ativo);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(p => p.Nome.Contains(search));
        }
        
        if (!string.IsNullOrWhiteSpace(sort))
        {
            var isDescending = sort.StartsWith("-");
            var sortField = isDescending ? sort.Substring(1) : sort;

            query = (sortField.ToLower()) switch
            {
                "nome" => isDescending ? query.OrderByDescending(p => p.Nome) : query.OrderBy(p => p.Nome),
                "preco" => isDescending ? query.OrderByDescending(p => p.Preco) : query.OrderBy(p => p.Preco),
                "criadoem" => isDescending ? query.OrderByDescending(p => p.CriadoEm) : query.OrderBy(p => p.CriadoEm),
                _ => query.OrderBy(p => p.Id)
            };
        }
        else
        {
            query = query.OrderBy(p => p.Nome);
        }

        var produtos = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
            
        return Ok(produtos);
    }


    [HttpGet("{id}")]
    public async Task<ActionResult<Produto>> GetProduto(int id)
    {
        
        var produto = await _context.Produtos
            .Include(p => p.Categoria)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (produto == null)
        {
            return NotFound("Produto não encontrado.");
        }

        return Ok(produto);
    }

    [HttpPost]
    public async Task<ActionResult<Produto>> PostProduto(Produto produto)
    {

        var categoriaExiste = await _context.Categorias.AnyAsync(c => c.Id == produto.CategoriaId);
        if (!categoriaExiste)
        {
            return NotFound("A Categoria Id fornecida não existe.");
        }
        
        if (produto.Preco <= 0)
        {
            return BadRequest("o preço do produto deve ser maior que zero.");
        }

        _context.Produtos.Add(produto);
        await _context.SaveChangesAsync();

        await _context.Entry(produto).Reference(p => p.Categoria).LoadAsync();

        return CreatedAtAction(nameof(GetProduto), new { id = produto.Id }, produto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutProduto(int id, Produto produto)
    {
        if (id != produto.Id)
        {
            return BadRequest("o ID da rota deve ser o mesmo do objeto.");
        }

        var categoriaExiste = await _context.Categorias.AnyAsync(c => c.Id == produto.CategoriaId);
        if (!categoriaExiste)
        {
            return BadRequest("a Categoria Id fornecida não existe.");
        }
        
        if (produto.Preco <= 0)
        {
            return BadRequest("O preço do produto deve ser maior que zero.");
        }

        _context.Entry(produto).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Produtos.Any(e => e.Id == id))
            {
                return NotFound("Produto não encontrado.");
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduto(int id)
    {
        var produto = await _context.Produtos.FindAsync(id);
        if (produto == null)
        {
            return NotFound("Produto não encontrado.");
        }

        _context.Produtos.Remove(produto);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}