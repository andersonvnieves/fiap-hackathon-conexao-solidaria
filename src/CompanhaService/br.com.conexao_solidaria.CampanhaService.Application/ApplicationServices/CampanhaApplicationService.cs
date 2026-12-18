using br.com.conexao_solidaria.CampanhaService.Application.DTOs;
using br.com.conexao_solidaria.CampanhaService.Domain.Aggregates;
using br.com.conexao_solidaria.CampanhaService.Domain.Common;
using br.com.conexao_solidaria.CampanhaService.Domain.Enums;
using br.com.conexao_solidaria.CampanhaService.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace br.com.conexao_solidaria.CampanhaService.Application.ApplicationServices;

public class CampanhaApplicationService
{
    private readonly ICampanhaRepository _campanhaRepository;
    private readonly ILogger<CampanhaApplicationService> _logger;
    
    public CampanhaApplicationService(
        ICampanhaRepository  campanhaRepository,
        ILogger<CampanhaApplicationService> logger)
    {
        _campanhaRepository = campanhaRepository;
        _logger = logger;
    }

    public async Task<Resultado<CampanhaResponse>> CriarCampanhaAsync(CriarCampanhaRequest request, CancellationToken ct =  default)
    {
        var erros = new List<Erro>();

        var resultadoCriarCampanha = Campanha.Criar(
            request.Titulo,
            request.Descricao,
            request.DataInicio,
            request.DataFim,
            request.MetaFinanceira);
        
        if (!resultadoCriarCampanha.EhSucesso)
            erros.AddRange(resultadoCriarCampanha.Erros);
        
        if (erros.Any())
        {
            return Resultado<CampanhaResponse>.Falha(erros);
        }

        try
        {
            await _campanhaRepository.AdicionarAsync(resultadoCriarCampanha.Valor, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            erros.Add(new Erro("", "Erro ao criar campanha."));
        }

        if (erros.Any())
        {
            return Resultado<CampanhaResponse>.Falha(erros);
        }
        
        return Resultado<CampanhaResponse>.Sucesso(new CampanhaResponse() { 
            Id = resultadoCriarCampanha.Valor.Id,
            Titulo = resultadoCriarCampanha.Valor.Titulo,
            Descricao = resultadoCriarCampanha.Valor.Descricao,
            DataInicio = resultadoCriarCampanha.Valor.DataInicio,
            DataFim = resultadoCriarCampanha.Valor.DataFim,
            MetaFinanceira = resultadoCriarCampanha.Valor.MetaFinanceira
        });
    }
    
    public async Task<Resultado<CampanhaResponse>> ObterCampanhaPorIdAsync(string campanhaId, CancellationToken ct =  default)
    {
        var resultado = Campanha.ValidarCampanhaId(campanhaId);
        if (!resultado.EhSucesso)
        {
            return Resultado<CampanhaResponse>.Falha(resultado.Erros);
        }

        try
        {
            var usuario = await _campanhaRepository.ObterPorIdAsync(resultado.Valor, ct);
            return Resultado<CampanhaResponse>.Sucesso(new CampanhaResponse()
            {
                
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return Resultado<CampanhaResponse>.Falha(new Erro("", "Erro ao recuperar campanha."));
        }            
    }

    public async Task<Resultado<List<CampanhaResponse>>> ListarCampanhasAsync(ListarCampanhasRequest request, CancellationToken ct =  default)
    {
        try
        {
            var resultado = new List<CampanhaResponse>();
            
            var campanhas = await _campanhaRepository.FiltrarAsync(
                request.Status,
                request.Busca,
                request.Pagina,
                request.TamanhoPagina,
                request.OrdenarPor,
                request.Descendente,
                ct);
            if (campanhas.Itens.Any())
            {
                foreach (var campanhasAtiva in campanhas.Itens)
                {
                    resultado.Add(new  CampanhaResponse()
                    {
                        Id = campanhasAtiva.Id,
                        Titulo = campanhasAtiva.Titulo,
                        Descricao = campanhasAtiva.Descricao,
                        DataInicio = campanhasAtiva.DataInicio,
                        DataFim = campanhasAtiva.DataFim,
                        MetaFinanceira = campanhasAtiva.MetaFinanceira,
                        Status = campanhasAtiva.Status,
                        ValorTotalAcompanhado = 0
                    });
                }
            }
            return Resultado<List<CampanhaResponse>>.Sucesso(resultado);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return Resultado<List<CampanhaResponse>>.Falha(new Erro("", "Erro ao listar campanhas."));
        }
    }

    public async Task<Resultado<List<CampanhaResponse>>> ListarCampanhasAtivasAsync(PaginacaoRequest request, CancellationToken ct =  default)
    {
        try
        {
            var resultado = new List<CampanhaResponse>();

            var campanhasAtivas = await _campanhaRepository.FiltrarAsync(
                StatusCampanha.Ativa,
                string.Empty,
                request.Pagina,
                request.TamanhoPagina,
                request.OrdenarPor,
                request.Descendente,
                ct);
            if (campanhasAtivas.Itens.Any())
            {
                foreach (var campanhasAtiva in campanhasAtivas.Itens)
                {
                    resultado.Add(new  CampanhaResponse()
                    {
                        Id = campanhasAtiva.Id,
                        Titulo = campanhasAtiva.Titulo,
                        Descricao = campanhasAtiva.Descricao,
                        DataInicio = campanhasAtiva.DataInicio,
                        DataFim = campanhasAtiva.DataFim,
                        MetaFinanceira = campanhasAtiva.MetaFinanceira,
                        Status = campanhasAtiva.Status,
                        ValorTotalAcompanhado = 0
                    });
                }
            }
            return Resultado<List<CampanhaResponse>>.Sucesso(resultado);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return Resultado<List<CampanhaResponse>>.Falha(new Erro("", "Erro ao listar campanhas."));
        }
    }
}