using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RGMotors.Data;
using RGMotors.Models;

namespace RGMotors.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var cantidad = await _context.Set<Producto>().CountAsync();

            return Content($"Conexion correcta. Productos registrados: {cantidad}");
        }
    }
}