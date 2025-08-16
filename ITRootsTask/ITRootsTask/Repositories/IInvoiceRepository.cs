using ITRootsTask.Models;

namespace ITRootsTask.Repositories;

public interface IInvoiceRepository
{
    IEnumerable<Invoice> GetInvoicesByUserId(int userId);
    Invoice? GetInvoiceById(int id);
    void AddInvoice(Invoice invoice);
    void UpdateInvoice(Invoice invoice);
    void DeleteInvoice(int id);
}