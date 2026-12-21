using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TP2.Models;
using TP2.ViewModels;

namespace TP2.Controllers;

public class CustomerController :Controller{
    private readonly ApplicationDbContext _db;
    private readonly RentalDbContext _Rdb;
    public CustomerController(ApplicationDbContext db, RentalDbContext Rdb)
    {
        _db = db;
        _Rdb = Rdb;

    }
    
    
    public async Task<IActionResult> Index()
    {
        // Method 1: Include (loads ALL columns of both tables)
        var queryInclude = _Rdb.Customers
            .AsNoTracking()
            .Include(c => c.MembershipType)
            .OrderBy(c => c.Name);
        Console.WriteLine("=== SQL with Include ===");
        Console.WriteLine(queryInclude.ToQueryString());

        // Method 2: Select to a ViewModel (loads only useful columns)
        var querySelect = _Rdb.Customers
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CustomerListViewModel
            {
                Name = c.Name,
                Email = c.Email,
                MembershipTypeName = c.MembershipType.Name,
                DiscountRate = c.MembershipType.DiscountRate
            });
        Console.WriteLine("=== SQL with Select ===");
        Console.WriteLine(querySelect.ToQueryString());

        var customers = await querySelect.ToListAsync();
        return View(customers);
    }
    
    
    
    // GET: Customer/Create
    public IActionResult Create()
    {
        LoadMemberships();
        return View();
    }

    // POST: Customer/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Customer c)
    {
        if (!ModelState.IsValid)
        {
            LoadMemberships();
            ViewBag.Errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();
            return View(c);
        }

        _Rdb.Customers.Add(c);
        _Rdb.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    private void LoadMemberships()
    {
        ViewBag.Memberships = _Rdb.MembershipTypes
            .AsNoTracking()
            .Select(m => new SelectListItem { Text = m.Name, Value = m.Id.ToString() })
            .ToList();
    }
}
