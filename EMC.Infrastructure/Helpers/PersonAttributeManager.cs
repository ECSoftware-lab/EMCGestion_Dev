using EMC.Application.AppService.Interfaces;
using EMC.Application.AppService.Models;
using EMC.BuildingBlocks.Exceptions;
using EMC.Domain.Entity;

namespace EMC.Infrastructure.Helpers
{
    public class PersonAttributeManager : IPersonAttributeManager
    {
        private readonly CompanyPerson _companyPerson;
        private readonly Dictionary<string, CompanyPersonAttribute> _definitions;

        public PersonAttributeManager(CompanyPerson companyPerson, IEnumerable<CompanyPersonAttribute> definitions)
        {
            _companyPerson = companyPerson;            
            _definitions = definitions.ToDictionary(d => d.Key.ToLowerInvariant(), d => d);
        }

        public bool HasDefinition(string key) => _definitions.ContainsKey(key.ToLowerInvariant());

        public string? GetRawValue(string key)
        {
            if (!_definitions.TryGetValue(key.ToLowerInvariant(), out var def)) return null;

            return _companyPerson.PersonAttributes?
                .FirstOrDefault(a => a.AttributeDefinitionId == def.Id)?.Value;
        }

        public T? GetValue<T>(string key)
        {
            var raw = GetRawValue(key);
            if (string.IsNullOrWhiteSpace(raw)) return default;

            try
            {
                return (T)Convert.ChangeType(raw, typeof(T));
            }
            catch
            {
                return default;
            }
        }
        public void SyncAttributes(List<PersonAttributeAppModel> incoming)
        {
            /**¿Qué hace este método?
Elimina atributos antiguos que ya no están en el nuevo listado (incoming).

Agrega o actualiza cada atributo nuevo, validando si existe en las definiciones de la empresa.

Valida que los atributos obligatorios (IsRequired) estén presentes y tengan valor.*/
            var incomingKeys = incoming
                .Select(a => a.Key.ToLowerInvariant())
                .ToHashSet();

            // 1. Eliminar atributos existentes que no están en la nueva lista
            var toRemove = _companyPerson.PersonAttributes
                .Where(pa =>
                    !_definitions.ContainsKey(pa.AttributeDefinition.Key.ToLowerInvariant()) ||
                    !incomingKeys.Contains(pa.AttributeDefinition.Key.ToLowerInvariant()))
                .ToList();

            foreach (var old in toRemove)
                _companyPerson.PersonAttributes.Remove(old);

            // 2. Agregar o actualizar los atributos enviados
            foreach (var attr in incoming)
            {
                if (!_definitions.TryGetValue(attr.Key.ToLowerInvariant(), out var def))
                    throw new BadRequestUserException($"El atributo '{attr.Key}' no está definido para la empresa.");

                if (string.IsNullOrWhiteSpace(attr.Value) && def.IsRequired)
                    throw new BadRequestUserException($"El atributo obligatorio '{def.Label}' no puede estar vacío.");

                SetValue(attr.Key, attr.Value);
            }

            // 3. Verificar que todos los requeridos estén presentes
            foreach (var def in _definitions.Values.Where(d => d.IsRequired))
            {
                var exists = _companyPerson.PersonAttributes
                    .Any(pa => pa.AttributeDefinitionId == def.Id && !string.IsNullOrWhiteSpace(pa.Value));

                if (!exists)
                    throw new BadRequestUserException($"El atributo obligatorio '{def.Label}' no está presente.");
            }
        }

        public bool SetValue(string key, string value)
        {
            key = key.ToLowerInvariant();

            if (!_definitions.TryGetValue(key, out var def))
                throw new BadRequestUserException($"El atributo '{key}' no está definido para esta empresa.");

            var existing = _companyPerson.PersonAttributes
                .FirstOrDefault(a => a.AttributeDefinitionId == def.Id);

            if (existing != null)
            {
                if (!string.Equals(existing.Value, value, StringComparison.Ordinal))
                {
                    existing.Value = value;
                    return true;
                }
            }
            else
            {
                _companyPerson.PersonAttributes.Add(new CompanyPersonAttributeValue
                {
                    AttributeDefinitionId = def.Id,
                    CompanyPersonId = _companyPerson.Id,
                    Value = value
                });
                return true;
            }

            return false;
        }

        public List<PersonAttributeAppModel> BuildAppModelList()
        {
            return _companyPerson.PersonAttributes?
                .Select(p => new PersonAttributeAppModel
                {
                    Key = _definitions.FirstOrDefault(x => x.Value.Id == p.AttributeDefinitionId).Value?.Key ?? "",
                    Label = p.AttributeDefinition.Label,
                    Type = p.AttributeDefinition.Type,
                    Value = p.Value,
                    AttributeDefinitionId = p.Id
                }).ToList() ?? new();
        }

        public void ValidateRequiredAttributes(List<PersonAttributeAppModel> incomingAttributes)
        {
            foreach (var def in _definitions.Values)
            {
                if (def.IsRequired)
                {
                    var match = incomingAttributes
                        .FirstOrDefault(a => string.Equals(a.Key, def.Key, StringComparison.OrdinalIgnoreCase));

                    if (match == null || string.IsNullOrWhiteSpace(match.Value))
                        throw new BadRequestUserException($"El campo obligatorio '{def.Label}' no fue provisto.");
                }
            }
        }

    }
}
