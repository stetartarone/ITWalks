using AutoMapper;
using ITWalksApi.Modelli.Dominio;
using ITWalksApi.Modelli.DTO;
namespace ITWalksApi.Mappings
{
    public class AutoMapperProfili : Profile
    {
        public AutoMapperProfili()
        {
            CreateMap<Regione, RegioniDTO>().ReverseMap();
            CreateMap<AddRegioneRequestDto, Regione>().ReverseMap();
            CreateMap<UpdateRegioneRequestDto, Regione>().ReverseMap();
            CreateMap<AggiungiCamminataRichiestaDto, Camminata>().ReverseMap();
            CreateMap<Camminata, CamminataDto>().ReverseMap();
            CreateMap<Difficolta, DifficoltaDto>().ReverseMap();
            CreateMap<UpdateCamminataRequestDto, Camminata>().ReverseMap();
        }
    }
}
