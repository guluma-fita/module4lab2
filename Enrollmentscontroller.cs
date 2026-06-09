

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/enrollments")]
public class EnrollmentsController(IEnrollmentService enrollmentService) : ControllerBase
{
    // ----------------------------------------------------------
    // Part A – GET Endpoints
    // ----------------------------------------------------------

    // GET /api/enrollments
    // Returns all enrollment records.
    // 200 OK with [] when the store is empty – never a 404.
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var enrollments = await enrollmentService.GetAllAsync();
        return Ok(enrollments);
    }

    // GET /api/enrollments/{id}
    // Returns one record or 404 if it does not exist.
    // CreatedAtAction in POST references nameof(GetById) – the names must match.
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var record = await enrollmentService.GetByIdAsync(id);
        return record is not null ? Ok(record) : NotFound();
    }
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateEnrollmentRequest request)
    {
        var record = await enrollmentService.EnrollAsync(request.StudentId, request.CourseCode);

        // nameof(GetById) must match the action name above exactly –
        // if you rename GetById, update this too.
        return CreatedAtAction(nameof(GetById), new { id = record.Id }, record);
    }

    // ----------------------------------------------------------
    // Part C – DELETE with 204 / 404
    // ----------------------------------------------------------

    // DELETE /api/enrollments/{id}
    // 204 No Content on success (standard: action succeeded, nothing to return).
    // 404 Not Found if the id never existed or was already deleted.
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var deleted = await enrollmentService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}

// ============================================================
//  Request model
//  Placed here for convenience; move to a Models/ folder if
//  the project grows and you have more request types.
// ============================================================
public record CreateEnrollmentRequest(string StudentId, string CourseCode);