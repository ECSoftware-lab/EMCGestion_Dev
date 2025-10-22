using EMC.Address.Protos;
using EMC.Application.AppService.Interfaces;
using EMC.Application.AppService.Models;
using EMC.Application.AppService.Strategies;
using EMC.Application.Services;
using EMC.BuildingBlocks.Application;
using EMC.BuildingBlocks.Context;
using EMC.BuildingBlocks.Dtos;
using EMC.BuildingBlocks.Exceptions;
using EMC.BuildingBlocks.Interfaces;
using EMC.BuildingBlocks.Repository;
using EMC.BuildingBlocks.Static.Extensions;
using EMC.Domain.Entity;
using EMC.Domain.Repository;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Tucu.Common.StringsUtilities;

namespace EMC.Application.AppService
{
    public class PersonApp : IPersonApp
    {
        private readonly IPersonStrategyResolver _resolver;
        private readonly ILogger<PersonApp> _logger;
        private readonly ITransactionManager _unitOfWork;
        private readonly IEmailRepository _emailRepo;
        private readonly IPhoneRepository _phoneRepo;
        private readonly IPersonAppBuilder _personAppBuilder;
        private readonly IAddressAppBuilder _addressAppBuilder;
        private readonly IAddressClientWrapper _addresExternal;
        private readonly IPersonAttributeManagerFactory _attributeManagerFactory;
        private readonly ICompanyPersonRepository _companyPerson;
        private readonly IPersonRepository _Person;
        private List<ApiError> _errors;
        public PersonApp(IPersonStrategyResolver resolver, ILogger<PersonApp> logger, ITransactionManager unitOfWork
            , IEmailRepository emailRepo, IPersonAppBuilder personAppBuilder, IAddressClientWrapper addresExternal,
            IAddressAppBuilder addressAppBuilder, IPersonAttributeManagerFactory attributeManagerFactory = null,
            ICompanyPersonRepository companyPerson = null, IPersonRepository person = null, IPhoneRepository phoneRepo = null)
        {
            _resolver = resolver;
            _logger = logger;
            _unitOfWork = unitOfWork;
            _emailRepo = emailRepo;
            _personAppBuilder = personAppBuilder;
            _addresExternal = addresExternal;
            _addressAppBuilder = addressAppBuilder;
            _errors = new List<ApiError>();
            _attributeManagerFactory = attributeManagerFactory;
            _companyPerson = companyPerson;
            _Person = person;
            _phoneRepo = phoneRepo;
        }
        public List<ApiError> GetErrors()
        {
            return _errors;
        }
        private async Task<List<CompanyPersonAttributeValue>> BuildPersonAttributeValuesAsync(
    Guid companyId,
    List<PersonAttributeAppModel> attributes)
        {
            var definitions = await _companyPerson.GetPersonAttributeByCompanyIdAsync(companyId); // ← List<CompanyPersonAttribute>
            if(definitions is null || definitions.Count<=0)
                throw new BadRequestUserException($"No se encontraron atributos para esta epresa");

            var result = new List<CompanyPersonAttributeValue>();

            foreach (var definition in definitions)
            {
                var match = attributes.FirstOrDefault(a => a.Key == definition.Key);

                if (match == null || string.IsNullOrWhiteSpace(match.Value))
                {
                    if (definition.IsRequired)
                        throw new BadRequestUserException($"El campo '{definition.Label}' es obligatorio.");

                    continue;
                }

                result.Add(new CompanyPersonAttributeValue
                {
                    AttributeDefinitionId = definition.Id,
                    Value = match.Value
                });
            }

            return result;
        }

