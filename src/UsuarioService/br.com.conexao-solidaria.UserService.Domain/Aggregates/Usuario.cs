using br.com.conexao_solidaria.UserService.Domain.Common;
using br.com.conexao_solidaria.UserService.Domain.Enums;
using br.com.conexao_solidaria.UserService.Domain.ValueObjects;

namespace br.com.conexao_solidaria.UserService.Domain.Aggregates
{
    public class Usuario
    {
        #region  Construtores
        private Usuario()
        {
            Id = Guid.Empty;
            Nome = null;
            Email = null;
            Cpf = null;
            StatusContaUsuario = null;
            IdentityId = string.Empty;
            DataCriacao = null;
            UsuarioRole = null;
        }
        private Usuario(Guid id, 
            Nome nome, 
            Email email, 
            Cpf cpf, 
            StatusContaUsuario statusContaUsuario, 
            string identityId, 
            DateTime dataCriacao, 
            UsuarioRole usuarioRole)
        {
            Id = id;
            Nome = nome;
            Email = email;
            Cpf = cpf;
            StatusContaUsuario = statusContaUsuario;
            IdentityId = identityId;
            DataCriacao = dataCriacao;
            UsuarioRole = usuarioRole;
        }

        #endregion

        public Guid Id { get; init; }
        public Nome? Nome { get; init; }
        public Email? Email { get; init; }
        public Cpf? Cpf { get; init; }
        public StatusContaUsuario? StatusContaUsuario { get; init; }
        public String IdentityId { get; init; }
        public DateTime? DataCriacao { get; init; }
        public UsuarioRole? UsuarioRole { get; init; }

        public static Resultado<Usuario> Criar(Guid id, 
            Nome nome, 
            Email email, 
            Cpf cpf, 
            StatusContaUsuario statusContaUsuario, 
            string identityId, 
            DateTime dataCriacao, 
            UsuarioRole usuarioRole)
        {
            var erros = new List<Erro>();

            if (erros.Any())
                return Resultado<Usuario>.Falha(erros);

            return Resultado<Usuario>.Sucesso(new Usuario(id, 
                nome, 
                email, 
                cpf, 
                statusContaUsuario, 
                identityId, 
                dataCriacao, 
                usuarioRole));
        }
    }
}
