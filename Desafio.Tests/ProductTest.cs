using Microsoft.EntityFrameworkCore;
using Desafio.Data;
using Desafio.Models;
using Desafio.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace Desafio.Tests;

public class ProdutosControllerTests
{
    private readonly AppDbContext _context;

    public ProdutosControllerTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _context = new AppDbContext(options);
    }

    [Fact]
public async Task PostInvalidProduct()
{
    var controller = new ProdutosController(_context); 

    var newProduct = new Produto
    {
        Nome = "Sofá",
        Preco = 5000,
        CategoriaId = 999 
    };

    var result = await controller.PostProduto(newProduct);

    var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);

    Assert.Equal("A Categoria Id fornecida não existe.", notFoundResult.Value);
}

    [Fact]
    public async Task PostValidProduct()
    {
        
        var CategoryTest = new Categoria { Nome = "Eletrônicos" };
        _context.Categorias.Add(CategoryTest);
        await _context.SaveChangesAsync(); 

        var controller = new ProdutosController(_context);

        var novoProduto = new Produto
        {
            Nome = "Mouse Gamer",
            Preco = 150,
            CategoriaId = CategoryTest.Id 
        };

        var result = await controller.PostProduto(novoProduto);

        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        var produtoRetornado = Assert.IsType<Produto>(createdResult.Value);

        Assert.Equal(novoProduto.Nome, produtoRetornado.Nome);
        Assert.Equal(novoProduto.CategoriaId, produtoRetornado.CategoriaId);
        
        var produtoNoDb = await _context.Produtos.FindAsync(produtoRetornado.Id);
        Assert.NotNull(produtoNoDb);
    }

}