using AutoMapper;
using Data;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Models;
using NoteApi.DTOs;

namespace NoteApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NoteController : ControllerBase
{
    private readonly NotesContext _context;
    private readonly IValidator<CreateNoteDto>  _validator;
    private readonly IMapper _mapper;
    
    public NoteController(NotesContext context, IValidator<CreateNoteDto> validator,  IMapper mapper)
    {
        _context = context;
        _validator = validator;
        _mapper = mapper;
    }

    [HttpGet]
    [Authorize]
    public async Task<List<NoteDto>> GetAllAsync()
    {
        if (!_context.Notes.Any()) return new List<NoteDto>();
        var notesEntities = await _context.Notes.Where(n => n.UserId == int.Parse(User.FindFirst("UserId").Value)).ToListAsync();
        
        return _mapper.Map<List<NoteDto>>(notesEntities);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateAsync(CreateNoteDto dto)
    { 
        ValidationResult  validationResult = _validator.Validate(dto);

        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }
        
        var note = new Note
        {
            Title = dto.Title,
            Content = dto.Content,
            CreatedAt = DateTime.UtcNow,
            UserId = int.Parse(User.FindFirst("UserId")?.Value)
        };
        
        _context.Notes.Add(note);
        await _context.SaveChangesAsync();

        return Ok();
    }
}