        public async Task<CreatePersonResult> CreateAsync(ICompanyExecutionContext context, bool IsCreateByUser, PersonAppModel? appModel)
        {
            if (appModel == null || appModel.CompanyId == Guid.Empty)
            {
                ApiError.AddError(_errors, ErrorCodes.Codes.UncreatedResource, "No definio persona");
               return new CreatePersonResult();
            }
            appModel?.Emails?.ForEach(e => e.Email = e.Email?.Trim()?.ToLowerInvariant());
            var email = appModel?.Emails?.FirstOrDefault(r => r.IsRegister);
            if (email is null || string.IsNullOrWhiteSpace(email.Email))
            {
                ApiError.AddError(_errors, ErrorCodes.Codes.UncreatedResource, "No definio email de registro");
                return new CreatePersonResult();
            }
            var phone = appModel?.Phones?.FirstOrDefault(r => r.IsRegister);

            Console.WriteLine($"UserApp Instance: {context.GetHashCode()}");//TODO eliminar



            AddressAppModel? addressDto = null;
            CompanyPersonAddress? personAddress = null;
            if (appModel?.Address != null && appModel.Address.Count > 0)
            {
                addressDto = appModel.Address.FirstOrDefault();
                if (addressDto == null)
                    throw new BadRequestUserException("No se pudo mapear la direccion.");
                addressDto.AddressId = Guid.NewGuid().ToString();
            }
             

            var personCompany = await _companyPerson.GetByDniAsync(context.CompanyId, appModel.Document, disableTracking: true);
            if (IsCreateByUser)
            {
                //TODO quien miente ya existe el dni pero este es el real , ya existe el dni pero este no es el real 
            }
            if (personCompany != null)
            {
                ApiError.AddError(_errors, ErrorCodes.Codes.UncreatedResource, "Ya existe el DNI para la empresa");
                throw new BadRequestException("Registro de usuario", _errors);
            }
            var person = await _Person.ExistOrCreate(appModel.Document);


            personCompany = new CompanyPerson
            {
                CompanyId = context.CompanyId,
                PersonId = person.Id,
                CreateDate = DateTime.Now,
                CreateBy = IsCreateByUser ? 0 : appModel.CreateBy

            };

            personCompany.PersonAttributes= await BuildPersonAttributeValuesAsync(context.CompanyId, appModel.Attributes);




            var phones = appModel.Phones?
               .Where(p => !string.IsNullOrWhiteSpace(p.Phone))
               .Select(p => p.Phone)
               .ToList();

           var contextDb= await _unitOfWork.BeginTransactionAsync();

            try
            {
                _ = await _companyPerson.AddAsync(contextDb,personCompany);
            }
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("idx_person_identifier_idcompany") == true)
            {
                await _unitOfWork.RollbackTransactionAsync(contextDb);
                throw new BadRequestUserException("Ya existe una persona con este documento en la empresa.");
            }




            #region emailperson
            var idEmail = await _emailRepo.CheckInsertEmail(email.Email);
            var listPersonEmail = await _companyPerson.GetEmailByEmailId(
                idEmail, Favorite: null,
                IsValid: null,
                IsRegister: IsCreateByUser ? IsCreateByUser : null);

            if (listPersonEmail.Any(x => x.CompanyPersonId != personCompany.Id
            && x.CompanyPerson.CompanyId == context.CompanyId))
            {
                await _unitOfWork.RollbackTransactionAsync(contextDb);
                throw new BadRequestUserException(IsCreateByUser
                    ? "Este correo ya está registrado como email principal por otra persona."
                    : "Este correo ya está asociado a otra persona.");
            }
            else
            {
                var personEmail = new CompanyPersonEmail
                {
                    EmailId = idEmail,
                    CompanyPersonId = personCompany.Id,
                    IsRegister = IsCreateByUser,
                    IsValid = false,
                    Favorite = true
                };
                await _companyPerson.AddEmailAsync(personEmail,contextDb);
            }
          
            try
            {
                await _unitOfWork.SaveChangesAsync(contextDb);
                await _unitOfWork.CommitTransactionAsync(contextDb);
            }
            catch (Exception ex)
            {

                throw;
            }
            #endregion

