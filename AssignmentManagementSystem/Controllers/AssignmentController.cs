using AssignmentManagementSystem.Data;
using AssignmentManagementSystem.Interface;
using AssignmentManagementSystem.Model.Domain;
using AssignmentManagementSystem.Model.DTO;
using AssignmentManagementSystem.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AssignmentManagementSystem.Controllers
{
    //https://localhost:7011/api/assignment
    [Route("api/[controller]")]
    [ApiController]
    public class AssignmentController : ControllerBase
    {
        private readonly AppDbContext appDbContext;
        private readonly IAssignmentRepository assignmentRepository;

        public AssignmentController(AppDbContext appDbContext, IAssignmentRepository assignmentRepository)
        {
            this.appDbContext = appDbContext;
            this.assignmentRepository = assignmentRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            // Get data from Database - Domain models
            var assignmentDomain = await assignmentRepository.GetAllAsync();

            // Map Domain Models to DTO
            var assignmentsResponseDto = new List<AssignmentResponseDto>();

            foreach (var assignmentsDomain in assignmentDomain)
            {
                assignmentsResponseDto.Add(new AssignmentResponseDto()
                {
                    Id = assignmentsDomain.Id,
                    Title = assignmentsDomain.Title,
                    Description = assignmentsDomain.Description,
                    ClassId = assignmentsDomain.ClassId,
                    SubjectId = assignmentsDomain.SubjectId,
                    TeacherId = assignmentsDomain.TeacherId,
                    Deadline = assignmentsDomain.Deadline,
                    Maxmarks = assignmentsDomain.Maxmarks,
                    Status = assignmentsDomain.Status.ToString(),
                    AllowResubmission = assignmentsDomain.AllowResubmission,
                    CreatedAt = assignmentsDomain.CreatedAt,
                    UpdateAt = assignmentsDomain.UpdateAt
                });
            }
            // return Dto
            return Ok(assignmentsResponseDto);
        }
        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            //var assignments = appDbContext.Assignments.Find(id);
            // Get assignment Domain model from database

            var assignmentsDomain = await assignmentRepository.GetByIdAsync(id);

            if(assignmentsDomain == null)
            {
                return NotFound();
            }

            // Map / Convert Assignment Domain Model to Assignment Dto

            var assignmentsDto = new AssignmentResponseDto
            {
                Id = assignmentsDomain.Id,
                Title = assignmentsDomain.Title,
                Description = assignmentsDomain.Description,
                ClassId = assignmentsDomain.ClassId,
                SubjectId = assignmentsDomain.SubjectId,
                TeacherId = assignmentsDomain.TeacherId,
                Deadline = assignmentsDomain.Deadline,
                Maxmarks = assignmentsDomain.Maxmarks,
                Status = assignmentsDomain.Status.ToString(),
                AllowResubmission = assignmentsDomain.AllowResubmission,
                CreatedAt = assignmentsDomain.CreatedAt,
                UpdateAt = assignmentsDomain.UpdateAt
            };
            return Ok(assignmentsDto);
        }

        // Post to Create new Assignment
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AddAssignmentDto addAssignmentDto)
        {
            var assignmentDomainModel = new Assignment
            {
                Title = addAssignmentDto.Title,
                Description = addAssignmentDto.Description,
                ClassId = addAssignmentDto.ClassId,
                SubjectId = addAssignmentDto.SubjectId,
                TeacherId = addAssignmentDto.TeacherId,
                Deadline = addAssignmentDto.Deadline,
                Maxmarks = addAssignmentDto.Maxmarks,
                Status = addAssignmentDto.Status,
                AllowResubmission = addAssignmentDto.AllowResubmission,
                CreatedAt = addAssignmentDto.CreatedAt,
                UpdateAt = addAssignmentDto.UpdateAt
            };

            // use domain model to create assignment
            assignmentDomainModel = await assignmentRepository.CreateAsync(assignmentDomainModel);

            // Map domain model back to DTO
            var assignmentdto = new AssignmentResponseDto
            {
                Id = assignmentDomainModel.Id,
                Title = assignmentDomainModel.Title,
                Description = assignmentDomainModel.Description,
                ClassId = assignmentDomainModel.ClassId,
                SubjectId = assignmentDomainModel.SubjectId,
                TeacherId = assignmentDomainModel.TeacherId,
                Deadline = assignmentDomainModel.Deadline,
                Maxmarks = assignmentDomainModel.Maxmarks,
                Status = assignmentDomainModel.Status.ToString(),
                AllowResubmission = assignmentDomainModel.AllowResubmission,
                CreatedAt = assignmentDomainModel.CreatedAt,
                UpdateAt = assignmentDomainModel.UpdateAt
            };

            return CreatedAtAction(nameof(GetById), new { id = assignmentdto.Id }, assignmentdto);
        }

        // update assignment
        [HttpPut]
        [Route("{id:Guid}")]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateAssignmentDto updateAssignmentDto)
        {
            var assignmentDomainModel = new Assignment
            {
                Title = updateAssignmentDto.Title,
                Description = updateAssignmentDto.Description,
                Deadline = updateAssignmentDto.Deadline,
                Maxmarks = updateAssignmentDto.Maxmarks,
                Status = Enum.Parse<AssignmentStatus>(updateAssignmentDto.Status, true),
                AllowResubmission = updateAssignmentDto.AllowResubmission,
                CreatedAt = updateAssignmentDto.CreatedAt
            };

            // check if assignment exist
            assignmentDomainModel = await assignmentRepository.UpdateAsync(id, assignmentDomainModel);

            if (assignmentDomainModel == null)
            {
                return NotFound();
            }

            // Convert Domain Model to DTO
            var assignmentDto = new AssignmentResponseDto
            {
                Id = assignmentDomainModel.Id,
                Title = assignmentDomainModel.Title,
                Description = assignmentDomainModel.Description,
                ClassId = assignmentDomainModel.ClassId,
                SubjectId = assignmentDomainModel.SubjectId,
                TeacherId = assignmentDomainModel.TeacherId,
                Deadline = assignmentDomainModel.Deadline,
                Maxmarks = assignmentDomainModel.Maxmarks,
                Status = assignmentDomainModel.Status.ToString(),
                AllowResubmission = assignmentDomainModel.AllowResubmission,
                CreatedAt = assignmentDomainModel.CreatedAt
            };

            return Ok(assignmentDto);
        }

        // Delete Assignment
        // Delete: https://localhost:portnumber/api/assignment/{id}
        [HttpDelete]
        [Route("{id:Guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var assignmentDomainModel = await assignmentRepository.DeleteAsync(id);
            
            if(assignmentDomainModel == null)
            {
                return NotFound();
            }

            // Map Domain model to DTO

            var assignmentdto = new AssignmentResponseDto
            {
                Id = assignmentDomainModel.Id,
                Title = assignmentDomainModel.Title,
                Description = assignmentDomainModel.Description,
                ClassId = assignmentDomainModel.ClassId,
                SubjectId = assignmentDomainModel.SubjectId,
                TeacherId = assignmentDomainModel.TeacherId,
                Deadline = assignmentDomainModel.Deadline,
                Maxmarks = assignmentDomainModel.Maxmarks,
                Status = assignmentDomainModel.Status.ToString(),
                AllowResubmission = assignmentDomainModel.AllowResubmission,
                CreatedAt = assignmentDomainModel.CreatedAt,
                UpdateAt = assignmentDomainModel.UpdateAt
            };
            return Ok(assignmentdto);
        }
    }
}
