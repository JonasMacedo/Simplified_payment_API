using BackEnd_PicPay.Models.Enums;

namespace BackEnd_PicPay.Models.DTOs.Carteira;

public class CarteiraEntity
{
    public int Id { get; init; }
    public string NomeCompleto { get; init; }
    public string CPF_CNPJ { get; init; }
    public string Email { get; init; }
    public string Senha { get; init; }
    public decimal SaldoConta { get; init; }
    public UserType UserType { get; init; }

    public CarteiraEntity( string nomeCompleto, string cpf_cnpj, string email, 
        string senha, UserType userType, decimal saldoConta=0)
    {
        NomeCompleto = nomeCompleto;
        CPF_CNPJ = cpf_cnpj;
        Email = email;
        Senha = senha;
        SaldoConta = saldoConta;
        UserType = userType;
    }

    public void DebitarSaldo(decimal valor) {
        SaldoConta -= valor;
    }
    public void AdicionarSaldo(decimal valor) {
        SaldoConta += valor;
    }

}
