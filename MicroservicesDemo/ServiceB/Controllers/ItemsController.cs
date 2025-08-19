using Microsoft.AspNetCore.Mvc;
using ServiceB.Data;
using ServiceB.Models;

namespace ServiceB.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ItemsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ItemsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Item>> GetAll()
        {
            return Ok(_context.Items.ToList());
        }

        [HttpPost]
        public ActionResult<Item> Create(Item item)
        {
            _context.Items.Add(item);
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetAll), new { id = item.Id }, item);
        }
    }
}
