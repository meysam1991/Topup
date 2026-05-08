

using Topup.Domain.Enums;

namespace Topup.Domain.Entities;
public class TransactionMock
{
    public int Id { get; set; }
    public string Mobile { get; set; }
    public decimal Amount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; set; }


    public TransactionState State { get; set; } = TransactionState.Initiated;
    public bool IsFinal { get; set; }
    public string Message { get; set; }


    public string? SwitchTransactionId { get; set; }
    public string? ShaparakTransactionId { get; set; }
    public string? HamrahReferenceId { get; set; }


    public int RetryCount { get; set; }
    public string? LastError { get; set; }
    public DateTime? LastRetryAt { get; set; }


    public void SetAuthorized(string switchTxnId, string shaparakTxnId)
    {
        SwitchTransactionId = switchTxnId;
        ShaparakTransactionId = shaparakTxnId;
        State = TransactionState.Authorized;
        UpdatedAt = DateTime.Now;
        Message = "تراکنش با موفقیت مجاز شد";
    }

    public void SetCompleted(string hamrahRefId)
    {
        HamrahReferenceId = hamrahRefId;
        State = TransactionState.Completed;
        IsFinal = true;
        UpdatedAt = DateTime.Now;
        Message = "شارژ با موفقیت انجام شد";
    }

    public void SetFailed(string error, bool needsReversal)
    {
        State = needsReversal ? TransactionState.Failed_NeedReversal : TransactionState.Failed;
        LastError = error;
        Message = error;
        UpdatedAt = DateTime.Now;
    }

    public void SetReversed()
    {
        State = TransactionState.Reversed;
        IsFinal = true;
        UpdatedAt = DateTime.Now;
        Message = "وجه به حساب کاربر برگشت داده شد";
    }

    public void IncrementRetry()
    {
        RetryCount++;
        LastRetryAt = DateTime.Now;
        UpdatedAt = DateTime.Now;
    }
}



