using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using Sensy.UserManagement.Models;

namespace Sensy.UserManagement.Controllers;

[ApiController]
[Route("api/tenants")]
[Authorize(Roles = "Admin")] // فقط ادمین اصلی سیستم
public class TenantsController : ControllerBase
{
    private readonly IMongoCollection<Tenant> _tenants;

    public TenantsController(IConfiguration config)
    {
        var client = new MongoClient(config["Mongo:ConnectionString"]);
        var db = client.GetDatabase(config["Mongo:Database"]);
        _tenants = db.GetCollection<Tenant>("tenants");
    }

    [HttpPost]
    public async Task<IActionResult> CreateTenant([FromBody] Tenant tenant)
    {
        await _tenants.InsertOneAsync(tenant);
        return Ok(tenant);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _tenants.Find(_ => true).ToListAsync());
}
