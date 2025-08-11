using Microsoft.EntityFrameworkCore;
using TaskBackend.Context;
using TaskBackend.Models;

namespace TaskBackend.Reposatory
{
    public class AdditionalPropertiesRepo : IAdditionalPropertiesRepo
    {
        private readonly EmployeeContext _context;

        public AdditionalPropertiesRepo(EmployeeContext context)
        {
            _context = context;
        }
        public async Task<AdditionalProperties> AddAdditionalPropertyAsync(AdditionalProperties additionalProperties)
        {
            await _context.AddAsync(additionalProperties);
            return additionalProperties;
        }

        public async Task<List<AdditionalProperties>> GetAdditionalPropertiesAsync()
        {
            return await _context.AdditionalProperties.ToListAsync();
        }
        public async Task<List<AdditionalProperties>> GetAdditionalPropertiesForEmpAsync(int EmpPropId)
        {
            return await _context.AdditionalProperties.Where(p => p.Id == EmpPropId).ToListAsync();
        }

        public async Task<AdditionalProperties> IsPropertyExist(string name)
        {
            var AdditionalProp = await _context.AdditionalProperties.FirstOrDefaultAsync(x => x.Name == name);
            if (AdditionalProp != null)
                return AdditionalProp;
            return null;
        }
        public async Task<List<AdditionalProperties>> RequierdProperties()
        {
            return await _context.AdditionalProperties.Where(p => p.IsRequierd).ToListAsync();
        }
        public async Task Save()
        {
            await _context.SaveChangesAsync();
        }
    }
}
