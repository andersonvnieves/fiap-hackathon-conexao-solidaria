using br.com.conexao_solidaria.UsuarioService.Domain.Common;
using System.Net.Mail;

namespace br.com.conexao_solidaria.UsuarioService.Domain.ValueObjects
{
    public sealed record Email
    {
        #region Construtores
        private Email() => Valor = string.Empty;
        private Email(string valor) => Valor = valor;
        #endregion

        public string Valor { get; init; }

        public static Resultado<Email> Criar(string valor)
        {
            var erros = new List<Erro>();

            if (string.IsNullOrWhiteSpace(valor))
                return Resultado<Email>.Falha(new Erro("", "Email é Obrigatório"));

            if (valor.Length > 254)
                erros.Add(new Erro("", "Email pode conter no máximo 254 caracteres."));

            try
            {
                var validEmail = new MailAddress(valor);
            }
            catch (FormatException)
            {
                erros.Add(new Erro("", "Email com formato inválido."));
            }

            if (erros.Any())
                return Resultado<Email>.Falha(erros);

            return Resultado<Email>.Sucesso(new Email(valor));
        }
    }
}
