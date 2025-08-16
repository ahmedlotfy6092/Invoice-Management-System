using ITRootsTask.Models;
using Microsoft.EntityFrameworkCore;

namespace ITRootsTask.Repositories;

public class InvoiceRepository : IInvoiceRepository
{
    private readonly ITRootsDBContext _context;

    public InvoiceRepository(ITRootsDBContext context)
    {
        _context = context;
    }

    public IEnumerable<Invoice> GetInvoicesByUserId(int userId)
    {
        return _context.Invoices
            .Include(i => i.InvoiceItems)
            .Where(i => i.UserId == userId)
            .OrderByDescending(i => i.InvoiceDate)
            .ToList();
    }

    public Invoice? GetInvoiceById(int id)
    {
        return _context.Invoices
            .Include(i => i.InvoiceItems)
            .FirstOrDefault(i => i.Id == id);
    }

    public void AddInvoice(Invoice invoice)
    {
        _context.Invoices.Add(invoice);
        _context.SaveChanges();
    }

    public void UpdateInvoice(Invoice invoice)
    {
        _context.Invoices.Update(invoice);
        _context.SaveChanges();
    }

    public void DeleteInvoice(int id)
    {
        var invoice = _context.Invoices.Include(i => i.InvoiceItems).FirstOrDefault(i => i.Id == id);
        if (invoice != null)
        {
            _context.Invoices.Remove(invoice);
            _context.SaveChanges();
        }
    }
}