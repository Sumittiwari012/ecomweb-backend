using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ProductsController(AppDbContext context) { 
            _context = context;
        }
        [HttpGet]
        [Route("AllProduct")]
        public async Task<IActionResult> AllProduct()
        {
            try {
                var allpdt = await _context.Product.Include(p => p.Categories).OrderBy(x => x.Id).ToListAsync();
                return Ok(allpdt);
            }
            catch {
                throw;
            }
        }

        [HttpGet]
        [Route("ByPdtId")]
        public async Task<IActionResult> ByProductId(int id)
        {
            try
            {
                var pdt = await _context.Product.Include(p => p.Categories).FirstOrDefaultAsync(x=>x.Id==id);
                return Ok(pdt);
            }
            catch
            {
                throw;
            }
        }
        [HttpGet]
        [Route("ByPdtCatId")]
        public async Task<IActionResult> ByProductCatId(int id)
        {
            try
            {
                var pdt = await _context.Product.Include(p => p.Categories).Where(x => x.Category == id).ToListAsync();
                return Ok(pdt);
            }
            catch
            {
                throw;
            }
        }

    }
}
