using System.Text.Json.Serialization;

namespace PedidoFacil.Domain.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum StatusPagamento
    {
        [JsonStringEnumMemberName("Pendente")]
        Pendente,

        [JsonStringEnumMemberName("Pago")]
        Pago,

        [JsonStringEnumMemberName("Estornado")]
        Estornado
    }
}
