using App.Data.Constants;
using App.Data.DTOs;
using App.Data.Entities;
using App.Infrastructure.Repositories;
using App.Mappers;
using App.Services.Interfaces;

namespace App.Services.Implementations
{
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository accountRepository;
        private readonly IAccountBalanceRepository accountBalanceRepository;
        private readonly IInterestTypeRepository interestTypeRepository;

        public AccountService(IAccountRepository accountRepository, IAccountBalanceRepository accountBalanceRepository, IInterestTypeRepository interestTypeRepository)
        {
            this.accountRepository = accountRepository;
            this.accountBalanceRepository = accountBalanceRepository;
            this.interestTypeRepository = interestTypeRepository;
        }

        public IEnumerable<AccountDTO> GetAll()
        {
            return GetAllAccountDTOs();
        }

        public AccountDTO? GetById(int id)
        {
            var account = accountRepository.GetById(id);
            if (account is null)
            {
                return null;
            }
            var accountBalances = accountBalanceRepository.GetByAccountId(id);

            return AccountMapper.ToAccountDTO(account, accountBalances);
        }

        public AccountDTO Create(CreateAccountRequest request)
        {
            var account = accountRepository.Add(new Account
            {
                Name = request.Name
            });

            // Persist the account first so Oracle generates a real parent key.
            accountRepository.SaveChanges();

            var balances = new List<AccountBalance>
            {
                new ()
                {
                    AccountId = account.Id,
                    Type = AccountType.Savings,
                    Balance = request.SavingsBalance,
                    InterestTypeId = GetOrCreateInterestTypeByRate(4.7m)
                },
                new()
                {
                    AccountId = account.Id,
                    Type = AccountType.Checking,
                    Balance = request.CheckingBalance,
                    InterestTypeId = GetOrCreateInterestTypeByRate(5.1m)
                }
            };
            foreach (var balance in balances)
            {
                accountBalanceRepository.Add(balance);
            }

            accountRepository.SaveChanges();

            return AccountMapper.ToAccountDTO(account, balances);
        }

        public AccountDTO? Update(int id, string name)
        {
            var account = accountRepository.GetById(id);
            if (account is null)
            {
                return null;
            }
            account.Name = name;

            accountRepository.Update(account);
            accountRepository.SaveChanges();
            
            var balances = accountBalanceRepository.GetByAccountId(id);

            return AccountMapper.ToAccountDTO(account, balances);
        }

        public bool Delete(int id)
        {
            var account = accountRepository.GetById(id);
            if (account is null)
            {
                return false;
            }

            accountRepository.Delete(account);
            accountRepository.SaveChanges();
            return true;
        }

        public IEnumerable<AccountDTO> ApplyInterest()
        {
            var accounts = accountRepository.GetAll();
            var balances = accountBalanceRepository.GetAll();
            var interestTypes = interestTypeRepository.GetAll();

            foreach (var balance in balances)
            {
                var interestType = interestTypes.FirstOrDefault(it => it.Id == balance.InterestTypeId);
                if (interestType is null)
                {
                    continue;
                }
                var interest = balance.Balance * interestType.Rate / 100;
                balance.Balance += interest;
                accountBalanceRepository.Update(balance);
            }
            accountBalanceRepository.SaveChanges();

            return AccountMapper.ToListAccountDTO(accounts, balances);
        }

        public IEnumerable<AccountDTO> GetAccountsRankedByBalance()
        {
            var accounts = GetAllAccountDTOs()
                .OrderByDescending(a => a.TotalBalance).ToList();
            return accounts;
        }

        public IEnumerable<AccountDTO> GetAccountsBelowBalance(decimal threshold)
        {
            var accounts = GetAllAccountDTOs()
                .Where(a => a.TotalBalance < threshold)
                .ToList();
            return accounts;
        }

        public IEnumerable<AccountDTO> GetTopNCheckingAccounts(int topN)
        {
            var accounts = GetAllAccountDTOs()
                .OrderByDescending(a => a.CheckingBalance)
                .Take(topN)
                .ToList();
            return accounts;
        }

        public decimal GetTotalSavingsBalance()
        {
            var totalSavings = GetAllAccountDTOs()
            .Sum(a => a.SavingsBalance);
            return totalSavings;
        }

        private IEnumerable<AccountDTO> GetAllAccountDTOs()
        {
            var accounts = accountRepository.GetAll();
            var accountBalances = accountBalanceRepository.GetAll();

            return AccountMapper.ToListAccountDTO(accounts, accountBalances);
        }

        private int GetOrCreateInterestTypeByRate(decimal rate)
        {
            var interestType = interestTypeRepository.GetByRate(rate);
            if (interestType is null)
            {
                interestType = interestTypeRepository.Add(new InterestType
                {
                    Rate = rate
                });

                interestTypeRepository.SaveChanges();
            }
            return interestType.Id;
        }
    }
}