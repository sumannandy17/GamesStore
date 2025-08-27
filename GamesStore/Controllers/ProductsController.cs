using GamesStore.Core;
using GamesStore.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GamesStore.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly StoreContext _context;
        public ProductsController(StoreContext storeContext)
        {
            this._context = storeContext;
        }

        [HttpGet] //http://localhost:5000/api/products/
        public async Task<ActionResult<IEnumerable<Product>>> GetAllProducts()
        {
            return await _context.products.ToListAsync();
        }

        [HttpGet("{id:int}")] //http://localhost:5000/api/products/1
        public async Task<ActionResult<Product>> GetProduct(int id) {
            var product = await _context.products.FindAsync(id);
            if (product == null) {
                return NotFound();
            }
            return product;
        }

        //Notes : put and Post will also require a body->raw->json object for the api to work in Postman.
        //For Post: In the body, do not set value for say "id":4, remove it.

        [HttpPost] //http://localhost:5000/api/products/ 
        public async Task<ActionResult<Product>> AddProduct(Product product) {
            _context.products.Add(product);
            _context.SaveChanges();
            return Ok();
        }

        //FOr Put: Must Set value for say "id":4 in the body->raw->json object.

        [HttpPut("{id:int}")] //http://localhost:5000/api/products/4
        public async Task<ActionResult<Product>> UpdateProduct(int id, Product product) {
            if (product.Id != id || !ProductExists(id)) {
                return BadRequest();
            }
            _context.Entry(product).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")] ////http://localhost:5000/api/products/4
        public async Task<ActionResult> DeleteProduct(int id) {
            var product = await _context.products.FindAsync(id);
            if (product == null) {
                return NotFound();
            }
            _context.products.Remove(product);
            _context.SaveChanges();
            return Ok();
        }

        private bool ProductExists(int id)
        {
            var product = _context.products.AsNoTracking().FirstOrDefault(p => p.Id == id);
            if (product != null)
                return true;
            return false;
        }
    }
}
