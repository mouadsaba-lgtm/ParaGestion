using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParaGestion.Data;
using ParaGestion.Models;
using ParaGestion.Services;

namespace ParaGestion.Controllers
{
    [Authorize(Roles = RolesUtilisateur.Administrateur)]
    public class UtilisateursController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IPasswordService _passwordService;

        public UtilisateursController(ApplicationDbContext context, IPasswordService passwordService)
        {
            _context = context;
            _passwordService = passwordService;
        }

        public async Task<IActionResult> Index() =>
            View(await _context.Utilisateurs.OrderBy(u => u.Nom).ToListAsync());

        public IActionResult Create() => View(new Utilisateur());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Utilisateur utilisateur, string motDePasse)
        {
            if (string.IsNullOrWhiteSpace(motDePasse) || motDePasse.Length < 6)
                ModelState.AddModelError("motDePasse", "Le mot de passe doit contenir au moins 6 caractères.");

            if (await _context.Utilisateurs.AnyAsync(u => u.Email == utilisateur.Email))
                ModelState.AddModelError(nameof(utilisateur.Email), "Cet email est déjà utilisé.");

            ModelState.Remove(nameof(utilisateur.MotDePasseHash));
            if (!ModelState.IsValid) return View(utilisateur);

            utilisateur.MotDePasseHash = _passwordService.HashPassword(motDePasse);
            _context.Utilisateurs.Add(utilisateur);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Utilisateur créé avec succès.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActif(int id)
        {
            var user = await _context.Utilisateurs.FindAsync(id);
            if (user == null) return NotFound();
            user.EstActif = !user.EstActif;
            await _context.SaveChangesAsync();
            TempData["Success"] = user.EstActif ? "Compte activé." : "Compte désactivé.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(int id, string nouveauMotDePasse)
        {
            if (string.IsNullOrWhiteSpace(nouveauMotDePasse) || nouveauMotDePasse.Length < 6)
            {
                TempData["Error"] = "Le nouveau mot de passe doit contenir au moins 6 caractères.";
                return RedirectToAction(nameof(Index));
            }

            var user = await _context.Utilisateurs.FindAsync(id);
            if (user == null) return NotFound();

            user.MotDePasseHash = _passwordService.HashPassword(nouveauMotDePasse);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Mot de passe modifié avec succès pour {user.NomComplet}.";
            return RedirectToAction(nameof(Index));
        }
    }
}