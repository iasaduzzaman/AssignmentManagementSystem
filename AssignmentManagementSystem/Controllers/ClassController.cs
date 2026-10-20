using AssignmentManagementSystem.Data;
using AssignmentManagementSystem.Interface;
using AssignmentManagementSystem.Model.Domain;
using AssignmentManagementSystem.Model.DTO;
using AssignmentManagementSystem.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AssignmentManagementSystem.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ClassController : ControllerBase
{
    private readonly AppDbContext appDbContext;
    private readonly IClassRepository classRepository;

    public ClassController(AppDbContext appDbContext, IClassRepository classRepository)
    {
        this.appDbContext = appDbContext;
        this.classRepository = classRepository;
    }

    // GET /api/class
    [HttpGet]
    public async Task<IActionResult> GetAllAsync()
    {
        // Get data from Database - Domain models
        var classDomain = await classRepository.GetAllAsync();

        // Map Domain Models to DTO
        var classResponseDto = new List<ClassResponseDto>();

        foreach (var classesDomain in classDomain)
        {
            classResponseDto.Add(new ClassResponseDto()
            {
                Id = classesDomain.Id,
                Name = classesDomain.Name ?? "",
                TotalStudents = classesDomain.Enrollments.Count,
                TotalSubjects = classesDomain.ClassSubjects.Count,
                Subjects = classesDomain.ClassSubjects.Select(cs => cs.Subject?.Name ?? "").ToList(),
                Students = classesDomain.Enrollments.Select(e => e.Student?.Name ?? "").ToList()
            });

        }
        return Ok(classResponseDto);
    }
    [HttpGet]
    [Route("{id:Guid}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id)
    {
        var classDomain = await classRepository.GetByIdAsync(id);

        if (classDomain == null)
        {
            return NotFound(new { message = "Class পাওয়া যায়নি।" });
        }

        // Map / Convert Class Domain Model to Class Dto
        var classResponseDto = new ClassResponseDto
        {
            Id = classDomain.Id,
            Name = classDomain.Name ?? "",
            TotalStudents = classDomain.Enrollments.Count,
            TotalSubjects = classDomain.ClassSubjects.Count,
            Subjects = classDomain.ClassSubjects.Select(cs => cs.Subject?.Name ?? "").ToList(),
            Students = classDomain.Enrollments.Select(e => e.Student?.Name ?? "").ToList()
        };

        return Ok(classResponseDto);
    }

    //Post/api/class
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AddClassDto addClassDto)
    {
        var classDomainModel = new ClassEntity
        {
            Id = addClassDto.Id,
            Name = addClassDto.Name ?? ""
        };

        // use domain model to create assignment
        classDomainModel = await classRepository.CreateAsync(classDomainModel);

        // Map domain model back to DTO

        var classDto = new ClassResponseDto
        {
            Id = classDomainModel.Id,
            Name = classDomainModel.Name ?? ""
        };

        return CreatedAtAction(nameof(GetById), new { id = classDto.Id }, classDto);
    }
    [HttpPut]
    [Route("{id:Guid}")]
    public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateClassDto updateClassDto)
    {
        var classDomainModel = new ClassEntity
        {
            Name = updateClassDto.Name
        };
        // check if class exist
        classDomainModel = await classRepository.UpdateAsync(id, classDomainModel);
        if(classDomainModel == null)
        {
            return NotFound();
        }
        // Convert Domain Model to DTO
        var classDto = new ClassResponseDto
        {
            Name = classDomainModel.Name,
        };
        return Ok(classDto);
    }
}
