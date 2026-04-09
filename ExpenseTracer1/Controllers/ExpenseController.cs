using ExpenseTracker1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker1.Controllers
{
    public class ExpenseController : Controller
    {
        private readonly AppDbContext _context;

        public ExpenseController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var expenses = _context.Expenses
                .Include(e => e.Category)
                .ToList();

            ViewBag.Total = expenses.Sum(e => e.Amount);

            return View(expenses);
        }

        public IActionResult Create()
        {
            ViewBag.Categories = _context.Categories.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Expense exp)
        {
            _context.Expenses.Add(exp);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var exp = _context.Expenses.Find(id);
            ViewBag.Categories = _context.Categories.ToList();
            return View(exp);
        }

        [HttpPost]
        public IActionResult Edit(Expense exp)
        {
            _context.Expenses.Update(exp);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var exp = _context.Expenses.Find(id);
            if (exp != null)
            {
                _context.Expenses.Remove(exp);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}