            var strategy = _resolver.ResolveCreateKindPerson(context);
            personCompany.Kinds = await strategy.BuildPersonKindsAsync(context, personCompany.Id);
            var personKindsToAdd = personCompany.Kinds.ToList();
            if (personKindsToAdd is null || personKindsToAdd.Count <= 0)
            {
                await _unitOfWork.RollbackTransactionAsync(contextDb);
                ApiError.AddError(_errors, ErrorCodes.Codes.FieldNull, $"No se encontraron tipos para la empresa {context.CompanyId}");

                throw new BadRequestException(_logger, "Create user ", _errors, 5);
            }



            await _Person.AddPersonKindsRangeAsync(personKindsToAdd);

            if (addressDto != null)
            {
                CompanyPersonAddress personAddressToAdd = new CompanyPersonAddress
                {
                    CompanyPersonId = personCompany.Id,
                    CreateBy = person.CreateBy,
                    CreateDate = DateTime.Now,
                    AddressId = addressDto.AddressId.IsValidGuid() ? addressDto.AddressId.ToGuidOrDefault() : throw new BadRequestUserException("No se pudo mapear el Id de Dirreccion"),
                    IsRegister = true,
                    Favorite = true,
                };
                personAddress = await _Person.AddAsyncAddressCustom(personAddressToAdd);
            }

            AddressAppModel? addressApp = null;
            if (appModel?.Address != null && appModel.Address.Count > 0)
            {
                var address = new Address.Protos.CreateAddressRequest
                {
                    AddressId = addressDto?.AddressId,
                    City = addressDto?.CityId ?? 0,
                    Floor = addressDto?.Floor ?? string.Empty,
                    FloorLetter = addressDto?.FloorLetter ?? string.Empty,
                    Street = addressDto?.Street ?? string.Empty,
                    StreetNumber = addressDto?.StreetNumber ?? string.Empty,
                    Zipcode = addressDto?.ZipCode ?? string.Empty,
                    Complement = addressDto?.Complement ?? string.Empty
                };
                try
                {
                    var addressRespons = await _addresExternal.CreateAddressAsync(address);
                    if (addressRespons != null)
                    {
                        if (addressDto.AddressId != addressRespons.AddressIdReal)
                        {
                            personAddress.ModifieDate = DateTime.Now;
                            personAddress.ModifieBy = person.CreateBy;
                            personAddress.AddressId = addressRespons.AddressIdReal.ToGuidOrDefault();
                            bool respons = await _Person.UpdatePersonAddressAsync(personAddress);
                        }
                        //var cons = new Address.Protos.AddressByIdRequest { Id = addressRespons.AddressIdReal };
                        //var responsAddress = await _addresExternal.GetAddressById(cons);
                        // addressApp = await _addressAppBuilder.Build(responsAddress, true, true);
                    }
                }
                catch (Exception ex)
                {
                     _logger.LogError(ex, "Error al crear la dirección en el servicio externo.");
                }
            
            }
            if (phone is not null)
            {
                var ExistPhone = await _phoneRepo.CheckInsertPhone(phone.Phone);
                var listPersonPhone = await _companyPerson
                    .GetPhoneByPhoneId(
                    ExistPhone.Id, Favorite: null,
                    IsValid: null,
                    IsRegister: true);

                if (!listPersonPhone.Any(x => x.PhoneId == ExistPhone.Id) || listPersonPhone is null || listPersonPhone.Count <= 0)
                {
                    var personPhone = new CompanyPersonPhone
                    {
                        PhoneId = ExistPhone.Id,
                        CompanyPersonId = personCompany.Id,
                        IsRegister = true,
                        IsValid = false,
                        Favorite = false,
                        Type = phone.Type
                    };
                    await _companyPerson.AddPersonPhoneAsync(personPhone);
                }
            }
            var toReturn = new CreatePersonResult
            {
                CompanyPersonId = personCompany.Id,
            };
            foreach (var item in personKindsToAdd.Where(x => x != null).ToList())
            {
                toReturn.PersonTypeId.Add(item.CompanyPersonType.PersonTypeId);

            }

