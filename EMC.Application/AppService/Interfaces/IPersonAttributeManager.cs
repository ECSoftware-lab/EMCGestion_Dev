using EMC.Application.AppService.Models;

namespace EMC.Application.AppService.Interfaces
{
    public interface IPersonAttributeManager
    {
        List<PersonAttributeAppModel> BuildAppModelList();
        string? GetRawValue(string key);
        T? GetValue<T>(string key);
        bool HasDefinition(string key);
        bool SetValue(string key, string value);
        void SyncAttributes(List<PersonAttributeAppModel> incoming);
        void ValidateRequiredAttributes(List<PersonAttributeAppModel> incomingAttributes);
    }
}
 