namespace PedidoFacil.Application.Exceptions
{
    public class WebhookInvalidoException : Exception
    {
        public WebhookInvalidoException(string mensagem, Exception? inner = null) : base(mensagem, inner) { }
    }
}
