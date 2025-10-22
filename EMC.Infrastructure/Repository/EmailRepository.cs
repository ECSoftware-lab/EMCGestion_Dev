using EMC.BuildingBlocks.Exceptions;
using EMC.Domain.Entity;
using EMC.Domain.Repository;
using EMC.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EMC.Infrastructure.Repository
{
    public class EmailRepository : IEmailRepository
    {
        private readonly EmcDbContext _context;

        public EmailRepository(EmcDbContext context)
        {
            _context = context;
        }
        #region email
        public async Task<int> CheckInsertEmail(string email)
        {
            int id = 0;
            if (string.IsNullOrEmpty(email)) throw new ArgNullException("email");
            string[] parts = email.Split('@');

            string EmailName = parts[0];
            string Domain = parts[1];
            if (string.IsNullOrEmpty(EmailName)) throw new ArgNullException("email name");
            if (string.IsNullOrEmpty(Domain)) throw new ArgNullException("email Domain");

            id = await ExistEmailAsync(EmailName, Domain);
            if (id == 0)
            {
                try
                {
                    var toInsert = new Email { EmailName = EmailName, Domain = Domain };
                    await _context.Emails.AddAsync(toInsert);
                    await _context.SaveChangesAsync();
                    id = toInsert.Id;
                }
                catch (Exception ex)
                {
                    var mensajeError = ex.InnerException?.Message ?? ex.Message;
                    throw new InvalidOperationException($"Error al insertar email: {mensajeError}", ex);
                }

            }
            return id;
        }

        public Task<int> ExistEmailAsync(string email)
        {
            throw new NotImplementedException();
        }

        public async Task<int> ExistEmailAsync(string name, string Domain)
        {
            var email = await _context.Emails.AsNoTracking().FirstOrDefaultAsync(x => x.EmailName.ToUpper() == name.ToUpper()
            && x.Domain.ToUpper() == Domain.ToUpper());
            if (email == null) return 0;

            return email.Id;
        }

        public Task<int> GetEmailByIdAsync(int id)
        {
            throw new NotImplementedException();
        }
        #endregion
    }
}
