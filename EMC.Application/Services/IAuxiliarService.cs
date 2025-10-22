using EMC.Domain.Entity;

namespace EMC.Application.Services
{
    public interface IAuxiliarService
    {
        Task<int> CheckInsertEmail(string email);
        Task<Phone> CheckInsertPhone(string phone);
    }
}
