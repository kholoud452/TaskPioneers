using TaskBackend.Models;

namespace TaskBackend.Reposatory
{
    public interface IAdditionalPropertiesRepo
    {
        public Task<AdditionalProperties> AddAdditionalPropertyAsync(AdditionalProperties additionalProperties);
        public Task<AdditionalProperties> IsPropertyExist(string name);
        public Task<List<AdditionalProperties>> RequierdProperties();
        public Task<List<AdditionalProperties>> GetAdditionalPropertiesAsync();
        public Task<List<AdditionalProperties>> GetAdditionalPropertiesForEmpAsync(int EmpPropId);
        public Task Save();
    }
}
