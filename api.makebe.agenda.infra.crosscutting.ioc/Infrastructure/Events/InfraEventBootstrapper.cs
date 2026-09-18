using api.makebe.agenda.applications.Consumers;
using api.makebe.agenda.infra.crosscutting.Entidades.Constants;
using api.makebe.agenda.infra.crosscutting.Events;
using api.makebe.agenda.infra.crosscutting.Events.Interfaces;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Mime;

namespace api.makebe.agenda.infra.crosscutting.ioc.Infrastructure.Events
{
    public static class InfraEventBootstrapper
    {
        private const ushort PrefetchCount = 4;
        private const int ConcurrentMessageLimit = 2;

        public static void InitializeInfraEventBootstrapper(
            this IServiceCollection services)
        {
            services.AddMassTransit(busConfigurator =>
            {
                busConfigurator.AddConsumer<LojasVitrinePublicadasConsumer>();
                busConfigurator.AddConsumer<ColaboradorProfissionalPublicadoConsumer>();
                busConfigurator.AddConsumer<ColaboradorPortifolioImagemPublicadoConsumer>();
                busConfigurator.AddConsumer<EnderecoLojaConsumer>();
                busConfigurator.AddConsumer<ColaboradorAgendamentoConsumer>();
                busConfigurator.AddConsumer<PeriodoDisponivelAgendamentoConsumer>();
                busConfigurator.AddConsumer<AgendamentoPersistidoConsumer>();
                busConfigurator.AddConsumer<MeusAgendamentosConsumer>();
                busConfigurator.AddConsumer<DesativarAgendamentoConsumer>();
                busConfigurator.AddConsumer<PesquisarVitrineConsumer>();

                busConfigurator.UsingRabbitMq((context, configuracao) =>
                {
                    var configuration =
                        context.GetRequiredService<IConfiguration>();

                    configuracao.DefaultContentType =
                        new ContentType("application/json");

                    configuracao.UseRawJsonDeserializer();

                    configuracao.Host(
                        new Uri(
                            configuration[RabbitMQConstant.HostName]
                            ?? throw new InvalidOperationException(
                                "RabbitMQ HostName não configurado.")),
                        host =>
                        {
                            host.Username(
                                configuration[RabbitMQConstant.User]
                                ?? throw new InvalidOperationException(
                                    "RabbitMQ User não configurado."));

                            host.Password(
                                configuration[RabbitMQConstant.Senha]
                                ?? throw new InvalidOperationException(
                                    "RabbitMQ Senha não configurada."));
                        });

                    ConfigureEndpoint<LojasVitrinePublicadasConsumer>(
                        configuracao,
                        context,
                        "lojas-vitrine-publicadas-queue");

                    ConfigureEndpoint<ColaboradorProfissionalPublicadoConsumer>(
                        configuracao,
                        context,
                        "colaborador-profissional-publicado-queue");

                    ConfigureEndpoint<ColaboradorPortifolioImagemPublicadoConsumer>(
                        configuracao,
                        context,
                        "colaborador-portifolio-imagem-publicado-queue");

                    ConfigureEndpoint<EnderecoLojaConsumer>(
                        configuracao,
                        context,
                        "endereco-loja-publicado-queue");

                    ConfigureEndpoint<ColaboradorAgendamentoConsumer>(
                        configuracao,
                        context,
                        "colaborador-agendamento-publicado-queue");

                    ConfigureEndpoint<PeriodoDisponivelAgendamentoConsumer>(
                        configuracao,
                        context,
                        "periodo-disponivel-agendamento-publicado-queue");

                    ConfigureEndpoint<AgendamentoPersistidoConsumer>(
                        configuracao,
                        context,
                        "agendamento-persistido-queue");

                    ConfigureEndpoint<MeusAgendamentosConsumer>(
                        configuracao,
                        context,
                        "meus-agendamentos-publicado-queue");

                    ConfigureEndpoint<DesativarAgendamentoConsumer>(
                        configuracao,
                        context,
                        "desativar-agendamento-queue");

                    ConfigureEndpoint<PesquisarVitrineConsumer>(
                        configuracao,
                        context,
                        "pesquisar-vitrine-queue");
                });
            });

            services.AddScoped<IBusEvent, BusEvent>();
        }

        private static void ConfigureEndpoint<TConsumer>(
            IRabbitMqBusFactoryConfigurator configuracao,
            IBusRegistrationContext context,
            string queueName)
            where TConsumer : class, IConsumer
        {
            configuracao.ReceiveEndpoint(queueName, endpoint =>
            {
                endpoint.PrefetchCount = PrefetchCount;
                endpoint.ConcurrentMessageLimit = ConcurrentMessageLimit;

                ConfigureRetry(endpoint);

                endpoint.ConfigureConsumer<TConsumer>(context);
            });
        }

        private static void ConfigureRetry(
            IRabbitMqReceiveEndpointConfigurator endpoint)
        {
            endpoint.UseMessageRetry(retry =>
            {
                retry.Immediate(2);
            });

            endpoint.UseDelayedRedelivery(redelivery =>
            {
                redelivery.Intervals(
                    TimeSpan.FromSeconds(30),
                    TimeSpan.FromMinutes(2),
                    TimeSpan.FromMinutes(5));
            });
        }
    }
}