            return toReturn;
        }
        public async Task<PersonAppModel?> GetPersoNFullById(Guid personId)
        {
            var person = await _companyPerson.GetByIdAsync(personId, true);
            if (person == null)
                return null;

            var atribut = await _companyPerson.GetAtributs(personId, null, null);
            if (atribut != null)
                person.PersonAttributes ??= atribut;

            var emails = await _companyPerson.GetEmailByPersonId(personId, Favorite: null, IsValid: null, IsRegister: null, status: true);
            if (emails != null)
                person.PersonEmails ??= emails;

            var kinds = await _companyPerson.GetPersonKindsByPersonId(personId, status: true);
            if (kinds != null)
                person.Kinds ??= kinds;

            var personApp = await _personAppBuilder.Build(person);


            return personApp;
        }
        public async Task<PersonAppModel> GetPersonById(ICompanyExecutionContext context, Guid personId)
        {
            var person = await _Person.GetByIdAsync(personId, true);

            if (person == null)
                throw new NotFoundException("Persona no encontrada para esta empresa.");
            if (person.CompanyId != context.CompanyId)
                throw new NotFoundException("Empresa distintas");


            return await _personAppBuilder.Build(person);
        }

        public async Task<PersonAppModel> GetPersonKindById(Guid personId, int type)
        {
            var person = await _companyPerson.GetPersonKindById(personId);
            return await _personAppBuilder.Build(person);

        }

        public async Task<PersonAppModel?> UpdateAsync(ICompanyExecutionContext context, PersonAppModel dto, bool IsModifyByUser)
        {


            //var strategy = _resolver.Resolve(context);
            //person.PersonKinds = await strategy.BuildPersonKindsAsync(context, person.Id);
            if (dto.PersonId == Guid.Empty)
                ApiError.AddError(_errors, ErrorCodes.Codes.FieldNotValid, $"N° de Persona Fuera de Rango ");



            await UpdatePerson(context, dto, IsModifyByUser);
            await UpdatePersonAddress(context, dto, IsModifyByUser);
            await UpdatePersonTelefone(context, dto, IsModifyByUser);
            await UpdatePersonEmails(context, dto, IsModifyByUser);
            if (!IsModifyByUser)
            {
                await UpdatePersonKinds(context, dto);
            }

            var toReturn = await GetPersoNFullById(dto.PersonId);
            return toReturn;

        }

        private async Task UpdatePersonKinds(ICompanyExecutionContext context, PersonAppModel dto)
        {
            throw new NotImplementedException();
        }

        private async Task UpdatePersonEmails(ICompanyExecutionContext context, PersonAppModel personNew, bool isModifyByUser)
        {
            List<int> idEmails = new List<int>();

            foreach (var email in personNew.Emails)
            {
                var idEmail = await _emailRepo.CheckInsertEmail(email.Email);
                var listPersonEmail = await _Person
                .GetEmailByEmailId(
                idEmail, Favorite: null,
                IsValid: null,
                IsRegister: null);
                if (listPersonEmail != null)
                {
                    if (listPersonEmail.Any(x => x.CompanyPersonId != personNew.PersonId))
                    {
                        throw new BadRequestUserException("Este correo ya está asociado a otra persona.");
                    }
                }
                idEmails.Add(idEmail);
            }

            var currentPersonEmails = await _Person
                .GetEmailByPersonId(
                personNew.PersonId, Favorite: null,
                IsValid: null,
                IsRegister: null, status: null);

            var currentIds = currentPersonEmails.Select(x => x.EmailId).ToHashSet();

            var toReactivate = currentPersonEmails
                .Where(p => !p.Status && idEmails.Contains(p.EmailId))
                .ToList();
            foreach (var item in toReactivate)
            {
                item.Status = true;
            }
            var toDeactivate = currentPersonEmails
                .Where(p => !p.IsValid && p.Status == true && !idEmails.Contains(p.EmailId))
                .ToList();
            foreach (var item in toDeactivate)
            {
                item.Status = false;
            }

            var toAdd = idEmails
                .Where(id => !currentIds.Contains(id))
                .Select(id => new CompanyPersonEmail
                {
                    CompanyPersonId = personNew.PersonId,
                    EmailId = id,
                    IsValid = false,
                    Favorite = false,
                    Status = true,
                    IsRegister = false
                }).ToList();

            if (toReactivate.Any() || toDeactivate.Any())
                await _Person.UpdatePersonEmailRange(toReactivate.Concat(toDeactivate).ToList());

            if (toAdd.Any())
            {
                foreach (var item in toAdd.ToList())
                {
                    await _Person.AddPersonEmailAsync(item);
                }
            }



        }

