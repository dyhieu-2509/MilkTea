using DTOs;
using System.Threading.Tasks;

namespace MyServices.InterfaceServices
{
    public interface IThanhToanService
    {
        Task<CheckoutResultDTO> Checkout(CheckoutDTO request);
        Task<GenerateQrResultDTO> GenerateQr(GenerateQrDTO request);
        Task<bool> ProcessWebhook(WebhookDTO request);
    }
}
