using CsvHelper.Configuration.Attributes;

namespace FlyERPIntegrador.Models
{
    public class PessoaCSV
    {
        [Name("nome")] public string Nome { get; set; } = "";
        [Name("cpf_cnpj")] public string CpfCnpj { get; set; } = "";
        [Name("tipo")] public string Tipo { get; set; } = "";
        [Name("email")] public string Email { get; set; } = "";
        [Name("telefone")] public string Telefone { get; set; } = "";
        [Name("celular")] public string Celular { get; set; } = "";
        [Name("cep")] public string Cep { get; set; } = "";
        [Name("logradouro")] public string Logradouro { get; set; } = "";
        [Name("numero")] public string Numero { get; set; } = "";
        [Name("complemento")] public string Complemento { get; set; } = "";
        [Name("bairro")] public string Bairro { get; set; } = "";
        [Name("cidade")] public string Cidade { get; set; } = "";
        [Name("estado")] public string Estado { get; set; } = "";
        [Name("nome_fantasia")] public string NomeFantasia { get; set; } = "";
        [Name("inscricao_estadual")] public string InscricaoEstadual { get; set; } = "";
        [Name("cliente")] public string Cliente { get; set; } = "S";
        [Name("fornecedor")] public string Fornecedor { get; set; } = "N";
    }

    public class ContratoCSV
    {
        [Name("numero")] public string Numero { get; set; } = "";
        [Name("cpf_cnpj_cliente")] public string CpfCnpjCliente { get; set; } = "";
        [Name("descricao")] public string Descricao { get; set; } = "";
        [Name("valor")] public string Valor { get; set; } = "";
        [Name("data_inicio")] public string DataInicio { get; set; } = "";
        [Name("data_fim")] public string DataFim { get; set; } = "";
        [Name("dia_vencimento")] public string DiaVencimento { get; set; } = "";
        [Name("periodicidade")] public string Periodicidade { get; set; } = "";
        [Name("status")] public string Status { get; set; } = "";
        [Name("observacao")] public string Observacao { get; set; } = "";
    }

    public class ContaPagarCSV
    {
        [Name("descricao")] public string Descricao { get; set; } = "";
        [Name("cpf_cnpj_fornecedor")] public string CpfCnpjFornecedor { get; set; } = "";
        [Name("valor")] public string Valor { get; set; } = "";
        [Name("data_vencimento")] public string DataVencimento { get; set; } = "";
        [Name("data_competencia")] public string DataCompetencia { get; set; } = "";
        [Name("categoria")] public string Categoria { get; set; } = "";
        [Name("centro_custo")] public string CentroCusto { get; set; } = "";
        [Name("numero_documento")] public string NumeroDocumento { get; set; } = "";
        [Name("observacao")] public string Observacao { get; set; } = "";
        [Name("status")] public string Status { get; set; } = "ABERTO";
    }

    public class ContaReceberCSV
    {
        [Name("descricao")] public string Descricao { get; set; } = "";
        [Name("cpf_cnpj_cliente")] public string CpfCnpjCliente { get; set; } = "";
        [Name("valor")] public string Valor { get; set; } = "";
        [Name("data_vencimento")] public string DataVencimento { get; set; } = "";
        [Name("data_competencia")] public string DataCompetencia { get; set; } = "";
        [Name("categoria")] public string Categoria { get; set; } = "";
        [Name("centro_custo")] public string CentroCusto { get; set; } = "";
        [Name("numero_documento")] public string NumeroDocumento { get; set; } = "";
        [Name("observacao")] public string Observacao { get; set; } = "";
        [Name("status")] public string Status { get; set; } = "ABERTO";
    }

    public class SendResult
    {
        public int Linha { get; set; }
        public bool Sucesso { get; set; }
        public string Identificador { get; set; } = "";
        public string Mensagem { get; set; } = "";
    }
}
