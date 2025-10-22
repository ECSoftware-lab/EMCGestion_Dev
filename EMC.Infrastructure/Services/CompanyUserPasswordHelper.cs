using EMC.Application.Services;
using EMC.Domain.Entity;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMC.Infrastructure.Services
{
    public class CompanyUserPasswordHelper : ICompanyUserPasswordHelper
    {
        private readonly IPasswordHasher<CompanyUser> _passwordHasher;

        public CompanyUserPasswordHelper(IPasswordHasher<CompanyUser> passwordHasher)
        {
            _passwordHasher = passwordHasher;
        }

        public string HashPassword(CompanyUser user, string plainPassword)
        {
            return _passwordHasher.HashPassword(user, plainPassword);
        }

        public PasswordVerificationResult VerifyHashedPassword(CompanyUser companyUser, string passwordHash, string password)
        {
            throw new NotImplementedException();
        }

        public PasswordVerificationResult VerifyPassword(CompanyUser user, string plainPassword)
        {
            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, plainPassword);

            if (result == PasswordVerificationResult.SuccessRehashNeeded)
            {
                // Rehasheamos con configuración actual
                user.PasswordHash = _passwordHasher.HashPassword(user, plainPassword);
                // Asegurate de guardar el cambio en base de datos donde llames esto
            }

            return result ;
        }
    }

}
