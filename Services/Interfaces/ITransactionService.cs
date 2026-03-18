using App.Data.DTOs;

namespace App.Services.Interfaces
{
    public interface ITransactionService
    {
        bool DepositToSavings(int id, decimal amount);
        bool DepositToChecking(int id, decimal amount);
        bool WithdrawFromSavings(int id, decimal amount);
        bool WithdrawFromChecking(int id, decimal amount);
        bool WithdrawAllFromChecking(int id);
    }
}