using App.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace App.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionController : ControllerBase
    {
        private readonly ITransactionService transactionService;

        public TransactionController(ITransactionService transactionService)
        {
            this.transactionService = transactionService;
        }

        [HttpPost("{id:int}/savings/deposit")]
        public ActionResult DepositToSavings(int id, [FromQuery] decimal amount)
        {
            return ExecuteTransaction(
                () => transactionService.DepositToSavings(id, amount),
                "Deposit to savings completed successfully.");
        }

        [HttpPost("{id:int}/checking/deposit")]
        public ActionResult DepositToChecking(int id, [FromQuery] decimal amount)
        {
            return ExecuteTransaction(
                () => transactionService.DepositToChecking(id, amount),
                "Deposit to checking completed successfully.");
        }

        [HttpPost("{id:int}/savings/withdraw")]
        public ActionResult WithdrawFromSavings(int id, [FromQuery] decimal amount)
        {
            return ExecuteTransaction(
                () => transactionService.WithdrawFromSavings(id, amount),
                "Withdraw from savings completed successfully.");
        }

        [HttpPost("{id:int}/checking/withdraw")]
        public ActionResult WithdrawFromChecking(int id, [FromQuery] decimal amount)
        {
            return ExecuteTransaction(
                () => transactionService.WithdrawFromChecking(id, amount),
                "Withdraw from checking completed successfully.");
        }

        [HttpPost("{id:int}/checking/withdraw-all")]
        public ActionResult WithdrawAllFromChecking(int id)
        {
            return ExecuteTransaction(
                () => transactionService.WithdrawAllFromChecking(id),
                "Withdraw all from checking completed successfully.");
        }

        private ActionResult ExecuteTransaction(Func<bool> transactionAction, string successMessage)
        {
            var succeeded = transactionAction();
            if (!succeeded)
            {
                return BadRequest("Transaction failed. Please verify account id, amount, and balance.");
            }

            return Ok(new { Message = successMessage });
        }
    }
}