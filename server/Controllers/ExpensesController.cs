using Microsoft.AspNetCore.Mvc;
using server.Data;
using server.Models;

namespace server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExpensesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ExpensesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetExpenses() => Ok(_context.Expenses.ToList());

        [HttpPost]
        public IActionResult AddExpense(Expense expense)
        {
            _context.Expenses.Add(expense);
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetExpenses), expense);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteExpense(int id)
        {
            var exp = _context.Expenses.Find(id);
            if (exp == null) return NotFound();
            _context.Expenses.Remove(exp);
            _context.SaveChanges();
            return NoContent();
        }
    }
}
