using EMC.Domain.Entity;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMC.Application.Services
{
    public interface ICompanyUserPasswordHelper
    {
        string HashPassword(CompanyUser user, string plainPassword);
        PasswordVerificationResult VerifyHashedPassword(CompanyUser companyUser, string passwordHash, string password);
        PasswordVerificationResult VerifyPassword(CompanyUser user, string plainPassword);
    }
}
