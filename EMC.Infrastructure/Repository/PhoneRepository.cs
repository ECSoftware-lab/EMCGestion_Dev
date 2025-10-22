using EMC.BuildingBlocks.Exceptions;
using EMC.Domain.Entity;
using EMC.Domain.Repository;
using EMC.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EMC.Infrastructure.Repository
{
    public class PhoneRepository : IPhoneRepository
    {
        private readonly EmcDbContext _context;

        public PhoneRepository(EmcDbContext context)
        {
            _context = context;
        }
        #region email

        public async Task<Phone> CheckInsertPhone(string phone)
        {
            //TODO hacer con api error asi el mensaje sube y no se lanza la excepcion
            if (string.IsNullOrWhiteSpace(phone))
                throw new ArgumentNullException(nameof(phone), "El número de teléfono no puede estar vacío.");
             
            string[] parts = phone.Split('-');
            if (parts.Length != 2)
                throw new ArgumentException("Formato inválido. El número debe contener un guion (-) separando prefijo y número.", nameof(phone));

            string prefix = parts[0].Trim();
            string number = parts[1].Trim();

            if (string.IsNullOrWhiteSpace(prefix))
                throw new ArgumentException("El prefijo del teléfono no puede estar vacío.", nameof(prefix));

            if (string.IsNullOrWhiteSpace(number))
                throw new ArgumentException("El número de teléfono no puede estar vacío.", nameof(number));

            var existingPhone = await ExistPhoneAsync(prefix, number);
            if (existingPhone != null)
                return existingPhone;

            var newPhone = new Phone { Prefix = prefix, Number = number };
            await _context.Phones.AddAsync(newPhone);
            await _context.SaveChangesAsync();

            return newPhone;
        }

        public Task<int> ExistPhoneAsync(string phone)
        {
            throw new NotImplementedException();
        }

        public async Task<Phone?> ExistPhoneAsync(string prefix, string number)
        {
            var phone = await _context.Phones.AsNoTracking().FirstOrDefaultAsync(x => x.Prefix.ToUpper() == prefix.ToUpper()
            && x.Number.ToUpper() == number.ToUpper());
            if (phone == null)
                return null;

            return phone;
        }

        public Task<int> GetPhoneByIdAsync(int id)
        {
            throw new NotImplementedException();
        }
        #endregion
    }
}
