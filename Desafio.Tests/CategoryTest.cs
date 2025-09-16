using Microsoft.EntityFrameworkCore;
using Desafio.Data;
using Desafio.Models;
using Desafio.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace Desafio.Tests;

public class CategoriasControllerTests
{
    private AppDbContext _context;
    public CategoriasControllerTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
    }

    [Fact]
    public async Task PostCategoria_valida()
    {

        var controller = new CategoriasController(_context);

        var novaCategoria = new Categoria
        {
            Nome = "eletrônicos",
            Descricao = "dispositivos eletrônicos"
        };



        var result = await controller.PostCategoria(novaCategoria);



        var actionResult = Assert.IsType<CreatedAtActionResult>(result.Result);

        var categoryReturned = Assert.IsType<Categoria>(actionResult.Value);

        Assert.Equal(novaCategoria.Nome, categoryReturned.Nome);
        Assert.Equal(novaCategoria.Descricao, categoryReturned.Descricao);

        var categoriaNoDb = await _context.Categorias.FindAsync(categoryReturned.Id);
        Assert.NotNull(categoriaNoDb);
    }

    [Fact]
    public async Task PostCategory_notValid()
    {
        var controller = new CategoriasController(_context);

        var novaCategoria = new Categoria
        {
            Nome = "",
            Descricao = "dispositivos eletrônicos "
        };

        var result = await controller.PostCategoria(novaCategoria);

        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);

        Assert.IsType<string>(badRequestResult.Value);
        Assert.Equal("O nome da categoria é obrigatório e deve ter pelo menos 3 caracteres.", badRequestResult.Value);
    }
    
    [Fact]
public async Task GetCategories()
{
    var listaCategorias = new List<Categoria>();
    for (int i = 1; i <= 15; i++)
    {
        listaCategorias.Add(new Categoria { Nome = $"Categoria {i:D2}" });
    }
    _context.Categorias.AddRange(listaCategorias);
    await _context.SaveChangesAsync();

    var controller = new CategoriasController(_context);

    var resultado = await controller.GetCategorias(
        search: null,
        sort: "nome", 
        page: 2,
        pageSize: 5,
        onlyActive: false
    );

    var okResult = Assert.IsType<OkObjectResult>(resultado.Result);
    var categorias = Assert.IsAssignableFrom<IEnumerable<Categoria>>(okResult.Value).ToList();

    Assert.Equal(5, categorias.Count);

    Assert.Equal("Categoria 06", categorias.First().Nome);
    Assert.Equal("Categoria 10", categorias.Last().Nome);
}
}