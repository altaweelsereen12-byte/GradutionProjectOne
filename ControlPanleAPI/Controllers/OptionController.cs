using GraduationProjectDomain.Dtos;
using GraduationProjectDomain.Entity;
using GraduationProjectInfastructure;
using GraduationProjectInfastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

[Route("api/[controller]")]
[ApiController]
public class OptionController : ControllerBase
{
    private readonly IRepository<Option> _OptionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public OptionController(IRepository<Option> OptionRepository, IUnitOfWork unitOfWork)
    {
        _OptionRepository = OptionRepository;
        _unitOfWork = unitOfWork;
    }

    [HttpGet]
    public async Task<IActionResult> GetOptions([FromQuery] string? search)
    {
        var query = _OptionRepository.Query()
            .Include(o => o.Values)
            .Where(o => !o.IsDeleted);

        if (!string.IsNullOrEmpty(search))
            query = query.Where(o => o.Name.Contains(search));

        var result =  query
            .Select(o => new OptionDto
            {
                Id = o.Id,
                Name = o.Name,
                Values = o.Values.Where(v => !v.IsDeleted)
                                .Select(v => new OptionValueDto { Id = v.Id, OptionId = o.Id, Value = v.Value })
                                .ToList()
            })
            .ToList();

        return Ok(result);
    }

    // POST: api/Option
    [HttpPost]
    public async Task<IActionResult> AddOption([FromBody] OptionDto dto)
    {
        var exists =  _OptionRepository.Query().FirstOrDefault(o => o.Name.Trim().ToLower().Equals(dto.Name.Trim().ToLower()) && !o.IsDeleted);
        if (exists!=null)
            return BadRequest(new { message = "Option name already exists. Please choose another name." });

        var existingOption =  _OptionRepository.Query()
      .Include(o => o.Values)
      .FirstOrDefault(o => o.Id == dto.Id && !o.IsDeleted);

        if (existingOption != null)
        {
            // تحقق من أن أي قيمة جديدة لم تُسجّل مسبقاً
            var duplicateValuesInDb = dto.Values
                .Where(v => existingOption.Values.FirstOrDefault(ev => ev.Value.Trim().ToLower() == v.Value.Trim().ToLower())!=null)
                .Select(v => v.Value)
                .ToList();

            if (duplicateValuesInDb.Any())
                return BadRequest(new { message = $"Value(s) already exist: {string.Join(", ", duplicateValuesInDb)}" });
        }

        var option = new Option
        {
            Name = dto.Name,
            Values= dto.Values.Select(v => new OptionValue { Value = v.Value }).ToList()
        };
        
        _OptionRepository.Add(option);

        //  option.Values = dto.Values.Select(v => new OptionValue { Value = v.Value }).ToList();

        await _unitOfWork.SaveChangesAsync();
        return Ok(new OptionDto
        {
            Id = option.Id,
            Name = option.Name,
            Values = option.Values.Select(v => new OptionValueDto
            {
                Id = v.Id,
                Value = v.Value
            }).ToList()
        });
    }

    // PUT: api/Option/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateOption(int id, [FromBody] OptionDto dto)
    {
        var option =await  _OptionRepository.Query().Include(o => o.Values)
                                           .FirstOrDefaultAsync(o => o.Id == id && !o.IsDeleted);
        if (option == null) return NotFound();
        var exists = await _OptionRepository.Query().AnyAsync(o => o.Name.Trim().ToLower().Equals(dto.Name.Trim().ToLower()) && !o.IsDeleted && o.Id!=dto.Id);
        if (exists)
            return BadRequest(new { message = "Option name already exists. Please choose another name." });

        option.Name = dto.Name;

        // Update values
        foreach (var valDto in dto.Values)
        {
            var existingVal = option.Values.FirstOrDefault(v => v.Id == valDto.Id);
            if (existingVal != null)
            {
                existingVal.Value = valDto.Value;
            }
            else
            {
                option.Values.Add(new OptionValue { Value = valDto.Value,OptionId=option.Id });
            }
        }

         _OptionRepository.Update(option);
        await _unitOfWork.SaveChangesAsync();
        return Ok(new OptionDto
        {
            Id = option.Id,
            Name = option.Name,
            Values = option.Values.Select(v => new OptionValueDto
            {
                Id = v.Id,
                Value = v.Value
            }).ToList()
        });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteOption(int id)
    {
        var option =  _OptionRepository.Query().FirstOrDefault(o => o.Id == id);
        if (option == null) return NotFound();

        option.IsDeleted = true;
         _OptionRepository.Update(option);
        await _unitOfWork.SaveChangesAsync();
        return Ok(new { message = "Option deleted successfully" });
    }
}
