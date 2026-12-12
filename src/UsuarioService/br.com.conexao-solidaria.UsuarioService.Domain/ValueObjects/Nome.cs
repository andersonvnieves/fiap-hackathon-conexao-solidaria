using br.com.conexao_solidaria.UsuarioService.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace br.com.conexao_solidaria.UsuarioService.Domain.ValueObjects
{
    public sealed record Nome
    {
        #region Construtores
        private Nome()
        {
            PrimeiroNome = string.Empty;
            Sobrenome = string.Empty;
        }
        private Nome(string primeiroNome, string sobrenome)
        {
            PrimeiroNome = primeiroNome;
            Sobrenome = sobrenome;
        }
        #endregion

        public string PrimeiroNome { get; init; }
        public string Sobrenome { get; init; }

        public string NomeCompelto => $"{PrimeiroNome} {Sobrenome}";

        public static Resultado<Nome> Criar(string primeiroNome, string sobrenome)
        {
            var erros = new List<Erro>();

            if (string.IsNullOrWhiteSpace(primeiroNome))
                erros.Add(new Erro("","Primeiro Nome é obrigatório."));

            if (string.IsNullOrWhiteSpace(sobrenome))
                erros.Add(new Erro("", "Sobrenome é obrigatório."));

            if (erros.Any())
                return Resultado<Nome>.Falha(erros);

            return Resultado<Nome>.Sucesso(new Nome(primeiroNome, sobrenome));
        }
    }
}
