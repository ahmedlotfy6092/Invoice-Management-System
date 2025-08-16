using ITRootsTask.Models;
using ITRootsTask.Repositories;
using ITRootsTask.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ITRootsTask.Controllers;

[Authorize] //(Policy = "VerifiedUser")
public class InvoicesController : Controller
{
    private readonly InvoiceService _invoiceService;
    private readonly IUserRepository _userRepo;

    public InvoicesController(InvoiceService invoiceService, IUserRepository userRepo)
    {
        _invoiceService = invoiceService;
        _userRepo = userRepo;
    }

    public IActionResult Index()
    {
        var username = User.Identity?.Name;
        if (string.IsNullOrEmpty(username))
            return Unauthorized();

        var user = _userRepo.GetUserByUsername(username);
        if (user == null) return Unauthorized();

        var invoices = _invoiceService.GetInvoicesByUserId(user.Id);
        return View(invoices);
    }

    public IActionResult Create()
    {
        return View(new Invoice { InvoiceItems = new List<InvoiceItem> { new InvoiceItem() } });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Invoice invoice)
    {
        var username = User.Identity?.Name;
        var user = _userRepo.GetUserByUsername(username);
        if (user == null) return Unauthorized();

        if (!ModelState.IsValid)
            return View(invoice);

        invoice.InvoiceDate = DateTime.Now;
        invoice.TotalAmount = invoice.InvoiceItems.Sum(i => (i.Quantity ?? 0) * (i.UnitPrice ?? 0));
        invoice.UserId = user.Id;

        _invoiceService.AddInvoice(invoice);
        return RedirectToAction("Index");
    }

    public IActionResult Edit(int id)
    {
        var invoice = _invoiceService.GetInvoiceById(id);
        if (invoice == null) return NotFound();
        return View(invoice);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, Invoice invoice)
    {
        if (!ModelState.IsValid)
            return View(invoice);

        var existingInvoice = _invoiceService.GetInvoiceById(id);
        if (existingInvoice == null) return NotFound();

        // Update properties of the tracked entity
        existingInvoice.InvoiceDate = invoice.InvoiceDate;
        existingInvoice.TotalAmount = invoice.InvoiceItems.Sum(i => (i.Quantity ?? 0) * (i.UnitPrice ?? 0));
        existingInvoice.InvoiceItems.Clear();
        foreach (var item in invoice.InvoiceItems)
        {
            existingInvoice.InvoiceItems.Add(new InvoiceItem
            {
                ProductName = item.ProductName,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice
            });
        }

        _invoiceService.UpdateInvoice(existingInvoice);
        return RedirectToAction("Index");
    }

    public IActionResult Delete(int id)
    {
        var invoice = _invoiceService.GetInvoiceById(id);
        if (invoice == null) return NotFound();
        return View(invoice);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        _invoiceService.DeleteInvoice(id);
        return RedirectToAction("Index");
    }
}