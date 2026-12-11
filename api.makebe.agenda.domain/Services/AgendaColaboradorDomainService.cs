using api.makebe.agenda.domain.Constants;
using api.makebe.agenda.domain.DTO;
using api.makebe.agenda.domain.Entidades;
using api.makebe.agenda.domain.Helpers;
using api.makebe.agenda.domain.Interfaces.Repositorys;
using api.makebe.agenda.domain.Interfaces.Services;
using System.Globalization;

namespace api.makebe.agenda.domain.Services
{
    public class AgendaColaboradorDomainService : IAgendaContextDomainService<AgendaColaborador>, IAgendaColaboradorDomainService
    {
        private readonly IAgendaContextRepository<AgendaColaborador> _repository;
        private readonly IAgendaColaboradorRepository _agendaColaboradorRepository;

        public AgendaColaboradorDomainService(
            IAgendaContextRepository<AgendaColaborador> repository,
            IAgendaColaboradorRepository agendaColaboradorRepository)
        {
            _repository = repository;
            _agendaColaboradorRepository = agendaColaboradorRepository;
        }

        public async Task<PaginacaoDTO<AgendaDTO>> BuscarPaginado(PaginacaoDTO<AgendaDTO> paginacao, string contaId)
        {
            return await _agendaColaboradorRepository.BuscarPaginado(paginacao, contaId ?? string.Empty);
        }

        public async Task<AgendaDTO> BuscarPorId(int id)
        {
            if (id == 0)
                return new AgendaDTO();

            var response = await _repository.BuscarPorId(id);
            var dataFinalDia = ValoresHelper.SetDateTimeCustomer(response?.AgendaBloqueadaFim);
            response!.Bloqueado = dataFinalDia == DateTime.Today.AddDays(1).AddMinutes(-1);

            return response;
        }

        public async Task<AgendaDTO> BuscarPorIdColaborador(int idColaborador)
        {
            return await _agendaColaboradorRepository.BuscarPorIdColaborador(idColaborador);
        }

        public async Task<int> Persistir(AgendaColaborador agendaColaborador)
        {
            agendaColaborador.Status = true;
            agendaColaborador.DataAtualizacao = DateTime.Now;
            if (agendaColaborador.Id == 0)
            {
                agendaColaborador.DataCadastro = DateTime.Now;
                return await _repository.Salvar(agendaColaborador);
            }

            var idAgendaColaborador = await _agendaColaboradorRepository.BuscarIdPorAgendaId(agendaColaborador.IdAgenda);
            agendaColaborador.Id = idAgendaColaborador;
            await _repository.Atualizar(agendaColaborador);
            return idAgendaColaborador;
        }

        public async Task AtualizarDiasBloqueados(int idAgendaColaborador, IEnumerable<string>? diasBloqueados)
        {
            var dias = (diasBloqueados ?? Enumerable.Empty<string>())
                .Where(dia => !string.IsNullOrWhiteSpace(dia))
                .Select(ParseDataBloqueada)
                .Distinct()
                .ToList();

            await _agendaColaboradorRepository.AtualizarDiasBloqueados(idAgendaColaborador, dias);
        }

        private static DateTime ParseDataBloqueada(string dia)
        {
            if (DateTime.TryParseExact(dia, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var data) ||
                DateTime.TryParseExact(dia, "dd/MM/yyyy", CultureInfo.GetCultureInfo("pt-BR"),
                    DateTimeStyles.None, out data) ||
                DateTime.TryParse(dia, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out data))
                return data.Date;

            throw new ArgumentException($"Data bloqueada inválida: {dia}.", nameof(dia));
        }
    }
}
