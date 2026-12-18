using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimeVideo.Models;

namespace PrimeVideo.Controllers;

[Authorize(Roles = "Administrador")]
public class AdminController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;

    public AdminController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<IActionResult> Users()
    {
        var users = await _userManager.Users.OrderBy(user => user.Email).ToListAsync();
        var rows = new List<AdminUserRow>(users.Count);
        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            rows.Add(new AdminUserRow
            {
                Id = user.Id,
                Email = user.Email ?? user.UserName ?? "(sin correo)",
                Role = roles.FirstOrDefault(role => role is "Administrador" or "Consulta") ?? "Sin rol"
            });
        }

        return View(new AdminUserViewModel { Users = rows });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignRole(string userId, string role)
    {
        if (role is not ("Administrador" or "Consulta"))
        {
            return BadRequest();
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return NotFound();
        }

        var currentRoles = await _userManager.GetRolesAsync(user);
        if (currentRoles.Contains("Administrador") && role != "Administrador")
        {
            var admins = await _userManager.GetUsersInRoleAsync("Administrador");
            if (admins.Count <= 1)
            {
                TempData["RoleMessage"] = "Debe existir al menos un usuario Administrador.";
                return RedirectToAction(nameof(Users));
            }
        }

        var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);
        if (!removeResult.Succeeded)
        {
            TempData["RoleMessage"] = string.Join("; ", removeResult.Errors.Select(error => error.Description));
            return RedirectToAction(nameof(Users));
        }

        var addResult = await _userManager.AddToRoleAsync(user, role);
        TempData["RoleMessage"] = addResult.Succeeded
            ? $"Rol {role} asignado a {user.Email}."
            : string.Join("; ", addResult.Errors.Select(error => error.Description));

        return RedirectToAction(nameof(Users));
    }
}
