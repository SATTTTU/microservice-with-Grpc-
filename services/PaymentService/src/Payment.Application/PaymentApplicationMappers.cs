using Riok.Mapperly.Abstractions;
using Payment.Domain.Entities;
using static Payment.PaymentDtos.PaymentDTOs;

namespace Payment.Application.Mappers;

[Mapper]
public static partial class PaymentMapper
{
    [MapProperty(nameof(Payments.Id), nameof(CreatePaymentResultDto.PaymentId))]
    public static partial CreatePaymentResultDto ToCreateResultDto(Payments payment);

    [MapProperty(nameof(Payments.Id), nameof(CapturePaymentResultDto.PaymentId))]
    public static partial CapturePaymentResultDto ToCaptureResultDto(Payments payment);
}

