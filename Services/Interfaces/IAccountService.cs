using App.Data.DTOs;
using App.Data.Entities;

namespace App.Services.Interfaces
{
    public interface IAccountService
    {
        IEnumerable<AccountDTO> GetAll();
        AccountDTO? GetById(int id);
        AccountDTO Create(CreateAccountRequest request);
        AccountDTO? Update(int id, string name);
        bool Delete(int id);
        IEnumerable<AccountDTO> ApplyInterest();
        IEnumerable<AccountDTO> GetAccountsRankedByBalance();
        IEnumerable<AccountDTO> GetAccountsBelowBalance(decimal threshold);
        IEnumerable<AccountDTO> GetTopNCheckingAccounts(int topN);
        decimal GetTotalSavingsBalance();
    }
}