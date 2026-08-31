using api.makebe.agenda.applications.Consumers;
using api.makebe.agenda.infra.crosscutting.Entidades.Constants;
using api.makebe.agenda.infra.crosscutting.Events;
using api.makebe.agenda.infra.crosscutting.Events.Interfaces;
using AgendamentoPersistenciaEvent;
using ColaboradorAgendamentoEvent;
using DesativarAgendamentoEvent;
using MassTransit;
using MeusAgendamentosEvent;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PesquisarVitrineEvent;
using PeriodoDisponivelAgendamentoEvent;
using System;
using System.Net.Mime;

namespace api.makebe.agenda.infra.crosscutting.ioc.Infrastructure.Events
{
    public static class InfraEventBootstrapper
    {
        private const ushort EndpointPrefetchCount = 4;
        private const int EndpointConcurrentMessageLimit = 2;
        private static readonly TimeSpan EndpointRetryInterval = TimeSpan.FromMinutes(1);
        private static readonly TimeSpan EndpointProcessingTimeout = TimeSpan.FromMinutes(1);
        private static readonly TimeSpan EndpointMessageTtl = TimeSpan.FromMinutes(5);

        public static void InitializeInfraEventBootstrapper(this IServiceCollection services)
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
                    var configuration = context.GetRequiredService<IConfiguration>();
                    configuracao.DefaultContentType = new ContentType("application/json");
                    configuracao.UseRawJsonDeserializer();

                    configuracao.Host(new Uri(configuration[RabbitMQConstant.HostName] ?? string.Empty), host =>
                    {
                        host.Username(configuration[RabbitMQConstant.User] ?? string.Empty);
                        host.Password(configuration[RabbitMQConstant.Senha] ?? string.Empty);
                    });

                    configuracao.ReceiveEndpoint("lojas-vitrine-publicadas-queue", e =>
                    {
                        ConfigureEndpointPolicies(e, "lojas-vitrine-publicadas-queue");
                        e.ConfigureConsumer<LojasVitrinePublicadasConsumer>(context);
                    });

                    configuracao.ReceiveEndpoint("colaborador-profissional-publicado-queue", e =>
                    {
                        ConfigureEndpointPolicies(e, "colaborador-profissional-publicado-queue");
                        e.ConfigureConsumer<ColaboradorProfissionalPublicadoConsumer>(context);
                    });

                    configuracao.ReceiveEndpoint("colaborador-portifolio-imagem-publicado-queue", e =>
                    {
                        ConfigureEndpointPolicies(e, "colaborador-portifolio-imagem-publicado-queue");
                        e.ConfigureConsumer<ColaboradorPortifolioImagemPublicadoConsumer>(context);
                    });

                    configuracao.ReceiveEndpoint("endereco-loja-publicado-queue", e =>
                    {
                        ConfigureEndpointPolicies(e, "endereco-loja-publicado-queue");
                        e.ConfigureConsumer<EnderecoLojaConsumer>(context);
                    });

                    configuracao.ReceiveEndpoint("colaborador-agendamento-publicado-queue", e =>
                    {
                        ConfigureEndpointPolicies(e, "colaborador-agendamento-publicado-queue");
                        e.ConfigureConsumer<ColaboradorAgendamentoConsumer>(context);
                    });

                    configuracao.ReceiveEndpoint("periodo-disponivel-agendamento-publicado-queue", e =>
                    {
                        ConfigureEndpointPolicies(e, "periodo-disponivel-agendamento-publicado-queue");
                        e.ConfigureConsumer<PeriodoDisponivelAgendamentoConsumer>(context);
                    });

                    configuracao.ReceiveEndpoint("agendamento-persistido-queue", e =>
                    {
                        ConfigureEndpointPolicies(e, "agendamento-persistido-queue");
                        e.ConfigureConsumer<AgendamentoPersistidoConsumer>(context);
                    });

                    configuracao.ReceiveEndpoint("meus-agendamentos-publicado-queue", e =>
                    {
                        ConfigureEndpointPolicies(e, "meus-agendamentos-publicado-queue");
                        e.ConfigureConsumer<MeusAgendamentosConsumer>(context);
                    });

                    configuracao.ReceiveEndpoint("desativar-agendamento-queue", e =>
                    {
                        ConfigureEndpointPolicies(e, "desativar-agendamento-queue");
                        e.ConfigureConsumer<DesativarAgendamentoConsumer>(context);
                    });

                    configuracao.ReceiveEndpoint("pesquisar-vitrine-queue", e =>
                    {
                        ConfigureEndpointPolicies(e, "pesquisar-vitrine-queue");
                        e.ConfigureConsumer<PesquisarVitrineConsumer>(context);
                    });
                });
            });
            services.AddScoped<IBusEvent, BusEvent>();
        }

        private static void ConfigureEndpointPolicies(IRabbitMqReceiveEndpointConfigurator endpointConfigurator, string queueName)
        {
            endpointConfigurator.PrefetchCount = EndpointPrefetchCount;
            endpointConfigurator.ConcurrentMessageLimit = EndpointConcurrentMessageLimit;

            endpointConfigurator.UseMessageRetry(retryConfigurator =>
            {
                retryConfigurator.Interval(1, EndpointRetryInterval);
            });

            endpointConfigurator.UseTimeout(timeoutConfigurator =>
            {
                timeoutConfigurator.Timeout = EndpointProcessingTimeout;
            });

            endpointConfigurator.SetQueueArgument("x-message-ttl", (int)EndpointMessageTtl.TotalMilliseconds);
            endpointConfigurator.SetQueueArgument("x-dead-letter-exchange", string.Empty);
            endpointConfigurator.SetQueueArgument("x-dead-letter-routing-key", BuildExpiredQueueName(queueName));
        }

        private static string BuildExpiredQueueName(string queueName)
        {
            return $"{queueName}-expired";
        }
    }
}
