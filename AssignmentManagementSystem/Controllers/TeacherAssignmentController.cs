using AssignmentManagementSystem.Data;
using AssignmentManagementSystem.Interface;
using AssignmentManagementSystem.Model.Domain;
using AssignmentManagementSystem.Model.DTO;
using AssignmentManagementSystem.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AssignmentManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherAssignmentController : ControllerBase
    {
        private readonly AppDbContext appDbContext;
        private readonly ITeacherAssignmentRepository teacherAssignmentRepository;

        public TeacherAssignmentController(AppDbContext appDbContext, ITeacherAssignmentRepository teacherAssignmentRepository) 
        {
            this.appDbContext = appDbContext;
            this.teacherAssignmentRepository = teacherAssignmentRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            // Get data from database
            var teacherassignmentDomain = await teacherAssignmentRepository.GetAllAsync();

            // Map domain model to dto
            var TeacherassignmentDto = new List<TeacherAssignmentDto>();

            foreach(var Teacherassignmentsdomain in teacherassignmentDomain)
            {
                TeacherassignmentDto.Add(new TeacherAssignmentDto()
                {
                    Id = Teacherassignmentsdomain.Id,
                    TeacherId = Teacherassignmentsdomain.TeacherId,
                    ClassId = Teacherassignmentsdomain.ClassId,
                    SubjectId = Teacherassignmentsdomain.SubjectId
                });
            }
            return Ok(TeacherassignmentDto);
        }

        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            // Get data from Database

            var teacherAssignmentModel = await teacherAssignmentRepository.GetByIdAsync(id);
            if(teacherAssignmentModel == null)
            {
                return NotFound();
            }

            // Map Assignment Domain Model to Assignment Dto
            var teacherAssignmentDto = new TeacherAssignmentDto
            {
                Id = teacherAssignmentModel.Id,
                TeacherId = teacherAssignmentModel.TeacherId,
                ClassId = teacherAssignmentModel.ClassId,
                SubjectId = teacherAssignmentModel.SubjectId
            };

            return Ok(teacherAssignmentDto);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AddTeacherAssignmentRequestDto addTeacherAssignmentRequestDto)
        {
            var teacherassignmentDomainModel = new TeacherAssignment
            {
                TeacherId = addTeacherAssignmentRequestDto.TeacherId,
                ClassId = addTeacherAssignmentRequestDto.ClassId,
                SubjectId = addTeacherAssignmentRequestDto.SubjectId
            };

            // doamin model to create teacherassignment
            teacherassignmentDomainModel = await teacherAssignmentRepository.CreateAsync(teacherassignmentDomainModel);

            // Map domain model to dto

            var teacherassignmentdto = new TeacherAssignmentDto
            {
                Id = teacherassignmentDomainModel.Id,
                TeacherId = teacherassignmentDomainModel.TeacherId,
                ClassId = teacherassignmentDomainModel.ClassId,
                SubjectId = teacherassignmentDomainModel.SubjectId
            };

            return CreatedAtAction(nameof(GetById), new { id = teacherassignmentdto.Id }, teacherassignmentdto);
        }

        //delete teacher Assignment

        [HttpDelete]
        [Route("{id:Guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {

            var teacherassignmentDomainModel = await teacherAssignmentRepository.DeleteAsync(id);

            if (teacherassignmentDomainModel == null)
            {
                return NotFound();
            }

            // Map Domain model to DTO

            var teacherassignmentdto = new AssignmentResponseDto
            {
                Id = teacherassignmentDomainModel.Id,
                TeacherId = teacherassignmentDomainModel.TeacherId,
                ClassId = teacherassignmentDomainModel.ClassId,
                SubjectId = teacherassignmentDomainModel.SubjectId
            };
            return Ok(teacherassignmentdto);
        }
    }
}
