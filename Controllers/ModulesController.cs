using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using week1.Data;
using week1.Data.DB;
using week1.DTOS.Request.ModuleCreateDtos;
using week1.Entities;
using week1.Services.Interfaces;

namespace week1.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class ModulesController(IModuleService moduleService) : ControllerBase
	{

		[HttpPost("add")]
		public async Task AddModule(ModuleCreateDtos moduleDto)
		{
			await moduleService.AddModuleAsync(moduleDto);
		}

		[HttpGet("all")]
		public async Task<ActionResult> GetModules()
		{
			var modules = await moduleService.GetModules();
			return Ok(modules);
		}

		[HttpGet("{id}")]
		public async Task<ActionResult> GetModuleById(int id)
		{
			var module = await moduleService.GetModuleById(id);
			if (module == null)
			{
				return NotFound("Module not found");

			}
			return Ok(module);
		}

		[HttpPost]
		public async Task<ActionResult> PostModule(Module module)
		{
			var createdModule = await moduleService.PostModule(module);
			return CreatedAtAction(nameof(GetModuleById), new { id = module.Id }, createdModule);
		}
	}
}
