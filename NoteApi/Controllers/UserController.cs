using AutoMapper;
using Data;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Models;
using NoteApi.DTOs;
using NoteApi.Services;

namespace NoteApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly NotesContext _context;
    private readonly IValidator<UserDto>  _validator;
    private readonly HasherService _passwordHasher;
    private readonly TokenService _tokenService;
    public UserController(
        NotesContext context, 
        IValidator<UserDto> validator, 
        HasherService passwordHasher,
        TokenService tokenService
        )
    {
        _context = context;
        _validator = validator;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    [HttpPost("/register")]
    public async Task<IActionResult> Register(UserDto userDto)
    {
        ValidationResult  validationResult = _validator.Validate(userDto);

        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }
        
        var userEntity = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == userDto.Email);
        if (userEntity != null) return BadRequest("Email already exists");

        var passwordHash = _passwordHasher.Generate(userDto.Password);

        User user = new User()
        {
            Email = userDto.Email,
            PasswordHash = passwordHash
        };
        
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return Ok();
    }

    [HttpPost("/login")]
    public async Task<IActionResult> Login(UserDto userDto)
    {
        ValidationResult  validationResult = _validator.Validate(userDto);

        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }
        
        var userEntity = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == userDto.Email);
        if (userEntity == null) return BadRequest("Email does not exist");
        
        var result = _passwordHasher.Verify(userDto.Password, userEntity.PasswordHash);
        if(result == false) return BadRequest("Password doesn't match");
        
        var token = _tokenService.GenerateToken(userEntity);
        
        Response.Cookies.Append("token", token);
        
        return Ok();
    }
}