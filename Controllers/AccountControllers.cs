using App.Data.DTOs;
using App.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace App.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService accountService;

        public AccountController(IAccountService accountService)
        {
            this.accountService = accountService;
        }

        [HttpGet]
        public ActionResult<IEnumerable<AccountDTO>> GetAll()
        {
            var accounts = accountService.GetAll().ToList();
            return Ok(accounts);
        }

        [HttpGet("{id:int}")]
        public ActionResult<AccountDTO> GetById(int id)
        {
            var account = accountService.GetById(id);
            return Ok(account);
        }

        [HttpPost]
        public ActionResult<AccountDTO> Create([FromBody] CreateAccountRequest request)
        {
            var createdAccount = accountService.Create(request);
            return CreatedAtAction(nameof(GetById), new { id = createdAccount.Id}, createdAccount);
        }

        [HttpPut("{id:int}")]
        public ActionResult<AccountDTO> Update(int id, [FromBody] string name)
        {
            var updatedAccount = accountService.Update(id, name);
            return Ok(updatedAccount);
        }

        [HttpDelete("{id:int}")]
        public ActionResult Delete(int id)
        {
            accountService.Delete(id);
            return NoContent();
        }

        [HttpPost("/apply-interest")]
        public ActionResult<IEnumerable<AccountDTO>> ApplyInterest()
        {
            var appliedAccounts = accountService.ApplyInterest().ToList();
            return Ok(appliedAccounts);
        }

        [HttpGet("/ranked")]
        public ActionResult<IEnumerable<AccountDTO>> GetAccountsRankedByBalance()
        {
            var rankedAccounts = accountService.GetAccountsRankedByBalance();
            return Ok(rankedAccounts);
        }

        [HttpGet("/below-threshold")]
        public ActionResult<IEnumerable<AccountDTO>> GetAccountsBelowBalance([FromQuery] decimal threshold)
        {
            var belowThresholdAccounts = accountService.GetAccountsBelowBalance(threshold);
            return Ok(belowThresholdAccounts);
        }

        [HttpGet("/top-checking")]
        public ActionResult<IEnumerable<AccountDTO>> GetTopNCheckingAccounts([FromQuery] int topN)
        {
            var topCheckingAccounts = accountService.GetTopNCheckingAccounts(topN);
            return Ok(topCheckingAccounts);
        }

        [HttpGet("/total-savings")]
        public ActionResult<decimal> GetTotalSavingsBalance()
        {
            var totalSavingsBalance = accountService.GetTotalSavingsBalance();
            return Ok(totalSavingsBalance);
        }
    }
}