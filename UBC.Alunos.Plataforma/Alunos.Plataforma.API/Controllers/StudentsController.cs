using Alunos.Plataforma.Application.Interfaces;
using Alunos.Plataforma.Domain.Entities.Students;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize]
[ApiController]
[Route("api/students")]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _service;

    public StudentsController(IStudentService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
        => Ok(await _service.GetAll());



    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
        => Ok(await _service.GetById(id));




    [HttpPost]
    public async Task<IActionResult> Post(StudentRequestDto dto)
    {
        var entity = dto.ToEntity();

        var created = await _service.Create(entity);

        return CreatedAtAction(
            nameof(Get),
            new { id = created.Id },
            created.ToResponse()
        );
    }




    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, StudentRequestDto dto)
    {
        var entity = dto.ToEntity();
        entity.Id = id;

        await _service.Update(entity);

        return NoContent();
    }



    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.Delete(id);
        return NoContent();
    }
}