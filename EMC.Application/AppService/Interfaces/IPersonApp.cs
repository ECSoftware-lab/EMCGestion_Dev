using EMC.Application.AppService.Models;
using EMC.Application.Common.Dtos;
using EMC.BuildingBlocks.Application;
using EMC.BuildingBlocks.Context;
using EMC.Domain.Entity;

namespace EMC.Application.AppService.Interfaces
{
    public interface IPersonApp
    {
        Task<CreatePersonResult> CreateAsync(ICompanyExecutionContext context, bool IsCreateByUser, PersonAppModel? dto);
        Task<List<CompanyPersonAttribute>> GetCompanyPersonAttribute(Guid companyId);
        List<ApiError> GetErrors();
        Task<PersonAppModel> GetPersonById(ICompanyExecutionContext context, Guid personId);
        Task<PersonAppModel?> GetPersoNFullById(Guid personId);
        Task<PersonAppModel> GetPersonKindById(Guid personId, int empleado);
        Task<PersonAppModel?> UpdateAsync(ICompanyExecutionContext context, PersonAppModel dto, bool IsModifyByUser);
    }

}
