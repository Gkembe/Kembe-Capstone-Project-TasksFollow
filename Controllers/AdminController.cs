
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TasksFollow.Models;

namespace TasksFollow.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        // GET: Admin/Index
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var currentAdmin = await _userManager.GetUserAsync(User);

            if (currentAdmin == null || !currentAdmin.IsActive)
            {
                return Forbid();
            }

            // Retrieve all users assigned to the Admin role
            var admins = await _userManager.GetUsersInRoleAsync("Admin");

            return View(admins.OrderBy(a => a.FirstName).ToList());
        }

        // GET: Admin/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var currentAdmin = await _userManager.GetUserAsync(User);

            if (currentAdmin == null || !currentAdmin.IsActive)
            {
                return Forbid();
            }

            return View(new CreateAdminViewModel());
        }

        // POST: Admin/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateAdminViewModel model)
        {
            // Verify that the current administrator is active
            var currentAdmin = await _userManager.GetUserAsync(User);

            if (currentAdmin == null || !currentAdmin.IsActive)
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Check whether the email address is already registered
            var existingUser = await _userManager.FindByEmailAsync(model.Email.Trim());

            if (existingUser != null)
            {
                ModelState.AddModelError("Email", "This email address is already in use.");
                return View(model);
            }

            // Create an administrator without assigning a company
            var admin = new ApplicationUser
            {
                FirstName = model.FirstName.Trim(),
                MiddleName = model.MiddleName?.Trim(),
                LastName = model.LastName.Trim(),
                Email = model.Email.Trim(),
                UserName = model.Email.Trim(),
                PhoneNumber = model.PhoneNumber?.Trim(),
                CompanyID = null,
                IsActive = true,
                EmailConfirmed = false
            };

            // Create the account using ASP.NET Core Identity
            var result = await _userManager.CreateAsync(admin, model.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }

                return View(model);
            }

            // Assign the Admin role to the new account
            var roleResult = await _userManager.AddToRoleAsync(admin, "Admin");

            if (!roleResult.Succeeded)
            {
                // Remove the account if the role assignment fails
                var deleteResult = await _userManager.DeleteAsync(admin);

                foreach (var error in roleResult.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }

                if (!deleteResult.Succeeded)
                {
                    ModelState.AddModelError("", "Account cleanup failed. Please contact support.");
                }

                return View(model);
            }

            TempData["SuccessMessage"] = "Administrator created successfully.";
            return RedirectToAction(nameof(Index));
        }



        // GET: Admin/Details/id
        [HttpGet]
        public async Task<IActionResult> Details(string id)
        {
            // Verify that the logged-in administrator is active
            var currentAdmin = await _userManager.GetUserAsync(User);

            if (currentAdmin == null || !currentAdmin.IsActive)
            {
                return Forbid();
            }

            // Find the selected administrator
            var admin = await _userManager.FindByIdAsync(id);

            if (admin == null || !await _userManager.IsInRoleAsync(admin, "Admin"))
            {
                return NotFound();
            }

            return View(admin);
        }



        // GET: Admin/Edit/id
        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            // Verify that the logged-in administrator is active
            var currentAdmin = await _userManager.GetUserAsync(User);

            if (currentAdmin == null || !currentAdmin.IsActive)
            {
                return Forbid();
            }

            // Find the administrator to edit
            var admin = await _userManager.FindByIdAsync(id);

            if (admin == null || !await _userManager.IsInRoleAsync(admin, "Admin"))
            {
                return NotFound();
            }

            // Load the administrator's information into the ViewModel
            var model = new EditAdminViewModel
            {
                Id = admin.Id,
                FirstName = admin.FirstName,
                MiddleName = admin.MiddleName,
                LastName = admin.LastName,
                Email = admin.Email ?? "",
                PhoneNumber = admin.PhoneNumber
            };

            return View(model);
        }


        // POST: Admin/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditAdminViewModel model)
        {
            // Verify that the logged-in administrator is active
            var currentAdmin = await _userManager.GetUserAsync(User);

            if (currentAdmin == null || !currentAdmin.IsActive)
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Verify that the selected account belongs to an administrator
            var admin = await _userManager.FindByIdAsync(model.Id);

            if (admin == null || !await _userManager.IsInRoleAsync(admin, "Admin"))
            {
                return NotFound();
            }

            var newEmail = model.Email.Trim();

            // Check whether another user already uses this email address
            var existingUser = await _userManager.FindByEmailAsync(newEmail);

            if (existingUser != null && existingUser.Id != admin.Id)
            {
                ModelState.AddModelError("Email", "This email address is already in use.");
                return View(model);
            }

            // Check whether another account already uses this username
            var existingUsername = await _userManager.FindByNameAsync(newEmail);

            if (existingUsername != null && existingUsername.Id != admin.Id)
            {
                ModelState.AddModelError("Email", "This email address is already used as a username.");
                return View(model);
            }

            // Update the administrator's personal information
            admin.FirstName = model.FirstName.Trim();
            admin.MiddleName = model.MiddleName?.Trim();
            admin.LastName = model.LastName.Trim();
            admin.PhoneNumber = model.PhoneNumber?.Trim();

            // Update the email and username together
            if (!string.Equals(admin.Email, newEmail, StringComparison.OrdinalIgnoreCase))
            {
                admin.Email = newEmail;
                admin.UserName = newEmail;
                admin.EmailConfirmed = false;
                admin.SecurityStamp = Guid.NewGuid().ToString();
            }

            // Save the updated administrator account
            var result = await _userManager.UpdateAsync(admin);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }

                return View(model);
            }

            TempData["SuccessMessage"] = "Administrator information has been updated successfully.";

            return RedirectToAction(nameof(Details), new { id = admin.Id });
        }



        // GET: Admin/ResetPassword/id
        [HttpGet]
        public async Task<IActionResult> ResetPassword(string id)
        {
            // Get the logged-in administrator
            var currentAdmin = await _userManager.GetUserAsync(User);

            if (currentAdmin == null || !currentAdmin.IsActive)
            {
                return Forbid();
            }

            // Find the selected administrator
            var admin = await _userManager.FindByIdAsync(id);

            if (admin == null || !await _userManager.IsInRoleAsync(admin, "Admin"))
            {
                return NotFound();
            }

            // Prevent administrators from resetting their own passwords
            if (currentAdmin.Id == admin.Id)
            {
                return Forbid();
            }

            // Prepare the reset password form
            var model = new ResetAdminPasswordViewModel
            {
                AdminId = admin.Id,
                AdminName = $"{admin.FirstName} {admin.MiddleName} {admin.LastName}"
            };

            return View(model);
        }


        // POST: Admin/ResetPassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetAdminPasswordViewModel model)
        {
            // Get the logged-in administrator
            var currentAdmin = await _userManager.GetUserAsync(User);

            if (currentAdmin == null || !currentAdmin.IsActive)
            {
                return Forbid();
            }

            // Find the selected administrator
            var admin = await _userManager.FindByIdAsync(model.AdminId);

            if (admin == null || !await _userManager.IsInRoleAsync(admin, "Admin"))
            {
                return NotFound();
            }

            // Prevent administrators from resetting their own passwords
            if (currentAdmin.Id == admin.Id)
            {
                return Forbid();
            }

            // Retrieve the administrator's name from the database
            model.AdminName = $"{admin.FirstName} {admin.MiddleName} {admin.LastName}";

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Generate a password reset token
            var token = await _userManager.GeneratePasswordResetTokenAsync(admin);

            // Reset the administrator's password
            var result = await _userManager.ResetPasswordAsync(admin, token, model.NewPassword);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }

                return View(model);
            }

            TempData["SuccessMessage"] = "Administrator password has been reset successfully.";

            return RedirectToAction(nameof(Details), new { id = admin.Id });
        }


        // POST: Admin/Deactivate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate(string id)
        {
            // Get the logged-in administrator
            var currentAdmin = await _userManager.GetUserAsync(User);

            if (currentAdmin == null || !currentAdmin.IsActive)
            {
                return Forbid();
            }

            // Find the selected administrator
            var admin = await _userManager.FindByIdAsync(id);

            if (admin == null || !await _userManager.IsInRoleAsync(admin, "Admin"))
            {
                return NotFound();
            }

            // Prevent administrators from deactivating their own accounts
            if (currentAdmin.Id == admin.Id)
            {
                TempData["ErrorMessage"] = "You cannot deactivate your own account.";
                return RedirectToAction(nameof(Details), new { id = admin.Id });
            }

            // Check if the administrator is already inactive
            if (!admin.IsActive)
            {
                TempData["ErrorMessage"] = "This administrator is already inactive.";
                return RedirectToAction(nameof(Details), new { id = admin.Id });
            }

            // Prevent deactivation of the last active administrator
            var admins = await _userManager.GetUsersInRoleAsync("Admin");
            int activeAdmins = admins.Count(a => a.IsActive);

            if (activeAdmins <= 1)
            {
                TempData["ErrorMessage"] = "The last active administrator cannot be deactivated.";
                return RedirectToAction(nameof(Details), new { id = admin.Id });
            }

            // Deactivate the account and prevent login
            admin.IsActive = false;
            admin.LockoutEnabled = true;
            admin.LockoutEnd = DateTimeOffset.MaxValue;

            // Invalidate existing authentication sessions
            admin.SecurityStamp = Guid.NewGuid().ToString();

            // Save changes
            var result = await _userManager.UpdateAsync(admin);

            if (!result.Succeeded)
            {
                TempData["ErrorMessage"] = "Unable to deactivate the administrator.";
                return RedirectToAction(nameof(Details), new { id = admin.Id });
            }

            TempData["SuccessMessage"] = "Administrator deactivated successfully.";
            return RedirectToAction(nameof(Details), new { id = admin.Id });
        }

        // POST: Admin/Activate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Activate(string id)
        {
            // Get the logged-in administrator
            var currentAdmin = await _userManager.GetUserAsync(User);

            if (currentAdmin == null || !currentAdmin.IsActive)
            {
                return Forbid();
            }

            // Find the selected administrator
            var admin = await _userManager.FindByIdAsync(id);

            if (admin == null || !await _userManager.IsInRoleAsync(admin, "Admin"))
            {
                return NotFound();
            }

            // Check if the administrator is already active
            if (admin.IsActive)
            {
                TempData["ErrorMessage"] = "This administrator is already active.";
                return RedirectToAction(nameof(Details), new { id = admin.Id });
            }

            // Reactivate the account and restore login access
            admin.IsActive = true;
            admin.LockoutEnabled = true;
            admin.LockoutEnd = null;
            admin.AccessFailedCount = 0;
            admin.SecurityStamp = Guid.NewGuid().ToString();

            // Save changes
            var result = await _userManager.UpdateAsync(admin);

            if (!result.Succeeded)
            {
                TempData["ErrorMessage"] = "Unable to activate the administrator.";
                return RedirectToAction(nameof(Details), new { id = admin.Id });
            }

            TempData["SuccessMessage"] = "Administrator activated successfully.";
            return RedirectToAction(nameof(Details), new { id = admin.Id });
        }

    }
}
