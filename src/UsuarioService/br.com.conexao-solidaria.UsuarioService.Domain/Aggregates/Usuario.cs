using br.com.conexao_solidaria.UsuarioService.Domain.Common;
using br.com.conexao_solidaria.UsuarioService.Domain.Enums;
using br.com.conexao_solidaria.UsuarioService.Domain.ValueObjects;

namespace br.com.conexao_solidaria.UsuarioService.Domain.Aggregates
{
    public class Usuario
    {
        #region Construtores
        private Usuario() { }

        private Usuario(
            Guid id,
            Nome nome,
            Email email,
            Cpf cpf,
            StatusContaUsuario statusContaUsuario,
            string identityId,
            DateTime dataCriacao,
            PerfilContaUsuario usuarioRole)
        {
            Id = id;
            Nome = nome;
            Email = email;
            Cpf = cpf;
            Status = statusContaUsuario;
            IdentityId = identityId;
            DataCriacao = dataCriacao;
            PerfilContaUsuario = usuarioRole;
        }
        #endregion

        public Guid Id { get; init; }
        public Nome Nome { get; init; }
        public Email Email { get; init; }
        public Cpf Cpf { get; init; }
        public StatusContaUsuario? Status { get; init; }
        public string IdentityId { get; private set; }
        public DateTime? DataCriacao { get; init; }
        public PerfilContaUsuario? PerfilContaUsuario { get; init; }

        public static Resultado<Usuario> Criar(
            Nome nome,
            Email email,
            Cpf cpf,
            string? identityId,
            PerfilContaUsuario perfilContaUsuario)
        {
            var erros = new List<Erro>();

            if (nome is null)
                erros.Add(new Erro("Usuario.Nome", "Nome não pode ser nulo."));

            if (email is null)
                erros.Add(new Erro("Usuario.Email", "Email não pode ser nulo."));

            if (cpf is null)
                erros.Add(new Erro("Usuario.Cpf", "Cpf não pode ser nulo."));

            if(identityId is not null)
            {
                Guid identityIdGuid;
                if (!Guid.TryParse(identityId, out identityIdGuid))
                {
                    erros.Add(new Erro("Usuario.IdentityId", "O IdentityId não é válido."));
                }
            }
          
            if (erros.Any())
                return Resultado<Usuario>.Falha(erros);

            return Resultado<Usuario>.Sucesso(new Usuario(
                Guid.NewGuid(),
                nome,
                email,
                cpf,
                StatusContaUsuario.Ativo,
                identityId ?? string.Empty,
                DateTime.Now,
                perfilContaUsuario));
        }

        public Resultado<Usuario> AtribuirIdentityId(string identityId)
        {
            var erros = new List<Erro>();

            if (!string.IsNullOrWhiteSpace(IdentityId))
            {
                return Resultado<Usuario>.Falha(new Erro("Usuario.IdentityId", "O IdentityId já foi atribuído a este usuário e não pode ser alterado."));
            }

            if (string.IsNullOrWhiteSpace(identityId))
            {
                erros.Add(new Erro("Usuario.IdentityId", "O IdentityId informado não pode ser vazio."));
            }

            Guid identityIdGuid;
            if (!Guid.TryParse(identityId, out identityIdGuid))
            {
                erros.Add(new Erro("Usuario.IdentityId", "O IdentityId não é válido."));
            }

            if (erros.Any())
                return Resultado<Usuario>.Falha(erros);

            IdentityId = identityId.Trim();
            return Resultado<Usuario>.Sucesso(this);
        }        

        public static Resultado<Guid> ValidarUsuarioId(string usuarioId)
        {
            var erros = new List<Erro>();
            var usuarioGuid = Guid.Empty;

            if (string.IsNullOrWhiteSpace(usuarioId))
            {
                erros.Add(new Erro("Usuario.Id", "Nenhum UsuarioId informado."));
            }

            if (!Guid.TryParse(usuarioId, out usuarioGuid))
            {
                erros.Add(new Erro("Usuario.Id", "O UsuarioId não é válido."));
            }

            if (erros.Any())
                return Resultado<Guid>.Falha(erros);

            return Resultado<Guid>.Sucesso(usuarioGuid);
        }
    }
}