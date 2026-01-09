using PaymentProto;

namespace Payment.Application.Mappers;

public static class PaymentGrpcMapper
{
    public static CreatePaymentResponse ToGrpc(
        Payment.PaymentDtos.PaymentDTOs.CreatePaymentResultDto dto)
        => new()
        {
            PaymentId = dto.PaymentId,
            ApprovalUrl = dto.ApprovalUrl,
            Status = MapStatus(dto.Status)
        };

    public static CapturePaymentResponse ToGrpc(
        Payment.PaymentDtos.PaymentDTOs.CapturePaymentResultDto dto)
        => new()
        {
            PaymentId = dto.PaymentId,
            Status = MapStatus(dto.Status),
            FailureReason = dto.FailureReason ?? string.Empty
        };

    private static PaymentProto.PaymentStatus MapStatus(
        Payment.PaymentDtos.PaymentDTOs.PaymentStatus status)
        => status switch
        {
            Payment.PaymentDtos.PaymentDTOs.PaymentStatus.Pending
                => PaymentProto.PaymentStatus.Pending,

            Payment.PaymentDtos.PaymentDTOs.PaymentStatus.Completed
                => PaymentProto.PaymentStatus.Completed,

            Payment.PaymentDtos.PaymentDTOs.PaymentStatus.Failed
                => PaymentProto.PaymentStatus.Failed,

            _ => PaymentProto.PaymentStatus.Unspecified
        };
}
