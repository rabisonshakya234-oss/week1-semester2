using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using week1.Controllers;
using week1.Data.DB;
using week1.DTOS.Request.ModuleCreateDtos;
using week1.DTOS.Response;
using week1.Entities;
using week1.Services.Interfaces;

namespace week1.Services.Implementations
{
    public class ModuleService : IModuleService
    {
        private readonly AppDBContext dbContext;
        public ModuleService(AppDBContext context)
        {
            dbContext = context;
        }
        public Task<string> AddModuleAsync(ModuleCreateDtos moduleDto)
        {
            Module module = new Module
            {
                Title = moduleDto.Title,
                Credits = moduleDto.Credit,
                CourseId = moduleDto.CourseId
            };
            dbContext.Modules.Add(module);
            return Task.FromResult("Module added successfully");


        }
        public async Task<List<Module>> GetModules()
        {
            return await dbContext.Modules
                .Include(m => m.Course)
                .ToListAsync();
        }


        public async Task<List<Module>> GetModuleById(int id)
        {
            var module = await dbContext.Modules
                .Include(m => m.Course)
                .Where(m => m.Id == id)
                .ToListAsync();
                
            return module;
        }

        // POST: api/Modules

        public async Task<List<Module>> PostModule(Module module)
        {
            dbContext.Modules.Add(module);
            await dbContext.SaveChangesAsync();
            return await dbContext.Modules
                .Include(m => m.Course)
                .ToListAsync();
        }

        // PUT: api/Modules/5

        public async Task<ApiResponse<string>> PutModule(int id, Module module)
        {
            if (id != module.Id)
            {
                return new ApiResponse<string>
                {
                    Success = false,
                    Message = "Bad Request",
                    Errors = new List<string> { "Module ID mismatch" }
                };
            }

            dbContext.Entry(module).State = EntityState.Modified;
            
            try
            {
                await dbContext.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ModuleExists(id))
                {
                    return new ApiResponse<string>
                    {
                        Success = false,
                        Message = "Not Found",
                        Errors = new List<string> { "Module not found" }
                    };
                }
                else
                {
                    throw;
                }
            }

            return new ApiResponse<string>
            {
                Success = true,
                Message = "Module updated successfully"
            };
        }

        // DELETE: api/Modules/5
        [HttpDelete("{id}")]
        public async Task<ApiResponse<string>> DeleteModule(int id)
        {
            var module = await dbContext.Modules.FindAsync(id);
            if (module == null)
            {
                return new ApiResponse<string>
                {
                    Success = false,
                    Message = "Not Found",
                    Errors = new List<string> { "Module not found" }
                };
            }

            dbContext.Modules.Remove(module);
            await dbContext.SaveChangesAsync();
            return new ApiResponse<string>
            {
                Success = true,
                Message = "Module deleted successfully"
            };
        }

        [HttpGet("module/{modueId}")]
        private bool ModuleExists(int id)
        {
            return dbContext.Modules.Any(e => e.Id == id);
        }
	}
    }
