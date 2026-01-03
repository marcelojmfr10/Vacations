using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Vacations.Backend.Data;
using Vacations.Backend.Entities;

namespace Vacations.Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : Controller
    {
        private readonly DataContext _context;

        public EmployeesController(DataContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAsync()
        {
            return Ok(await _context.Employees.AsNoTracking().ToListAsync());
        }

        [HttpGet("totalDias/{code}")]
        public async Task<IActionResult> GetTotalDays(string code)
        {
            var result = await _context.Periods
                .Where(x => x.Employee!.Code == code)
                .Select(s => s.Days).SumAsync();

            return Ok(result);
        }

        [HttpGet("periods/{code}")]
        public async Task<IActionResult> GetPeriods(string code)
        {
            var result = await _context.Periods
                .Where(x => x.Employee!.Code == code).Select(x => new { x.StartDate, x.EndDate, x.Days }).ToListAsync();

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAsync(int id)
        {
            var Employee = await _context.Employees.FindAsync(id);
            if (Employee == null)
            {
                return NotFound();
            }
            return Ok(Employee);
        }

        [HttpPost]
        public async Task<IActionResult> PostAsync(Employee employee)
        {
            _context.Add(employee);
            await _context.SaveChangesAsync();
            return Ok(employee);
        }

        [HttpPut]
        public async Task<IActionResult> PutAsync(Employee employee)
        {
            _context.Update(employee);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                return NotFound();
            }
            _context.Remove(employee);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
