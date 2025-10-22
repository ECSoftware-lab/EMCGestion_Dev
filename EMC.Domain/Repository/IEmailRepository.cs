namespace EMC.Domain.Repository
{
    public interface IEmailRepository
    {
        Task<int> CheckInsertEmail(string email);
        Task<int> ExistEmailAsync(string email);
        Task<int> ExistEmailAsync(string name, string Domain);

        Task<int> GetEmailByIdAsync(int id);

    }
}
