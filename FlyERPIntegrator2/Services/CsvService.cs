using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using FlyERPIntegrador.Models;

namespace FlyERPIntegrador.Services
{
    public static class CsvService
    {
        private static CsvConfiguration Config() => new(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            MissingFieldFound = null,
            BadDataFound = null,
            TrimOptions = TrimOptions.Trim
        };

        public static List<PessoaCSV> LerPessoas(string path) => Ler<PessoaCSV>(path);
        public static List<ContratoCSV> LerContratos(string path) => Ler<ContratoCSV>(path);
        public static List<ContaPagarCSV> LerContasPagar(string path) => Ler<ContaPagarCSV>(path);
        public static List<ContaReceberCSV> LerContasReceber(string path) => Ler<ContaReceberCSV>(path);

        private static List<T> Ler<T>(string path)
        {
            using var reader = new StreamReader(path, System.Text.Encoding.UTF8);
            using var csv = new CsvReader(reader, Config());
            return csv.GetRecords<T>().ToList();
        }

        public static void GerarTemplate(string tipo, string destino)
        {
            var linhas = tipo switch
            {
                "pessoas" => new[]
                {
                    "nome,cpf_cnpj,tipo,email,telefone,celular,cep,logradouro,numero,complemento,bairro,cidade,estado,nome_fantasia,inscricao_estadual,cliente,fornecedor",
                    "João Silva,123.456.789-00,F,joao@email.com,(49)99999-9999,(49)98888-8888,89800-000,Rua das Flores,100,,Centro,Chapecó,SC,,,S,N"
                },
                "contratos" => new[]
                {
                    "numero,cpf_cnpj_cliente,descricao,valor,data_inicio,data_fim,dia_vencimento,periodicidade,status,observacao",
                    "001,123.456.789-00,Contrato de Serviço,1500.00,2024-01-01,2024-12-31,10,MENSAL,ATIVO,"
                },
                "contas_pagar" => new[]
                {
                    "descricao,cpf_cnpj_fornecedor,valor,data_vencimento,data_competencia,categoria,centro_custo,numero_documento,observacao,status",
                    "Aluguel,12.345.678/0001-90,2000.00,2024-01-10,2024-01-01,Despesas Fixas,,NF-001,,ABERTO"
                },
                "contas_receber" => new[]
                {
                    "descricao,cpf_cnpj_cliente,valor,data_vencimento,data_competencia,categoria,centro_custo,numero_documento,observacao,status",
                    "Mensalidade Jan,123.456.789-00,500.00,2024-01-10,2024-01-01,Receitas,,REC-001,,ABERTO"
                },
                _ => Array.Empty<string>()
            };
            File.WriteAllLines(destino, linhas, System.Text.Encoding.UTF8);
        }

        public static void ExportarLog(string destino, IEnumerable<SendResult> resultados)
        {
            var lines = new List<string> { "Linha,Sucesso,Identificador,Mensagem" };
            foreach (var r in resultados)
                lines.Add($"{r.Linha},{r.Sucesso},\"{r.Identificador.Replace("\"", "\"\"")}\",\"{r.Mensagem.Replace("\"", "\"\"")}\"");
            File.WriteAllLines(destino, lines, System.Text.Encoding.UTF8);
        }
    }
}
