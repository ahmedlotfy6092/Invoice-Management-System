using ITRootsTask.Models;
using ITRootsTask.Repositories;

namespace ITRootsTask.Services;

public class InvoiceService
{
    private readonly IInvoiceRepository _repo;

    public InvoiceService(IInvoiceRepository repo)
    {
        _repo = repo;
    }

    public IEnumerable<Invoice> GetInvoicesByUserId(int userId) => _repo.GetInvoicesByUserId(userId);

    public Invoice? GetInvoiceById(int id) => _repo.GetInvoiceById(id);

    public void AddInvoice(Invoice invoice) => _repo.AddInvoice(invoice);

    public void UpdateInvoice(Invoice invoice) => _repo.UpdateInvoice(invoice);

    public void DeleteInvoice(int id) => _repo.DeleteInvoice(id);
}