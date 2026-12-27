namespace PedidoFacil.Application.Common.Responses
{
    public static class RespostaMensagem
    {
        public static string ClienteNaoEncontrado { get; } = "Cliente não encontrado.";
        public static string ClienteCriadoComSucesso { get; } = "Cliente criado com sucesso.";
        public static string EmailJaCadastrado { get; } = "E-mail já cadastrado.";
        public static string SenhasNaoConferem { get; } = "As senhas não conferem.";
        public static string EmailOuSenhaInvalido { get; } = "E-mail ou senha inválidos.";
        public static string LoginRealizadoComSucesso { get; } = "Login realizado com sucesso.";
        public static string RefreshTokenExpiradoOuInvalido { get; } = "Refresh Token não encontrado ou expirado.";
        public static string CategoriaComNomeJaCadastrado { get; } = "Já existe uma categoria cadastrada com esse nome.";
        public static string CategoriaComPosicaoJaCadastrada { get; } = "Já existe uma categoria cadastrada com " +
            "essa posição.";
        public static string CategoriaNaoEncontrada { get; } = "Nenhuma categoria encontrada.";
        public static string CategoriasRetornadasComSucesso { get; } = "Categorias obtidas com sucesso.";
        public static string CategoriaLocalizadaComSucesso { get; } = "Categoria localizada com sucesso.";
        public static string CategoriaCadastradaComSucesso { get; } = "Categoria cadastrada com sucesso.";
        public static string CategoriaAtualizadaComSucesso { get; } = "Categoria atualizada com sucesso.";
        public static string IdCategoriaAusenteNaUrl { get; } = "O ID da categoria não foi informado na URL.";
        public static string UsuarioSemPermissaoParaAcessar { get; } = "Você não tem permissão para acessar este recurso.";
        public static string UsuarioSemPermissaoParaEditar { get; } = "Você não tem permissão para editar este recurso.";
        public static string UsuarioSemPermissaoParaExcluir { get; } = "Você não tem permissão para excluir este recurso.";
        public static string CategoriaExcluidaComSucesso { get; } = "Categoria excluída com sucesso.";
        public static string FormatoImagemInvalido { get; } = "Formato de imagem não permitido. Use JPEG, PNG ou WebP.";
        public static string ImagemNaoEnviada { get; } = "A imagem não foi informada. Envie uma imagem no formato JPEG, " +
            "PNG ou WebP.";
        public static string ProdutoCadastradoComSucesso { get; } = "Produto cadastrado com sucesso.";
        public static string IdProdutoAusenteNaUrl { get; } = "O ID do produto não foi informado na URL.";
        public static string ProdutoNaoEncontrado { get; } = "Produto não localizado. Verifique se o ID está correto.";
        public static string ProdutosRetornadoComSucesso { get; } = "Produto retornado com sucesso.";
        public static string TamanhoImagem { get; } = "O arquivo deve ter no máximo 5 MB.";
        public static string AtualizadoComSucesso { get; } = "Produto atualizado com sucesso.";
        public static string ExcluidoComSucesso { get; } = "Produto excluído com sucesso.";
        public static string SenhaAtualIncorreta { get; } = "A senha é inválida. Informe a senha correta.";
        public static string NovaSenhaIgualAtual { get; } = "A nova senha deve ser diferente da senha atual.";
        public static string CardapioListadoComSucesso { get; } = "Cardápio listado com sucesso.";
        public static string ProdutosDoPedidoNaoEncontrados { get; } = "Um ou mais produtos informados no pedido " +
            "não foram encontrados.";
        public static string PedidoCriadoComSucesso { get; } = "Pedido criado com sucesso.";
        public static string PedidosNaoEncontrados { get; } = "Nenhum pedido encontrado.";
        public static string PedidosEncontradosComSucesso { get; } = "Pedidos encontrados com sucesso.";
        public static string PedidoEncontradoComSucesso { get; } = "Pedido encontrado com sucesso.";
        public static string AcessoNegadoAoPedido { get; } = "Você não tem permissão para acessar este pedido.";
        public static string ApenasPedidosPendentesPodemSerCancelados { get; } = "Só é possível cancelar pedidos " +
            "pendentes.";
        public static string PedidoCanceladoComSucesso { get; } = "Pedido cancelado com sucesso.";
        public static string IdPedidoNaoInformadoNaUrl { get; } = "O ID do pedido não foi informado na URL.";
        public static string CheckoutCriadoComSucesso { get; } = "Checkout criado com sucesso.";
        public static string PedidoNaoPodeSerPago { get; } = "Este pedido não está disponível para pagamento.";
    }
}
