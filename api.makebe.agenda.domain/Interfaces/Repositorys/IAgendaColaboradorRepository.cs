using api.makebe.agenda.domain.DTO;

namespace api.makebe.agenda.domain.Interfaces.Repositorys
{
    public interface IAgendaColaboradorRepository
    {
        Task<PaginacaoDTO<AgendaDTO>> BuscarPaginado(PaginacaoDTO<AgendaDTO> paginacao, string contaId);
        Task<AgendaDTO> BuscarPorIdColaborador(int idColaborador);
        Task<AgendaDTO> BuscarAgendaPorColaboradorId(int idColaborador);
        Task<IEnumerable<AgendaDTO>> BuscarAgendamentosPorColaboradorId(int idColaborador);
        Task<int> BuscarIdPorAgendaId(int idAgenda);
        Task<IEnumerable<DateTime>> BuscarDiasBloqueadosPorColaboradorId(int idColaborador);
        Task AtualizarDiasBloqueados(int idAgendaColaborador, IEnumerable<DateTime> diasBloqueados);
    }
}
