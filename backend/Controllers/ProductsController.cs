using backend.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

// GET /api/products — справочник для выпадающего списка на форме создания
// (дефект D-01 из ЛР12: вместо ввода числа — выбор по названию).
[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ProductsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    [Authorize]
    public IActionResult GetAll()
    {
        var products = _db.SoftwareProducts
            .OrderBy(p => p.Name)
            .Select(p => new { p.Id, p.Name })
            .ToList();
        return Ok(products);
    }
}
