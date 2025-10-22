using EMC.Application.AppService.Interfaces;
using EMC.Application.AppService.Models;
using EMC.BuildingBlocks.Static;
using EMC.Domain.Entity;

namespace EMC.Application.AppService.AppBuilders
{
    public class PersonKindsBuilder : IPersonKindsBuilder
    {
        public List<PersonKindsAppModel> Build(ICollection<PersonKinds>? kindsToUse)
        {
            return kindsToUse?.Select(pk => new PersonKindsAppModel
            {
                PersonKindId = pk.Id,
                CompanyPersonTypeId = pk.CompanyPersonTypeId,
                Status = pk.Status,
                PersonTypeId = pk?.CompanyPersonType?.PersonTypeId ?? 0,
                CompanyId = pk?.CompanyPersonType?.CompanyId ?? Guid.Empty,
                Valor = EMCConstants.PersonTypeList.GetValueOrDefault(pk?.CompanyPersonType?.PersonTypeId ?? 1)!,
                PIN = pk?.PIN ?? string.Empty,

            }).ToList() ?? new();
        }
        public List<PersonKindsAppModel> Build(ICollection<PersonKindsAppModel>? kindsToUse)
        {
            return kindsToUse?.Select(pk => new PersonKindsAppModel
            {
                PersonKindId = pk.PersonKindId,
                CompanyPersonTypeId = pk.CompanyPersonTypeId,
                Status = pk.Status,
                PersonTypeId = pk?.PersonTypeId ?? 0,
                CompanyId = pk?.CompanyId ?? Guid.Empty,
                Valor = EMCConstants.PersonTypeList.GetValueOrDefault(pk?.PersonTypeId ?? 1)!,
                PIN = pk?.PIN ?? string.Empty,

            }).ToList() ?? new();
        }
    }
}
