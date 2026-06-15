using System.Net.Http.Headers;
using System.Text;
using FlyERPIntegrador.Models;
using Newtonsoft.Json;

namespace FlyERPIntegrador.Services
{
    public class FlyERPService
    {
        private readonly HttpClient _http = new();
        private string _baseUrl = "";

        public void Configure(string empresa, string apiKey)
        {
            _baseUrl = $"https://{empresa.Trim()}.flyerp.com.br/api";
            _http.DefaultRequestHeaders.Clear();
            _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey.Trim()}");
            _http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            _http.Timeout = TimeSpan.FromSeconds(30);
        }

        public async Task<bool> TestarConexaoAsync()
        {
            try
            {
                var r = await _http.GetAsync($"{_baseUrl}/pessoas?per_page=1");
                return r.IsSuccessStatusCode || r.StatusCode == System.Net.HttpStatusCode.Unauthorized;
            }
            catch { return false; }
        }

        public async Task<(bool ok, string msg)> EnviarPessoaAsync(PessoaCSV p)
        {
            var body = new
            {
                nome = p.Nome, cpf_cnpj = p.CpfCnpj, tipo = p.Tipo,
                email = p.Email, telefone = p.Telefone, celular = p.Celular,
                cep = p.Cep, logradouro = p.Logradouro, numero = p.Numero,
                complemento = p.Complemento, bairro = p.Bairro, cidade = p.Cidade,
                estado = p.Estado, nome_fantasia = p.NomeFantasia,
                inscricao_estadual = p.InscricaoEstadual,
                cliente = p.Cliente.ToUpper() == "S",
                fornecedor = p.Fornecedor.ToUpper() == "S"
            };
            return await PostAsync("/pessoas", body);
        }

        public async Task<(bool ok, string msg)> EnviarContratoAsync(ContratoCSV c)
        {
            var body = new
            {
                numero = c.Numero, cpf_cnpj_cliente = c.CpfCnpjCliente,
                descricao = c.Descricao, valor = ParseDecimal(c.Valor),
                data_inicio = c.DataInicio, data_fim = c.DataFim,
                dia_vencimento = ParseInt(c.DiaVencimento),
                periodicidade = c.Periodicidade, status = c.Status, observacao = c.Observacao
            };
            return await PostAsync("/contratos", body);
        }

        public async Task<(bool ok, string msg)> EnviarContaPagarAsync(ContaPagarCSV cp)
        {
            var body = new
            {
                descricao = cp.Descricao, cpf_cnpj_fornecedor = cp.CpfCnpjFornecedor,
                valor = ParseDecimal(cp.Valor), data_vencimento = cp.DataVencimento,
                data_competencia = cp.DataCompetencia, categoria = cp.Categoria,
                centro_custo = cp.CentroCusto, numero_documento = cp.NumeroDocumento,
                observacao = cp.Observacao, status = cp.Status
            };
            return await PostAsync("/contas-pagar", body);
        }

        public async Task<(bool ok, string msg)> EnviarContaReceberAsync(ContaReceberCSV cr)
        {
            var body = new
            {
                descricao = cr.Descricao, cpf_cnpj_cliente = cr.CpfCnpjCliente,
                valor = ParseDecimal(cr.Valor), data_vencimento = cr.DataVencimento,
                data_competencia = cr.DataCompetencia, categoria = cr.Categoria,
                centro_custo = cr.CentroCusto, numero_documento = cr.NumeroDocumento,
                observacao = cr.Observacao, status = cr.Status
            };
            return await PostAsync("/contas-receber", body);
        }

        private async Task<(bool ok, string msg)> PostAsync(string endpoint, object body)
        {
            try
            {
                var json = JsonConvert.SerializeObject(body, new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore
                });
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var resp = await _http.PostAsync($"{_baseUrl}{endpoint}", content);
                var respBody = await resp.Content.ReadAsStringAsync();

                if (resp.IsSuccessStatusCode)
                    return (true, $"HTTP {(int)resp.StatusCode} — {respBody}");

                try
                {
                    dynamic? err = JsonConvert.DeserializeObject(respBody);
                    string errMsg = err?.message ?? err?.error ?? respBody;
                    return (false, $"HTTP {(int)resp.StatusCode} — {errMsg}");
                }
                catch { return (false, $"HTTP {(int)resp.StatusCode} — {respBody}"); }
            }
            catch (Exception ex)
            {
                return (false, $"Exceção: {ex.Message}");
            }
        }

        private static decimal ParseDecimal(string v)
        {
            v = v.Replace("R$", "").Replace(" ", "").Trim();
            if (v.Contains(',') && v.Contains('.')) v = v.Replace(".", "").Replace(",", ".");
            else if (v.Contains(',')) v = v.Replace(",", ".");
            return decimal.TryParse(v, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var d) ? d : 0;
        }

        private static int ParseInt(string v) =>
            int.TryParse(v.Trim(), out var i) ? i : 0;
    }
}
