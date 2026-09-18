using api.makebe.agenda.domain.Interfaces.Repositorys;
using api.makebe.agenda.infra.crosscutting.Entidades;
using api.makebe.agenda.infra.crosscutting.Events.Interfaces;
using api.makebe.agenda.infra.crosscutting.Services.Interfaces;
using ContasEvent;

namespace api.makebe.agenda.infra.crosscutting.Services
{
    public class ContaEventCrossCuttingService : IContaEventCrossCuttingService
    {
        private readonly IColaboradorRepository _colaboradorRepository;
        private readonly IBusEvent _busEvent;

        public ContaEventCrossCuttingService(
            IColaboradorRepository colaboradorRepository,
            IBusEvent busEvent)
        {
            _colaboradorRepository = colaboradorRepository;
            _busEvent = busEvent;
        }

        public async Task<ContaEvent> BuscarContaPorId(Guid usuarioId) =>
            (await _colaboradorRepository.BuscarContaPorUsuarioId(usuarioId))!;

        public async Task<UsuarioContaConsultadoPorContaEvent> BuscarUsuarioContaPorIdConta(UsuarioContaConsultadoPorContaEvent usuarioContaConsultadoPorContaEvent)
        {
            return await _busEvent.RequestAsync<UsuarioContaConsultadoPorContaEvent, UsuarioContaConsultadoPorContaEvent>(usuarioContaConsultadoPorContaEvent, TimeSpan.FromSeconds(15));
        }

        public async Task DeletarContaUsuario(UsuarioContaDeletadoEvent usuarioContaDeletadoEvent)
        {
            await _busEvent.PublishAsync(usuarioContaDeletadoEvent);
        }

        public async Task<UsuarioContaRegistradoEvent> SalvarUsuarioConta(UsuarioContaRegistradoEvent usuarioContaRegistradoEvent)
        {
            return await _busEvent.RequestAsync<UsuarioContaRegistradoEvent, UsuarioContaRegistradoEvent>(usuarioContaRegistradoEvent, TimeSpan.FromSeconds(15));
        }
    }
}