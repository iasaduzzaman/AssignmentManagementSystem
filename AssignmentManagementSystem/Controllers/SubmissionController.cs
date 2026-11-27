using AssignmentManagementSystem.Data;
using AssignmentManagementSystem.Interface;
using AssignmentManagementSystem.Model.Domain;
using AssignmentManagementSystem.Model.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AssignmentManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubmissionController : ControllerBase
    {
        private readonly ISubmissionRepository submissionRepository;
        private readonly IAssignmentRepository assignmentRepository;

        public SubmissionController(ISubmissionRepository submissionRepository, IAssignmentRepository assignmentRepository)
        {
            this.submissionRepository = submissionRepository;
            this.assignmentRepository = assignmentRepository;
        }

        public ISubmissionRepository SubmissionRepository { get; }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            // Get data from Database - Domain models
            var submissionDomain = await submissionRepository.GetAllAsync();

            // Map Domain Models to DTO
            var submissionResponseDto = new List<SubmissionResponseDto>();

            foreach (var submission in submissionDomain)
            {
                submissionResponseDto.Add(new SubmissionResponseDto()
                {
                    Id = submission.Id,
                    AssignmentId = submission.AssignmentId,
                    AssignmentTitle = submission.Assignment?.Title ?? "",
                    StudentId = submission.StudentId,
                    StudentName = submission.Student?.Name ?? "",
                    SubmissionText = submission.SubmissionText,
                    SubmittedAt = submission.SubmittedAt,
                    Status = submission.Status.ToString(),
                    Marks = submission.Marks,
                    Feedback = submission.Feedback,
                    GradedAt = submission.GradedAt
                });
            }
            return Ok(submissionResponseDto);
        }
        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var submissionDomain = await submissionRepository.GetByIdAsync(id);
            if (submissionDomain == null)
            {
                return NotFound(new { message = "Submission পাওয়া যায়নি।" });
            }
            // Map / Convert submission Domain Model to submission Dto
            var submissionDto = new SubmissionResponseDto
            {
                Id = submissionDomain.Id,
                AssignmentId = submissionDomain.AssignmentId,
                AssignmentTitle = submissionDomain.Assignment?.Title ?? "",
                StudentId = submissionDomain.StudentId,
                StudentName = submissionDomain.Student?.Name ?? "",
                SubmissionText = submissionDomain.SubmissionText,
                SubmittedAt = submissionDomain.SubmittedAt,
                Status = submissionDomain.Status.ToString(),
                Marks = submissionDomain.Marks,
                Feedback = submissionDomain.Feedback,
                GradedAt = submissionDomain.GradedAt
            };
            return Ok(submissionDto);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AddSubmissionDto addSubmissionDto)
        {
            var assignment = await assignmentRepository.GetByIdAsync(addSubmissionDto.AssignmentId);

            if (assignment == null)
                return NotFound(new { message = "Assignment পাওয়া যায়নি।" });

            if (assignment.Status != AssignmentStatus.Published)
                return BadRequest(new { message = "এই Assignment এখনো Published হয়নি।" });

            var existingSubmission = await submissionRepository.GetExistingAsync(
                addSubmissionDto.AssignmentId, addSubmissionDto.StudentId);

            if (existingSubmission != null)
            {
                if (!assignment.AllowResubmission)
                    return BadRequest(new { message = "এই Assignment এ পুনরায় জমা দেওয়া যাবে না।" });

                if (DateTime.UtcNow > assignment.Deadline)
                    return BadRequest(new { message = "Deadline পেরিয়ে গেছে।" });

                existingSubmission.SubmissionText = addSubmissionDto.SubmissionText;
                existingSubmission.SubmittedAt = DateTime.UtcNow;
                existingSubmission.Status = SubmissionStatus.Submitted;
                existingSubmission.Marks = null;
                existingSubmission.Feedback = null;
                existingSubmission.GradedAt = null;
                existingSubmission.GradedByTeacherId = null;

                await submissionRepository.CreateAsync(existingSubmission);

                // আপডেটের পরে Include সহ fetch করো
                var updatedSubmission = await submissionRepository.GetByIdAsync(existingSubmission.Id);

                return Ok(new
                {
                    message = "Submission আপডেট হয়েছে।",
                    id = updatedSubmission.Id,
                    assignmentTitle = updatedSubmission.Assignment?.Title ?? "",
                    studentName = updatedSubmission.Student?.Name ?? "",
                    status = updatedSubmission.Status.ToString()
                });
            }

            var status = DateTime.UtcNow > assignment.Deadline
                ? SubmissionStatus.Late
                : SubmissionStatus.Submitted;

            var submissionDomainModel = new Submission
            {
                Id = Guid.NewGuid(),
                AssignmentId = addSubmissionDto.AssignmentId,
                StudentId = addSubmissionDto.StudentId,
                ClassName = assignment.ClassEntity?.Name ?? "",  
                SubjectName = assignment.Subject?.Name ?? "",
                SubmissionText = addSubmissionDto.SubmissionText,
                SubmittedAt = DateTime.UtcNow,
                Status = status
            };

            await submissionRepository.CreateAsync(submissionDomainModel);

            var createdSubmission = await submissionRepository.GetByIdAsync(submissionDomainModel.Id);

            var submissionDto = new SubmissionResponseDto
            {
                Id = createdSubmission.Id,
                AssignmentId = createdSubmission.AssignmentId,
                AssignmentTitle = createdSubmission.Assignment?.Title ?? "",
                ClassName = createdSubmission.Assignment?.ClassEntity?.Name ?? "",
                SubjectName = createdSubmission.Assignment?.Subject?.Name ?? "",
                StudentId = createdSubmission.StudentId,
                StudentName = createdSubmission.Student?.Name ?? "",
                SubmissionText = createdSubmission.SubmissionText,
                SubmittedAt = createdSubmission.SubmittedAt,
                Status = createdSubmission.Status.ToString()
            };
            return CreatedAtAction(nameof(GetById), new { id = createdSubmission.Id }, submissionDto);
        }

        [HttpPut]
        [Route("{id:Guid}/grade")]
        public async Task<IActionResult> Grade([FromRoute] Guid id, [FromBody] GradeSubmissionDto gradeDto)
        {
            var submission = await submissionRepository.GetByIdAsync(id);

            if (submission == null)
                return NotFound(new { message = "Submission পাওয়া যায়নি।" });

            if (gradeDto.Marks < 0 || gradeDto.Marks > submission.Assignment.Maxmarks)
                return BadRequest(new { message = $"Marks 0 থেকে {submission.Assignment.Maxmarks} এর মধ্যে হতে হবে।" });

            var gradedSubmission = await submissionRepository.GradeAsync(
                id, gradeDto.Marks, gradeDto.Feedback, gradeDto.TeacherId);

            if (gradedSubmission == null)
                return NotFound(new { message = "Submission পাওয়া যায়নি।" });

            return Ok(new
            {
                message = "Grade দেওয়া হয়েছে।",
                marks = gradedSubmission.Marks,
                feedback = gradedSubmission.Feedback,
                status = gradedSubmission.Status.ToString()
            });
        }

        [HttpPut]
        [Route("{id:Guid}/status")]
        public async Task<IActionResult> ChangeStatus([FromRoute] Guid id, [FromBody] ChangeStatusDto statusDto)
        {
            if (!Enum.TryParse<SubmissionStatus>(statusDto.Status, ignoreCase: true, out var status))
                return BadRequest(new { message = "সঠিক Status দিন: Submitted, Late, UnderReview, Graded, ReturnedForResubmission" });

            var submission = await submissionRepository.ChangeStatusAsync(id, status);

            if (submission == null)
                return NotFound(new { message = "Submission পাওয়া যায়নি।" });

            return Ok(new { message = "Status পরিবর্তন হয়েছে।", status = submission.Status.ToString() });
        }

        [HttpDelete]
        [Route("{id:Guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var submissionDomain = await submissionRepository.DeleteAsync(id);

            if (submissionDomain == null)
            {
                return NotFound(new { message = "Submission পাওয়া যায়নি।" });
            }
            
            return Ok(new { message = "Submission ডিলিট হয়েছে।" });
        }
       
    }
}
