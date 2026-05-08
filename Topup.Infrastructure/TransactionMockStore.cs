
using Topup.Domain.Entities;
 using Topup.Domain.Enums;

namespace Topup.Infrastructure;

// ایجاد یک کلاس Wrapper
public class TransactionStore
{
    private readonly List<TransactionMock> _transactions = new();
    private readonly object _lock = new();
    private int _counter = 0;

    public void Add(TransactionMock transaction)
    {
        lock (_lock)
        {
            transaction.Id = ++_counter;
            _transactions.Add(transaction);
        }
    }

    public void Update(TransactionMock transaction)
    {
        lock (_lock)
        {
            var index = _transactions.FindIndex(t => t.Id == transaction.Id);
            if (index >= 0)
            {
                _transactions[index] = transaction;
            }
        }
    }

    public TransactionMock GetById(int id)
    {
        lock (_lock)
        {
            return _transactions.FirstOrDefault(t => t.Id == id);
        }
    }

    public List<TransactionMock> GetAll()
    {
        lock (_lock)
        {
            return _transactions.ToList();
        }
    }

    public List<TransactionMock> GetByState(TransactionState state)
    {
        lock (_lock)
        {
            return _transactions.Where(t => t.State == state).ToList();
        }
    }

    public int LastId()
    {
        lock (_lock)
        {
            return _transactions.LastOrDefault()?.Id ?? 0;
        }
    }

    public static implicit operator TransactionState(TransactionStore v)
    {
        throw new NotImplementedException();
    }
}


