using AutoMapper;

using BitCoraAPI.Models;

using BitCoraAPI.DTOs.Libros;
using BitCoraAPI.DTOs.Usuarios;

namespace BitCoraAPI.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Libro, LibroDto>();

        CreateMap<CreateLibroDto, Libro>();

        CreateMap<UpdateLibroDto, Libro>();

        CreateMap<Usuario, UsuarioDto>();

        CreateMap<CreateUsuarioDto, Usuario>();

        CreateMap<UpdateUsuarioDto, Usuario>();
    }
}