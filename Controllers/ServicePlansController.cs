using Assignment.Data;
using Assignment.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Assignment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServicePlansController : ControllerBase
    {
        private readonly ISPContext _context;
        public ServicePlansController(ISPContext context) => _context = context;

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _context.ServicePlans.ToListAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var plan = await _context.ServicePlans.FindAsync(id);
            if (plan == null) return NotFound();
            return Ok(plan);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ServicePlan plan)
        {
            _context.ServicePlans.Add(plan);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = plan.Id }, plan);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ServicePlan updated)
        {
            if (id != updated.Id) return BadRequest();
            _context.Entry(updated).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var plan = await _context.ServicePlans.FindAsync(id);
            if (plan == null) return NotFound();
            _context.ServicePlans.Remove(plan);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