        private async Task UpdatePersonTelefone(ICompanyExecutionContext context, PersonAppModel personNew, bool isModifyByUser)
        {
            //TODO SOLUCIONAR FAVORITOS 
            var strategy = _resolver.ResolveCreateKindPerson(context);
            var toUpdate = await strategy.UpdatePersonAddressEmty(context);
            if (!toUpdate && (personNew.Phones == null || personNew.Phones.Count() <= 0))
            {
                return;
            }
            var currentPhones = await _Person
             .GetPhoneByPersonId(
             personNew.PersonId, Favorite: null,
             IsValid: null,
             IsRegister: null, status: null);

            List<int> PhoneIdList = new List<int>();
            foreach (var phone in personNew.Phones)
            {
                var idPhone = await _phoneRepo.CheckInsertPhone(phone.Phone);
                PhoneIdList.Add(idPhone.Id);
            }

            var currentPhoneIds = currentPhones.Select(p => p.PhoneId).ToHashSet();

            var toReactivate = currentPhones
       .Where(p => !p.Status && PhoneIdList.Contains(p.PhoneId))
       .ToList();
            foreach (var p in toReactivate)
                p.Status = true;

            var toDeactivate = currentPhones
       .Where(p => p.Status && !PhoneIdList.Contains(p.PhoneId))
       .ToList();
            foreach (var p in toDeactivate)
                p.Status = false;

            var toAdd = PhoneIdList
       .Where(id => !currentPhoneIds.Contains(id))
       .Select(id => new CompanyPersonPhone
       {
           CompanyPersonId = personNew.PersonId,
           PhoneId = id,
           IsValid = false,
           Favorite = false,
           Status = true
       }).ToList();

            // 6. Actualizar en base de datos
            var toUpdateList = toReactivate.Concat(toDeactivate).ToList();

            if (toUpdateList.Any())
                await _Person.UpdatePersonPhoneRangeAsync(toUpdateList);

            if (toAdd.Any())
                await _Person.AddPersonPhoneRangeAsync(toAdd);

        }

