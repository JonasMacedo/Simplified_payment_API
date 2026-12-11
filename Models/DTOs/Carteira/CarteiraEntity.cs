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
}
