using EMC.Domain.Entity;

namespace EMC.Application.Services
{
    public class AuxiliarService : IAuxiliarService
    {
        //private readonly IUnitOfWork _unitOfWork;

        //public AuxiliarService(IUnitOfWork unitOfWork)
        //{
        //    _unitOfWork = unitOfWork;
        //}

        //public async Task<int> CheckInsertEmail(string email)
        //{
        //    return await _unitOfWork.EmailRepository.AddEmailAsync(email);
        //}

        //public async Task<Phone> CheckInsertPhone(string phone)
        //{
        //    return await _unitOfWork.PhoneRepository.AddPhoneAsync(phone);
        //}
        public Task<int> CheckInsertEmail(string email)
        {
            throw new NotImplementedException();
        }

        public Task<Phone> CheckInsertPhone(string phone)
        {
            throw new NotImplementedException();
        }
    }
}