        private async Task UpdatePersonAddress(ICompanyExecutionContext context, PersonAppModel personNew, bool isModifyByUser)
        {
            //TODO SOLUCIONAR FAVORITOS EN ADRRESS
            Address.Protos.CreateListAddressRequest listAddress = new CreateListAddressRequest();
            List<string> addressesReal = new List<string>();

            if (personNew?.Address != null && personNew.Address.Count > 0)
            {
                foreach (var item in personNew?.Address)
                {
                    var address = new Address.Protos.CreateAddressRequest
                    {
                        AddressId = item?.AddressId,
                        City = item?.CityId ?? 0,
                        Floor = item?.Floor ?? string.Empty,
                        FloorLetter = item?.FloorLetter ?? string.Empty,
                        Street = item?.Street ?? string.Empty,
                        StreetNumber = item?.StreetNumber ?? string.Empty,
                        Zipcode = item?.ZipCode ?? string.Empty,
                        Complement = item?.Complement ?? string.Empty
                    };
                    listAddress.Addresses.Add(address);
                }
                var addressRespons = await _addresExternal.CreateListAddressAsync(listAddress);
                foreach (var item in addressRespons.Results.ToList())
                {
                    if (item != null && item.Success)
                        addressesReal.Add(item.Response.AddressIdReal);
                }
                if (addressesReal.Count <= 0)
                {
                    return;
                }
            }

            var strategy = _resolver.ResolveCreateKindPerson(context);
            var toUpdate = await strategy.UpdatePersonAddressEmty(context);
            if (!toUpdate && addressesReal.Count() <= 0)
            {
                return;
            }

            List<CompanyPersonAddress> personAddress = await _Person.GetPersonAddress(personNew.PersonId);

            if (toUpdate && addressesReal.Count() <= 0)
            {
                if (personAddress == null || !personAddress.Any())
                    return;
                personAddress.ForEach(x =>
                    {
                        x.Status = false;
                        x.IsRegister = true;
                        x.ModifieBy = isModifyByUser ? 1 : 1;
                        x.ModifieDate = DateTime.Now;
                    });
                await _Person.UpdatePersonAddressRangue(personAddress);
                return;
            }
            // Convertir a GUIDs
            var realGuids = addressesReal
                .Where(x => x.IsValidGuid())
                .Select(Guid.Parse)
                .ToList();



            var toMarkDeleted = personAddress
                           .Where(p => !realGuids.Contains(p.AddressId) && !p.Status)
                           .ToList();

            foreach (var p in toMarkDeleted)
            {
                p.Status = true;
                p.Favorite = false;
            }
            var toRestore = personAddress
          .Where(p => p.Status && realGuids.Contains(p.AddressId))
          .ToList();

            foreach (var p in toRestore)
            {
                p.Status = false;
            }

            //que susede aqui si no existia ningun personAddress previo y tengo que insertar dos los realGuids osea son todos nuevos 
            var currentGuids = personAddress.Select(x => x.AddressId).ToHashSet();
            var newOnes = realGuids
                .Where(g => !currentGuids.Contains(g))
                .Select(g => new CompanyPersonAddress
                {
                    CompanyPersonId = personNew.PersonId,
                    AddressId = g,
                    Status = false,
                    Favorite = false
                })
                .ToList();

            // Persistencia
            if (toMarkDeleted.Any())
                await _Person.UpdatePersonAddressRangue(toMarkDeleted);
            if (toRestore.Any())
                await _Person.UpdatePersonAddressRangue(toRestore);

            if (newOnes.Any())
                await _Person.AddPersonAddressRangue(newOnes);


        }

        private async Task UpdatePerson(ICompanyExecutionContext context, PersonAppModel model, bool isModifyByUser)
        {
            var personOld = await _Person.GetByIdAsync(model.PersonId, false);
            if (personOld == null)
                throw new NotFoundException("Persona no encontrada");

            if (personOld.CompanyId != model.CompanyId)
                throw new BadRequestUserException("No coincide la empresa de la persona");

            // 1. Crear el manager desde el factory
            var manager = await _attributeManagerFactory.CreateAsync(personOld);

            // 2. Validar requeridos
            manager.ValidateRequiredAttributes(model.Attributes);

            // 3. Sincronizar todos los atributos (agrega, actualiza, elimina)
            manager.SyncAttributes(model.Attributes);

            // 4. Actualizar campos base
            personOld.ModifieDate = DateTime.Now;
            personOld.ModifieBy = isModifyByUser ? 1 : model.CreateBy;
            // personOld.Person.DNI = model.Document;

            // 5. Guardar cambios
            await _Person.UpdateAsync(personOld);

        }

        public async Task<List<CompanyPersonAttribute>> GetCompanyPersonAttribute(Guid companyId)
        {
            return await _Person.GetCompanyPersonAttribute(companyId);
        }
    }
}
