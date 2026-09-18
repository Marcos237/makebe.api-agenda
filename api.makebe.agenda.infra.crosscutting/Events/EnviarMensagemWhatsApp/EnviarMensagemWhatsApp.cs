namespace Makebe.Chatbot.Application.Contracts
{
    public class EnviarMensagemWhatsApp
    {
        public string Telefone { get; set; } = string.Empty;
        public string Mensagem { get; set; } = string.Empty;
    }
}