using api.makebe.agenda.domain.DTO;
using api.makebe.agenda.domain.Entidades;
using api.makebe.agenda.infra.crosscutting.Entidades;

namespace api.makebe.agenda.domain.Interfaces.Repositorys
{
    public interface IColaboradorRepository
    {
        Task<ColaboradorDTO> BuscarPorUsuarioId(Guid id);
        Task<ContaEvent?> BuscarContaPorUsuarioId(Guid usuarioId);
        Task<ColaboradorDTO> BuscarPorId(int id);
        Task<int> Salvar(Colaborador colaborador);
        Task<Colaborador> Atualizar(Colaborador colaborador);
        Task<bool> Desativar(int id);
        Task<PaginacaoDTO<ColaboradorDTO>> BuscarPaginadoPorConta(string usuarioId, PaginacaoDTO<ColaboradorDTO> paginacao);
        Task<PaginacaoDTO<ColaboradorDTO>> BuscarPaginadoPorUsuario(string usuarioId, PaginacaoDTO<ColaboradorDTO> paginacao);
        Task<ColaboradorDTO> BuscarColaboradorUsuarioPorId(string id);
        Task<IEnumerable<ColaboradorDTO>> BuscarPorConta(string usuarioId);
    }
}
