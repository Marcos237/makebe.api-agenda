using api.makebe.agenda.applications.Models.Payloads;
using api.makebe.agenda.domain.Entidades;
using api.makebe.agenda.domain.Helpers;
using AutoMapper;

namespace api.makebe.agenda.applications.Mappers.ColaboradorProfissionalMapper
{
    public class ColaboradorProfissionalPayloadToColaboradoProfissionalMap : Profile
    {
        public ColaboradorProfissionalPayloadToColaboradoProfissionalMap()
        {
            CreateMap<ColaboradorProfissionalPayload, ColaboradorProfissional>()
                .ForMember(dest => dest.PeriodoInativoInicio,
                    opt => opt.MapFrom(src => !string.IsNullOrWhiteSpace(src.PeriodoInativoInicioExtenso)
                        ? ValoresHelper.ConverterParaData(src.PeriodoInativoInicioExtenso)
                        : src.PeriodoInativoInicio == default ? null : src.PeriodoInativoInicio))
                .ForMember(dest => dest.PeriodoInativoFim,
                    opt => opt.MapFrom(src => !string.IsNullOrWhiteSpace(src.PeriodoInativoFimExtenso)
                        ? ValoresHelper.ConverterParaData(src.PeriodoInativoFimExtenso)
                        : src.PeriodoInativoFim == default ? null : src.PeriodoInativoFim))
                .ReverseMap();
        }
    }
}
