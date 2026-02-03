using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PartyProject.Models;

namespace PartyProject.Controllers
{
    public class PartiesController : Controller
    {
        private readonly PartyDbContext partydb;

        public PartiesController(PartyDbContext context)
        {
            partydb = context;
        }

        // GET: Parties
        public async Task<IActionResult> Index()
        {
            var userEmail = User.Identity?.Name;

            if (userEmail != null)
            {
                var myInvites = await partydb.Invitations.Include(i => i.Party)
                    .Where(i => i.GuestEmail == userEmail && i.Status == PartyProject.Models.ResponseStatus.Pending && i.IsSent == true)
                    .ToListAsync();
                ViewBag.MyInvites = myInvites;
            }
            return View(await partydb.Parties.Where(p => !p.IsDeleted).ToListAsync());
        }

        // GET: Parties/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var party = await partydb.Parties
                .FirstOrDefaultAsync(m => m.Id == id);
            if (party == null)
            {
                return NotFound();
            }

            return View(party);
        }

        // GET: Parties/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Parties/Create

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Description,EventDate,Location,IsDeleted")] PartyProject.Models.Party party)
        {
            if (ModelState.IsValid)
            {
                partydb.Add(party);
                await partydb.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(party);
        }

        // GET: Parties/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var party = await partydb.Parties.FindAsync(id);
            if (party == null)
            {
                return NotFound();
            }
            return View(party);
        }

        // POST: Parties/Edit/5

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Description,EventDate,Location,IsDeleted")] PartyProject.Models.Party party)
        {
            if (id != party.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                partydb.Update(party);
                await partydb.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(party);
        }

        // GET: Parties/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var party = await partydb.Parties
                .FirstOrDefaultAsync(m => m.Id == id);
            if (party == null)
            {
                return NotFound();
            }

            return View(party);
        }

        // POST: Parties/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var party = await partydb.Parties.FindAsync(id);
            if (party != null)
            {
                party.IsDeleted = true;
                partydb.Parties.Update(party);
                await partydb.SaveChangesAsync();

                TempData["UndoId"] = id;
                TempData["Message"] = "Party deleted successfully.";
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> UndoDelete(int id)
        {
            var party = await partydb.Parties.FirstOrDefaultAsync(p => p.Id == id);

            if ( party != null)
            {
                party.IsDeleted = false;
                partydb.Parties.Update(party);
                await partydb.SaveChangesAsync();
                TempData["Message"] = "Party restored!";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
