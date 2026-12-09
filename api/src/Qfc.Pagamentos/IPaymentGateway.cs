namespace Qfc.Pagamentos;

public interface IPaymentGateway
{
    Task<PaymentIntent> CreatePaymentAsync(long amountInCents, CancellationToken cancellationToken = default);
}

public sealed record PaymentIntent(string ProviderReference, long AmountInCents);
