using App.Data.Constants;
using App.Infrastructure.Repositories;
using App.Services.Interfaces;

namespace App.Services.Implementations
{
    public class TransactionService : ITransactionService
    {
        private readonly IAccountRepository accountRepository;
        private readonly IAccountBalanceRepository accountBalanceRepository;

        public TransactionService(IAccountRepository accountRepository, IAccountBalanceRepository accountBalanceRepository)
        {
            this.accountRepository = accountRepository;
            this.accountBalanceRepository = accountBalanceRepository;
        }

        public bool DepositToSavings(int id, decimal amount)
        {
            return PerFormTransaction(id, amount, AccountType.Savings, true);
        }

        public bool DepositToChecking(int id, decimal amount)
        {
            return PerFormTransaction(id, amount, AccountType.Checking, true);
        }

        public bool WithdrawFromSavings(int id, decimal amount)
        {
            return PerFormTransaction(id, amount, AccountType.Savings, false);
        }

        public bool WithdrawFromChecking(int id, decimal amount)
        {
            return PerFormTransaction(id, amount, AccountType.Checking, false);
        }

        public bool WithdrawAllFromChecking(int id)
        {
            var account = accountRepository.GetById(id);
            if (account is null)
            {
                return false;
            }
            var accountBalance = accountBalanceRepository.GetByAccountIdAndType(id, AccountType.Checking);
            if (accountBalance is null)
            {
                return false;
            }
            accountBalance.Balance = 0;
            accountBalanceRepository.Update(accountBalance);
            accountBalanceRepository.SaveChanges();
            return true;
        }

        private bool PerFormTransaction(int id, decimal amount, string accountType, bool isDeposit)
        {
            if (amount < 0)
            {
                return false;
            }

            var account = accountRepository.GetById(id);
            if (account is null)
            {
                return false;
            }
            var accountBalance = accountBalanceRepository.GetByAccountIdAndType(id, accountType);
            if (accountBalance is null)
            {
                return false;
            }
            if (!isDeposit && accountBalance.Balance < amount)
            {
                return false;
            }
            accountBalance.Balance += isDeposit? amount : - amount;
            accountBalanceRepository.Update(accountBalance);
            accountRepository.SaveChanges();
            return true;
        }
    }
}