using AutoMapper;
using Library.Entities;
using Library.Entities.DTO;

namespace Library.web.Utilities.AutoMapper;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Book, BookDto>();
        CreateMap<BookCreateDto, Book>();
        CreateMap<BookUpdateDto, Book>();

        CreateMap<Category, CategoryDto>();
        CreateMap<CategoryCreateDto, Category>();
        CreateMap<CategoryUpdateDto, Category>();

        CreateMap<Author, AuthorDto>();
        CreateMap<AuthorCreateDto, Author>();
        CreateMap<AuthorUpdateDto, Author>();

        CreateMap<Loan, LoanDto>();
        CreateMap<LoanCreateDto, Loan>();
        CreateMap<LoanUpdateDto, Loan>();

        CreateMap<User, UserRegisterDto>().ReverseMap();
    }
}