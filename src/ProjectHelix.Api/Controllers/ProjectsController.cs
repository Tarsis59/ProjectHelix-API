// src/ProjectHelix.Api/Controllers/ProjectsController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectHelix.Application.Interfaces.Persistence; // Adicionar este using
using ProjectHelix.Domain.Entities; // Adicionar este using
using System.Collections.Generic; // Adicionar este using
using System.Threading.Tasks; // Adicionar este using

namespace ProjectHelix.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectRepository _projectRepository;

        public ProjectsController(IProjectRepository projectRepository)
        {
            _projectRepository = projectRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var projects = await _projectRepository.GetAllAsync();
            return Ok(projects);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var project = await _projectRepository.GetByIdAsync(id);

            if (project == null)
            {
                return NotFound();
            }

            return Ok(project);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] Project project) // Simplificado por enquanto
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _projectRepository.AddAsync(project);

            return CreatedAtAction(nameof(GetById), new { id = project.Id }, project);
        }
    }
}