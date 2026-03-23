using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using Swashbuckle.AspNetCore.Annotations;

namespace lab1.Controllers
{
   
    [ApiController]
    [Route("v1/banks")]
    public class BanksController : ControllerBase
    {
        private static List<Bank> banks = new List<Bank>(); // тимчасова колекція банків

        [HttpGet]
        [SwaggerOperation(
            Summary = "Отримати список банків",
            Description = "Повертає перелік банків з пагінацією",
            OperationId = "listBanksV1",
            Tags = new[] { "Banks" })]
        [ProducesResponseType(typeof(IEnumerable<Bank>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<IEnumerable<Bank>> GetBanks([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 25) // Получение списка всех банков с пагинацией
        {
            if (pageNumber < 1 || pageSize < 1)
                return BadRequest("pageNumber and pageSize must be greater than 0");

            var skip = (pageNumber - 1) * pageSize;
            var result = banks.Skip(skip).Take(pageSize).ToList();

            return Ok(result);
        }

        [HttpGet("{bankId}")]
        [SwaggerOperation(
            Summary = "Отримати банк за ID",
            Description = "Повертає дані банку за ідентифікатором",
            OperationId = "getBankByIdV1",
            Tags = new[] { "Banks" })]
        [ProducesResponseType(typeof(Bank), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<Bank> GetBankById(int bankId) // Получение информации о конкретном банке по его идентификатору
        {
            var bank = banks.FirstOrDefault(b => b.Id == bankId);

            if (bank == null)
                return NotFound();

            return Ok(bank);
        }

        [HttpPost]
        [SwaggerOperation(
            Summary = "Додати новий банк",
            Description = "Створює новий запис банку",
            OperationId = "createBankV1",
            Tags = new[] { "Banks" })]
        [ProducesResponseType(typeof(Bank), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<Bank> AddBank([FromBody] Bank bank) // Добавление нового банка в систему
        {
            if (bank == null || !ModelState.IsValid)
                return BadRequest();

            bank.Id = banks.Count + 1; // Генерация нового идентификатора для банка
            banks.Add(bank);

            return CreatedAtAction(nameof(GetBankById), new { bankId = bank.Id }, bank); // Возвращаем статус 201 Created с информацией о новом банке
        }

        [HttpPut("{bankId}")]
        [SwaggerOperation(
            Summary = "Оновити банк",
            Description = "Оновлює інформацію про банк за ID",
            OperationId = "updateBankByIdV1",
            Tags = new[] { "Banks" })]
        [ProducesResponseType(typeof(Bank), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<Bank> UpdateBank(int bankId, [FromBody] Bank updatedBank) // Обновление информации о существующем банке
        {
            if (updatedBank == null || !ModelState.IsValid)
                return BadRequest();

            var bank = banks.FirstOrDefault(b => b.Id == bankId); // Поиск банка по идентификатору

            if (bank == null)
                return NotFound();

            // Обновление полей банка
            bank.Name = updatedBank.Name; 
            bank.Type = updatedBank.Type; 
            bank.FoundedYear = updatedBank.FoundedYear;
            bank.Capital = updatedBank.Capital;
            bank.Phone = updatedBank.Phone;
            bank.Website = updatedBank.Website;

            return Ok(bank);
        }

        [HttpDelete("{bankId}")]
        [SwaggerOperation(
            Summary = "Видалити банк",
            Description = "Видаляє банк за ID",
            OperationId = "deleteBankByIdV1",
            Tags = new[] { "Banks" })]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult DeleteBank(int bankId)
        {
            var bank = banks.FirstOrDefault(b => b.Id == bankId); // Поиск банка по идентификатору

            if (bank == null)
                return NotFound();

            banks.Remove(bank); // Удаление банка из коллекции

            return NoContent();
        }
    }
}