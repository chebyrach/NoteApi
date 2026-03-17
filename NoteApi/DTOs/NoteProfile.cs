using AutoMapper;
using Models;

namespace NoteApi.DTOs;

public class NoteProfile : Profile
{
    public NoteProfile()
    {
        CreateMap<Note, NoteDto>();
        CreateMap<User, UserDto>();
    }
}