using Microsoft.AspNetCore.Mvc;
using PartyProject.Models;

namespace PartyProject.Controllers
{
    public class InvitationsController : Controller
    {
        private readonly PartyDbContext _db;

        public InvitationsController(PartyDbContext context)
        {
            _db = context;
        }

        public IActionResult Create (int partyId)
        {
            ViewBag.PartyId = partyId;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Invitation invitation)
        {
            if (ModelState.IsValid)
            {
                _db.Add(invitation);
                await _db.SaveChangesAsync();
                return RedirectToAction("Details", "Parties", new { id = invitation.PartyId });
            }
            ViewBag.PartyId = invitation.PartyId;
            return View(invitation);
        }

        public async Task<IActionResult> SendEmail(int id)
        {
            var invite = await _db.Invitations.FindAsync(id);
            if (invite != null)
            {
                invite.IsSent = true;
                _db.Update(invite);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction("Details", "Parties", new { id = invite?.PartyId }); 
        }

        public async Task<IActionResult> Respond(int id, ResponseStatus status)
        {
            var invite = await _db.Invitations.FindAsync(id);
            if (invite != null)
            {
                invite.Status = status;
                _db.Update(invite);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction("Index", "Parties");
        }

        public IActionResult Index()

        {
            return View();
        }
    }
}
