using AutoMapper;

using BitCoraAPI.Models;

using BitCoraAPI.DTOs.Libros;
using BitCoraAPI.DTOs.Usuarios;

namespace BitCoraAPI.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Libro, LibroDto>()
    .ForMember(
        dest => dest.CantidadResenas,
        opt => opt.MapFrom(
            src => src.Resenas == null
                ? 0
                : src.Resenas.Count))
    .ForMember(
        dest => dest.PromedioEstrellas,
        opt => opt.MapFrom(
            src => src.Resenas == null ||
                   !src.Resenas.Any()
                ? 0
                : src.Resenas.Average(
                    r => r.Estrellas)));

        CreateMap<CreateLibroDto, Libro>();

        CreateMap<UpdateLibroDto, Libro>();

        CreateMap<Usuario, UsuarioDto>();

        CreateMap<CreateUsuarioDto, Usuario>();

        CreateMap<UpdateUsuarioDto, Usuario>();
    }
}