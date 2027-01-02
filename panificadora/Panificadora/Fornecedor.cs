using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Panificadora
{
    public class Fornecedor
    {
        public int Id { get; set; }
        public string Nome { get; set; } = "";
        public string Contato { get; set; } = "";

        // Valida o nome obrigatório do fornecedor e o formato de telefone ou e-mail
        public List<string> Validar()
        {
            var erros = new List<string>();

            if (string.IsNullOrWhiteSpace(Nome))
                erros.Add("Informe o nome do fornecedor.");
            else if (Nome.Trim().Length > 100)
                erros.Add("O nome pode ter no máximo 100 caracteres.");

            string contato = (Contato ?? "").Trim();
            if (contato.Length == 0)
                erros.Add("Informe o contato (telefone ou e-mail).");
            else if (!EhEmail(contato) && !EhTelefone(contato))
                erros.Add("Contato inválido. Use um telefone com DDD, ex.: (67) 99999-1234, ou um e-mail, ex.: vendas@empresa.com.br");

            return erros;
        }

        public static bool EhEmail(string texto)
        {
            return Regex.IsMatch(texto, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        // Aceita telefones brasileiros com DDD: 10 dígitos (fixo) ou 11 dígitos (celular)
        public static bool EhTelefone(string texto)
        {
            if (Regex.IsMatch(texto, @"[^\d\s()\-+]")) return false;
            int digitos = texto.Count(char.IsDigit);
            return digitos == 10 || digitos == 11;
        }
    }
}
