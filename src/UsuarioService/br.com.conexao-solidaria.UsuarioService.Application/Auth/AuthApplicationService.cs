using br.com.conexao_solidaria.UsuarioService.Domain.Aggregates;
using br.com.conexao_solidaria.UsuarioService.Domain.Common;
using br.com.conexao_solidaria.UsuarioService.Domain.Enums;
using br.com.conexao_solidaria.UsuarioService.Domain.Repositories;
using br.com.conexao_solidaria.UsuarioService.Domain.ValueObjects;
using Microsoft.Extensions.Logging;

namespace br.com.conexao_solidaria.UsuarioService.Application.Auth;

public class AuthApplicationService
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly ILogger<AuthApplicationService> _logger;

    
    public AuthApplicationService(IUsuarioRepository usuarioRepository,
        ILogger<AuthApplicationService> logger)
    {
        _usuarioRepository = usuarioRepository;
        _logger = logger;
    }

    public async Task<Resultado<SignUpResponse>> SignUpAsync(SignUpRequest request, CancellationToken ct)
    {
        var erros = new List<Erro>();
        
        var resultadoCriarNome = Nome.Criar(request.PrimeiroNome, request.Sobrenome);
        if (!resultadoCriarNome.EhSucesso)
            erros.AddRange(resultadoCriarNome.Erros);
        
        var resultadoCriarEmail = Email.Criar(request.Email);
        if (!resultadoCriarEmail.EhSucesso)
            erros.AddRange(resultadoCriarEmail.Erros);
        
        var resultadoCriarCpf = Cpf.Criar(request.Cpf);
        if (!resultadoCriarCpf.EhSucesso)
            erros.AddRange(resultadoCriarCpf.Erros);

        var resultadoCriarUsuario = Usuario.Criar(new Guid(),
            resultadoCriarNome.Valor,
            resultadoCriarEmail.Valor,
            resultadoCriarCpf.Valor,
            StatusContaUsuario.Ativo,
            "identity_id",
            DateTime.Now,
            PerfilContaUsuario.Doador);
        if (!resultadoCriarUsuario.EhSucesso)
            erros.AddRange(resultadoCriarUsuario.Erros);

        try
        {
            //TODO: Criar usuario do Identiy
            await _usuarioRepository.AdicionarAsync(resultadoCriarUsuario.Valor, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            erros.Add(new Erro("", "Erro ao criar usuário."));
        }

        if (erros.Any())
        {
            return Resultado<SignUpResponse>.Falha(erros);
        }
        
        return Resultado<SignUpResponse>.Sucesso(new SignUpResponse());
    }
    
    public async Task<Resultado<SignInResponse>> SignInAsync(SignInRequest request, CancellationToken ct)
    {
        throw new NotImplementedException();
    }
}