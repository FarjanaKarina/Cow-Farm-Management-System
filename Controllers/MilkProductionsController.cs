using CowFarm.Data;
using CowFarm.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CowFarm.Controllers
{
    public class MilkProductionsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MilkProductionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: MilkProductions
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.MilkProductions.Include(m => m.Cow);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: MilkProductions/Details/5
        [Authorize]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var milkProduction = await _context.MilkProductions
                .Include(m => m.Cow)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (milkProduction == null) return NotFound();

            return View(milkProduction);
        }

        // GET: MilkProductions/Create
        [Authorize]
        public IActionResult Create()
        {
            ViewData["CowId"] = new SelectList(_context.Cow, "Id", "Name");
            ViewData["Shifts"] = new SelectList(new List<string> { "Morning", "Evening" });
            ViewData["RemarksList"] = new SelectList(new List<string> { "Good Production", "Average", "Low Yield", "Cow Unwell" });
            return View();
        }

        // POST: MilkProductions/Create
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CowId,Date,Quantity,Shift,Remarks")] MilkProduction milkProduction)
        {
            if (milkProduction.Date.Date > DateTime.Today)
                ModelState.AddModelError("Date", "Date cannot be in the future.");

            if (milkProduction.Quantity <= 0)
                ModelState.AddModelError("Quantity", "Quantity must be greater than 0.");

            if (ModelState.IsValid)
            {
                _context.Add(milkProduction);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Details), new { id = milkProduction.Id });
            }

            ViewData["CowId"] = new SelectList(_context.Cow, "Id", "Name", milkProduction.CowId);
            ViewData["Shifts"] = new SelectList(new List<string> { "Morning", "Evening" }, milkProduction.Shift);
            ViewData["RemarksList"] = new SelectList(new List<string> { "Good Production", "Average", "Low Yield", "Cow Unwell" }, milkProduction.Remarks);
            return View(milkProduction);
        }

        // GET: MilkProductions/Edit/5
        [Authorize]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var milkProduction = await _context.MilkProductions.FindAsync(id);
            if (milkProduction == null) return NotFound();

            ViewData["CowId"] = new SelectList(_context.Cow, "Id", "Name", milkProduction.CowId);
            ViewData["Shifts"] = new SelectList(new List<string> { "Morning", "Evening" }, milkProduction.Shift);
            ViewData["RemarksList"] = new SelectList(new List<string> { "Good Production", "Average", "Low Yield", "Cow Unwell" }, milkProduction.Remarks);
            return View(milkProduction);
        }

        // POST: MilkProductions/Edit/5
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,CowId,Date,Quantity,Shift,Remarks")] MilkProduction milkProduction)
        {
            if (id != milkProduction.Id) return NotFound();

            if (milkProduction.Date.Date > DateTime.Today)
                ModelState.AddModelError("Date", "Date cannot be in the future.");

            if (milkProduction.Quantity <= 0)
                ModelState.AddModelError("Quantity", "Quantity must be greater than 0.");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(milkProduction);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.MilkProductions.Any(e => e.Id == milkProduction.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Details), new { id = milkProduction.Id });
            }

            ViewData["CowId"] = new SelectList(_context.Cow, "Id", "Name", milkProduction.CowId);
            ViewData["Shifts"] = new SelectList(new List<string> { "Morning", "Evening" }, milkProduction.Shift);
            ViewData["RemarksList"] = new SelectList(new List<string> { "Good Production", "Average", "Low Yield", "Cow Unwell" }, milkProduction.Remarks);
            return View(milkProduction);
        }

        // GET: MilkProductions/Delete/5
        [Authorize]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var milkProduction = await _context.MilkProductions
                .Include(m => m.Cow)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (milkProduction == null) return NotFound();

            return View(milkProduction);
        }

        // POST: MilkProductions/Delete/5
        [Authorize]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var milkProduction = await _context.MilkProductions.FindAsync(id);
            if (milkProduction != null)
                _context.MilkProductions.Remove(milkProduction);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
