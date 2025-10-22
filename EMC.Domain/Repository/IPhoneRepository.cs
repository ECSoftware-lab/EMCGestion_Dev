using EMC.Domain.Entity;

namespace EMC.Domain.Repository
{
    public interface IPhoneRepository
    {
        Task<Phone> CheckInsertPhone(string phone);
        Task<int> ExistPhoneAsync(string phone);
        Task<Phone?> ExistPhoneAsync(string prefix, string number);

        Task<int> GetPhoneByIdAsync(int id);

    }
}
