namespace br.com.conexao_solidariaa.SPA.ViewModels
{
    public record CampanhaViewModel(Guid Id, 
        string Titulo, 
        string Descricao, 
        DateOnly dataInicio, 
        DateOnly dataFim, 
        decimal metaFinanceira, 
        decimal arrecadado);
}
