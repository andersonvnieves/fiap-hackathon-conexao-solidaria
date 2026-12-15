using br.com.conexao_solidaria.UsuarioService.Application.Abstractions;
using br.com.conexao_solidaria.UsuarioService.Application.DTOs;
using br.com.conexao_solidaria.UsuarioService.Domain.Aggregates;
using br.com.conexao_solidaria.UsuarioService.Domain.Common;
using br.com.conexao_solidaria.UsuarioService.Domain.Enums;
using br.com.conexao_solidaria.UsuarioService.Domain.Repositories;
using br.com.conexao_solidaria.UsuarioService.Domain.ValueObjects;
using Microsoft.Extensions.Logging;

namespace br.com.conexao_solidaria.UsuarioService.Application.ApplicationService;

public class AuthApplicationService
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly ILogger<AuthApplicationService> _logger;
    private readonly IIdentityService _identityService;
    private readonly ITokenService _tokenService;
    private readonly IUnitOfWork _unitOfWork;

    
    public AuthApplicationService(IUsuarioRepository usuarioRepository,
        ILogger<AuthApplicationService> logger,
        IIdentityService identityService,
        ITokenService tokenService,
        IUnitOfWork unitOfWork)
    {
        _usuarioRepository = usuarioRepository;
        _logger = logger;
        _identityService = identityService;
        _tokenService = tokenService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Resultado<UsuarioResponse>> SignUpAsync(SignUpRequest request, CancellationToken ct)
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

        var resultadoCriarUsuario = Usuario.Criar(
            resultadoCriarNome.Valor!,
            resultadoCriarEmail.Valor!,
            resultadoCriarCpf.Valor!,
            null,
            PerfilContaUsuario.Doador);
        if (!resultadoCriarUsuario.EhSucesso)
            erros.AddRange(resultadoCriarUsuario.Erros);
        if (erros.Any())
        {
            return Resultado<UsuarioResponse>.Falha(erros);
        }

        var usuario = resultadoCriarUsuario.Valor!;

        try
        {
            await _unitOfWork.BeginTransactionAsync(ct);
            var identityUserId = await _identityService.CriarUsuarioAsync(request.Email, request.Senha, PerfilContaUsuario.Doador.ToString());
            var resultadoAtribuirIdentityId = usuario.AtribuirIdentityId(identityUserId);
            if (!resultadoAtribuirIdentityId.EhSucesso)
            {
                await _unitOfWork.RollbackAsync(ct);
                return Resultado<UsuarioResponse>.Falha(resultadoAtribuirIdentityId.Erros);
            }

            usuario = resultadoAtribuirIdentityId.Valor!;
            await _usuarioRepository.AdicionarAsync(usuario, ct);
            await _unitOfWork.CommitAsync(ct);
        }
        catch (Exception ex)
        {
            try
            {
                await _unitOfWork.RollbackAsync(ct);
            }
            catch (Exception rollbackEx)
            {
                _logger.LogError(rollbackEx, "Erro ao realizar rollback da transação.");
            }

            _logger.LogError(ex, ex.Message);
            erros.Add(new Erro("", "Erro ao criar usuário."));
        }

        if (erros.Any())
        {
            return Resultado<UsuarioResponse>.Falha(erros);
        }
        
        return Resultado<UsuarioResponse>.Sucesso(new UsuarioResponse() { 
            Id = usuario.Id,
            Nome = usuario.Nome.NomeCompelto,
            Email = usuario.Email.Valor,
            Cpf = usuario.Cpf.Numero
        });
    }
    
    public async Task<Resultado<SignInResponse>> SignInAsync(SignInRequest request, CancellationToken ct)
    {
        var token = String.Empty;
        var erros = new List<Erro>();
                
        if (string.IsNullOrEmpty(request.Senha))
            erros.Add(new Erro("", "Senha não pode ser vazia."));

        var resultadoCriarEmail = Email.Criar(request.Email);
        if (!resultadoCriarEmail.EhSucesso)
            erros.AddRange(resultadoCriarEmail.Erros);

        if (!erros.Any())
        {
            try
            {
                var identityUserId = await _identityService.AutenticarUsuarioAsync(resultadoCriarEmail.Valor.Valor, request.Senha);
                var usuario = await _usuarioRepository.ObterPorIdentityIdAsync(identityUserId);
                token = await _tokenService.GerarTokenAsync(usuario);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                erros.Add(new Erro("", "Erro ao autenticar usuário."));
            }
        }

        if (erros.Any())
        {
            return Resultado<SignInResponse>.Falha(erros);
        }

        return Resultado<SignInResponse>.Sucesso(new SignInResponse() { Token = token });
    }
}