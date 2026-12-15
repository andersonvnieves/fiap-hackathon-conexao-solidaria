using br.com.conexao_solidaria.UsuarioService.Domain.Common;

namespace br.com.conexao_solidaria.UsuarioService.Domain.ValueObjects
{
    public sealed record Cpf
    {
        private const int TAMANHO_CPF = 11;

        #region Construtores
        private Cpf() => Numero = string.Empty;
        private Cpf(string numero) => Numero = numero;
        #endregion

        public string Numero { get; init; }
                
        public static Resultado<Cpf> Criar(string numero)
        {
            var erros = new List<Erro>();

            if (string.IsNullOrWhiteSpace(numero))
                return Resultado<Cpf>.Falha(new Erro("", "CPF é Obrigatório"));
            
            if(!long.TryParse(numero, out long parseResult))
                erros.Add(new Erro("", "CPF deve conter apenas números."));            

            if (numero.Length != TAMANHO_CPF)
                erros.Add(new Erro("", "CPF com tamanho inválido."));

            if (!erros.Any() && !DigitosVerificadoresValidos(numero))
                erros.Add(new Erro("", "Número de CPF inválido."));

            if (erros.Any())
                return Resultado<Cpf>.Falha(erros);

            return Resultado<Cpf>.Sucesso(new Cpf(numero));
        }

        private static bool DigitosVerificadoresValidos(string cpf)
        {
            int primeiraSoma = 0;
            for(int i = 0; i < 9; i++)
                primeiraSoma += (cpf[i] - '0') * (10 - i);

            int primeiroResto = primeiraSoma % 11;
            int primeiroDigito = primeiroResto < 2 ? 0 : 11 - primeiroResto;
            if ((cpf[9] - '0') != primeiroDigito)
                return false;

            int segundaSoma = 0;
            for (int i = 0; i < 10; i++)
                segundaSoma += (cpf[i] - '0') * (11 - i);

            int segundoResto = segundaSoma % 11;
            int segundoDigito = segundoResto < 2 ? 0 : 11 - segundoResto;
            return (cpf[10] - '0') == segundoDigito;
        }
    }
}
