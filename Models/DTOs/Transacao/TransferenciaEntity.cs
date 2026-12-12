using BackEnd_PicPay.Models.DTOs.Carteira;

namespace BackEnd_PicPay.Models.DTOs.Transacao;
public class TransferenciaEntity
{
    public Guid IdTransferencia { get; set; }
    public int SenderId { get; set; }
    public CarteiraEntity Sender { get; set; }
    public int ReceiverId{ get; set; }
    public CarteiraEntity Receiver { get; set; }
    public decimal Montante { get; set; }

    public TransferenciaEntity(int sernderId, int receiverId, decimal valor)
    {
        IdTransferencia = Guid.NewGuid();
        SenderId = sernderId;
        ReceiverId = receiverId;
        Montante = valor;
    }

}

