using System;
using System.IO;

namespace SistemaDeGerenciamento2_0.Class
{
    public class LogConexaoBanco
    {
        public static void EscreverArquivoDeLogStringConexaoBanco(string _dadosConexao)
        {
            var caminhoLog = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "LogConexaoBanco.txt");

            StreamWriter sw = new StreamWriter(caminhoLog);
            sw.WriteLine(_dadosConexao);
            sw.Close();
        }
    }
}