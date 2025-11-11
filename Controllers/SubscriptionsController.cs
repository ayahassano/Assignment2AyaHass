using Assignment.Data;
using Assignment.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Assignment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubscriptionsController : ControllerBase
    {
        private readonly ISPContext _context;
        public SubscriptionsController(ISPContext context) => _context = context;

        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _context.Subscriptions.Include(s => s.Customer).Include(s => s.ServicePlan).ToListAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var sub = await _context.Subscriptions.FindAsync(id);
            if (sub == null) return NotFound();
            return Ok(sub);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Subscription sub)
        {
            _context.Subscriptions.Add(sub);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = sub.Id }, sub);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Subscription updated)
        {
            if (id != updated.Id) return BadRequest();
            _context.Entry(updated).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var sub = await _context.Subscriptions.FindAsync(id);
            if (sub == null) return NotFound();
            _context.Subscriptions.Remove(sub);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
