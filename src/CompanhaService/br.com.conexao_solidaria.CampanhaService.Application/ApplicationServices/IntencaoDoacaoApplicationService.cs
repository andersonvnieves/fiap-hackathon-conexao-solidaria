using br.com.conexao_solidaria.CampanhaService.Application.Abstractions;
using br.com.conexao_solidaria.CampanhaService.Application.DTOs;
using br.com.conexao_solidaria.CampanhaService.Domain.Aggregates;
using br.com.conexao_solidaria.CampanhaService.Domain.Common;
using br.com.conexao_solidaria.CampanhaService.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace br.com.conexao_solidaria.CampanhaService.Application.ApplicationServices;

public class IntencaoDoacaoApplicationService
{
    private readonly IIntencaoDoacaoRepository _intencaoDoacaoRepository;
    private readonly ICampanhaRepository _campanhaRepository;
    private readonly ICurrentUser _currentUser;
    private readonly ILogger<CampanhaApplicationService> _logger;

    public IntencaoDoacaoApplicationService(
        IIntencaoDoacaoRepository intencaoDoacaoRepository,
        ICampanhaRepository campanhaRepository,
        ICurrentUser currentUser,
        ILogger<CampanhaApplicationService> logger)
    {
        _intencaoDoacaoRepository = intencaoDoacaoRepository;
        _campanhaRepository = campanhaRepository;
        _currentUser = currentUser;
        _logger = logger;
    }
    
    public async Task<Resultado<IntencaoDoacaoResponse>> CriarIntencaoDoacaoAsync(CriarIntencaoDoacaoRequest request, CancellationToken ct =  default)
    {
        var erros = new List<Erro>();
        var intencaoDoacao = new  IntencaoDoacao();
        
        var resultadoValidarCampanhaId = Campanha.ValidarCampanhaId(request.IdCampanha);
        if (!resultadoValidarCampanhaId.EhSucesso)
            erros.AddRange(resultadoValidarCampanhaId.Erros);

        try
        {
            var campanha = await _campanhaRepository.ObterPorIdAsync(resultadoValidarCampanhaId.Valor, ct);
            if (campanha == null)
                return Resultado<IntencaoDoacaoResponse>.Falha(new Erro("", "Campanha não encontrada."));

            var resultadoValidarRecebimentoDoacao = campanha.ValidarRecebimentoDoacao();
            if (!resultadoValidarRecebimentoDoacao.EhSucesso)
                return Resultado<IntencaoDoacaoResponse>.Falha(resultadoValidarRecebimentoDoacao.Erros);
            
            var idempotencykey = Guid.Parse(request.IdempotencyKey);
            
            var resultadoCriarIntencaoDoacao = IntencaoDoacao.Criar(
                resultadoValidarCampanhaId.Valor,
                idempotencykey,
                _currentUser.UserId,
                request.ValorDoacao);
            if (!resultadoCriarIntencaoDoacao.EhSucesso)
                erros.AddRange(resultadoCriarIntencaoDoacao.Erros);
        
            if (erros.Any())
            {
                return Resultado<IntencaoDoacaoResponse>.Falha(erros);
            }
            await _intencaoDoacaoRepository.AdicionarAsync(resultadoCriarIntencaoDoacao.Valor, ct);
            intencaoDoacao = resultadoCriarIntencaoDoacao.Valor;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            erros.Add(new Erro("", "Erro ao registrar intenção de doação."));
        }

        if (erros.Any())
        {
            return Resultado<IntencaoDoacaoResponse>.Falha(erros);
        }
        
        return Resultado<IntencaoDoacaoResponse>.Sucesso(new IntencaoDoacaoResponse() { 
            Id = intencaoDoacao.Id,
            IdCampanha = intencaoDoacao.IdCampanha,
            IdDoador =  intencaoDoacao.IdDoador,
            ValorDoacao = intencaoDoacao.ValorDoacao,
            Timestamp = intencaoDoacao.Timestamp,
        });
    }
}