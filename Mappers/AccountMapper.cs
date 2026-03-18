using App.Data.Constants;
using App.Data.DTOs;
using App.Data.Entities;

namespace App.Mappers
{
    public static class AccountMapper
    {
        public static AccountDTO ToAccountDTO(Account account, IEnumerable<AccountBalance> accountBalances)
        {
            var balanceList = accountBalances.ToList();
            return new AccountDTO
            {
                Id = account.Id,
                Name = account.Name ?? string.Empty,
                SavingsBalance = balanceList.FirstOrDefault(b => b.Type == AccountType.Savings)?.Balance ?? 0,
                CheckingBalance = balanceList.FirstOrDefault(b => b.Type == AccountType.Checking)?.Balance ?? 0
            };
        }

        public static IEnumerable<AccountDTO> ToListAccountDTO(IEnumerable<Account> accounts, IEnumerable<AccountBalance> accountBalances)
        {
            var result = new List<AccountDTO>();
            var balanceList = accountBalances.ToList();
            
            foreach (var account in accounts)
            {
                var balances = balanceList.Where(b => b.AccountId == account.Id);
                result.Add(ToAccountDTO(account, balances));
            }

            return result;
        }
    }
}