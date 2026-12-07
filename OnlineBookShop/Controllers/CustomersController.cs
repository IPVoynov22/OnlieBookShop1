using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineBookShop.Models;
using OnlineBookShop.Services;

namespace OnlineBookShop.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CustomersController : Controller
    {
        private readonly ICustomerService _customerService;

        public CustomersController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _customerService.GetAllAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var customer = await _customerService.GetByIdAsync(id.Value);
            if (customer == null) return NotFound();

            return View(customer);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FirstName,LastName,Email,Phone,NewPassword,Role")] Customer customer)
        {
            if (string.IsNullOrWhiteSpace(customer.NewPassword))
            {
                ModelState.AddModelError(nameof(Customer.NewPassword), "Password is required.");
            }

            if (!ModelState.IsValid) return View(customer);

            bool created = await _customerService.CreateAsync(customer, customer.NewPassword!);
            if (!created)
            {
                ModelState.AddModelError(nameof(Customer.Email), "A user with this email already exists.");
                return View(customer);
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var customer = await _customerService.GetByIdAsync(id.Value);
            if (customer == null) return NotFound();

            return View(customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CustomerId,FirstName,LastName,Email,Phone,NewPassword,Role")] Customer customer)
        {
            if (id != customer.CustomerId) return NotFound();

            if (!ModelState.IsValid) return View(customer);

            if (!await _customerService.ExistsAsync(id)) return NotFound();

            bool updated = await _customerService.UpdateAsync(customer, customer.NewPassword);
            if (!updated)
            {
                ModelState.AddModelError(nameof(Customer.Email), "A user with this email already exists.");
                return View(customer);
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var customer = await _customerService.GetByIdAsync(id.Value);
            if (customer == null) return NotFound();

            return View(customer);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            bool deleted = await _customerService.DeleteAsync(id);
            if (!deleted)
            {
                TempData["Error"] = "The customer cannot be deleted (not found or has existing orders).";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
