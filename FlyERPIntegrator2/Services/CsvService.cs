using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using FlyERPIntegrador.Models;

namespace FlyERPIntegrador.Services
{
    public static class CsvService
    {
        private static char DetectarDelimitador(string path)
        {
            var linha = File.ReadLines(path, System.Text.Encoding.UTF8).FirstOrDefault() ?? "";
            return linha.Count(c => c == ';') > linha.Count(c => c == ',') ? ';' : ',';
        }

        private static CsvConfiguration Config(char delimitador) => new(CultureInfo.InvariantCulture)
        {
            Delimiter = delimitador.ToString(),
            HasHeaderRecord = true,
            MissingFieldFound = null,
            BadDataFound = null,
            TrimOptions = TrimOptions.Trim
        };

        public static List<Dictionary<string, string>> LerCsv(string path)
        {
            var delimitador = DetectarDelimitador(path);
            using var reader = new StreamReader(path, System.Text.Encoding.UTF8);
            using var csv = new CsvReader(reader, Config(delimitador));

            csv.Read();
            csv.ReadHeader();
            var headers = csv.HeaderRecord!;

            var records = new List<Dictionary<string, string>>();
            while (csv.Read())
            {
                var row = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (var h in headers)
                    row[h] = csv.GetField(h) ?? "";
                records.Add(row);
            }
            return records;
        }

        public static void GerarTemplate(string tipo, string destino)
        {
            var linhas = tipo switch
            {
                "pessoas" => new[]
                {
                    "cnpj_cpf,razao_social_nome,nome_fantasia_apelido,email,telefone1,telefone2,endereco,numero,complemento,bairro,cidade,estado,cep,inscricao_estadual_RG,id_importacao",
                    ",João Silva,,joao@email.com,(49)99999-9999,,,,,Centro,Chapecó,SC,89800-000,,"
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

        public static void ExportarErros(string destino, IEnumerable<SendResult> resultados)
        {
            var erros = resultados.Where(r => !r.Sucesso && r.DadosOriginais != null).ToList();
            if (erros.Count == 0) return;

            var colunas = erros[0].DadosOriginais!.Keys.ToList();
            var header = string.Join(";", colunas.Select(Csv)) + ";erro";

            var lines = new List<string> { header };
            foreach (var r in erros)
            {
                var valores = colunas.Select(c => Csv(r.DadosOriginais!.GetValueOrDefault(c, "")));
                lines.Add(string.Join(";", valores) + ";" + Csv(r.Mensagem));
            }

            File.WriteAllLines(destino, lines, System.Text.Encoding.UTF8);
        }

        private static string Csv(string v) => $"\"{v.Replace("\"", "\"\"")}\"";
    }
}
