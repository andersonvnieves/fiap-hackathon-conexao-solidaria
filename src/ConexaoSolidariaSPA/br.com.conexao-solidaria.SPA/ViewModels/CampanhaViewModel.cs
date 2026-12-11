namespace br.com.conexao_solidariaa.SPA.ViewModels
{
    public record CampanhaViewModel(Guid Id, 
        string Titulo, 
        string Descricao, 
        DateOnly DataInicio, 
        DateOnly DataFim, 
        decimal MetaFinanceira, 
        decimal Arrecadado,
        string Status);
}
