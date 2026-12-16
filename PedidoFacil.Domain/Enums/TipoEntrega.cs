using System.Text.Json.Serialization;

namespace PedidoFacil.Domain.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum TipoEntrega
    {
        [JsonStringEnumMemberName("Retirada")]
        RetiradaNoLocal,

        [JsonStringEnumMemberName("Entrega")]
        EntregaEmCasa
    }
}
