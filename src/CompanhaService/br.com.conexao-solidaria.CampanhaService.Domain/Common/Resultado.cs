namespace br.com.conexao_solidaria.CampanhaService.Domain.Common;

public sealed record Resultado<T> where T : notnull
{
    public T? Valor { get; init; }
    public IReadOnlyList<Erro> Erros { get; init; } = [];
    public bool EhSucesso => Erros.Count == 0 && Valor is not null;

    private Resultado() { }

    public static Resultado<T> Sucesso(T valor) {
        ArgumentNullException.ThrowIfNull(valor);
        return new() { Valor = valor };
    }

    public static Resultado<T> Falha(params Erro[] erros) => 
        erros.Length == 0 
            ? throw new ArgumentException("Informe ao menos um erro.", nameof(erros))
            : new () {Erros = erros };

    public static Resultado<T> Falha(IEnumerable<Erro> erros) =>
        !erros.Any()
            ? throw new ArgumentException("Informe ao menos um erro.", nameof(erros))
            : new() { Erros = erros.ToList() };
}

public sealed record Resultado
{
    public IReadOnlyList<Erro> Erros { get; init; } = [];
    public bool EhSucesso => Erros.Count == 0;

    private Resultado() { }

    public static Resultado Sucesso() => new();

    public static Resultado Falha(params Erro[] erros) => 
        erros.Length == 0 
            ? throw new ArgumentException("Informe ao menos um erro.", nameof(erros))
            : new () {Erros = erros };

    public static Resultado Falha(IEnumerable<Erro> erros) =>
        !erros.Any()
            ? throw new ArgumentException("Informe ao menos um erro.", nameof(erros))
            : new() { Erros = erros.ToList() };
}