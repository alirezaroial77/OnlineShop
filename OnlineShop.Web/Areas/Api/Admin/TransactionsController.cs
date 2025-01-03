using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Business.Services.TransactionService;
using OnlineShop.DataLayer.Enums;
using OnlineShop.DataLayer.Repository;
using OnlineShop.Utility.Roles;

namespace OnlineShop.Web.Areas.Api.Admin
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = Roles.Admin)]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionRepository _transactionRepository;

        public TransactionsController(ITransactionRepository transactionRepository)
        {
            _transactionRepository = transactionRepository;
        }
        [HttpGet("GetAllTransactions")]
        public IActionResult GetAllTransactions()
        {
            var transactions = _transactionRepository.Where(_ => true).ToList();
            return Ok(transactions);
        }

        [HttpPut("UpdateTransactionStatus")]
        public async Task<IActionResult> UpdateTransactionStatus(string id, TransactionStatus status)
        {
            var transaction = await _transactionRepository.Find(t => t.Id == id);
            if (transaction == null)
                return NotFound();
            TransactionBusiness transactionservice = new TransactionBusiness();
            
            var updatedTransaction = transactionservice.ChangeStatus(transaction, status);
            
            await _transactionRepository.Edit(updatedTransaction);

            return Ok();
        }
    }
}
