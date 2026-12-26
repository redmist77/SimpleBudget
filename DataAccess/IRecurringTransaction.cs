using System;

namespace DataAccess
{
    public interface IRecurringTransaction
    {
        int IntervalDays { get; }

        string Description { get; }

        decimal Debit  { get; }
        
        decimal Credit { get; }

        IntervalType IntervalType { get; }

        DateTime StartDateTime { get; }
    }
}
