using AutoMapper;
using WebAppLibrary.src.Library.Domain.DTOs;
using WebAppLibrary.src.Library.Domain.Entities;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WebAppLibrary.src.Library.Application.Mapping
{
    public class LibraryProfile : Profile
    {
        public LibraryProfile()
        {
            CreateMap<Genre, GenreDto>().ReverseMap();
            CreateMap<Author, AuthorDto>().ReverseMap();
            CreateMap<Book, BookDto>().ReverseMap();
        }
    }
}
