
using week1.DTOS.Request.ModuleCreateDtos;
using week1.Entities;

namespace week1.Services.Interfaces
{
    public interface IModuleService
    {
        public Task<string> AddModuleAsync(ModuleCreateDtos moduleDto);
        public Task<List<Module>> GetModules();
        public Task<List<Module>> GetModuleById(int id);
        public Task<List<Module>> PostModule(Module module);

        // update
        // get 
        // getbyid
        // Delete

    }
}