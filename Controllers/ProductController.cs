using CrudDotNet.Data;
using CrudDotNet.Data.Models;
using Microsoft.AspNetCore.Mvc;

namespace CrudDotNet.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductController : ControllerBase
{
    private readonly AppDbContext _context;
    public ProductController(AppDbContext context)
    {
        _context = context;
    }
    
    [HttpGet]
    public ActionResult<List<ProductModel>> BuscarProdutos()
    {
        var products = _context.Products.ToList();
        return Ok(products);
    }
    
}