using Microsoft.AspNetCore.Http; // для HttpContext и StatusCodes
using Microsoft.AspNetCore.Mvc; // для ControllerBase и ActionResult
using System.Collections.Generic; // для List<T>
using System.Linq; // для FirstOrDefault
using Swashbuckle.AspNetCore.Annotations;

namespace lab1.Controllers
{
   
    [ApiController]
    [Route("v1/currencies")]
    public class CurrenciesController : ControllerBase
    {
        private static List<Currency> currencies = new List<Currency>(); // тимчасова колекція валют

        [HttpGet]
        [SwaggerOperation(
            Summary = "Отримати список курсів валют",
            Description = "Повертає курси валют з пагінацією",
            OperationId = "listCurrenciesV1",
            Tags = new[] { "Currencies" })]
        [ProducesResponseType(typeof(IEnumerable<Currency>), StatusCodes.Status200OK)]
        public ActionResult<IEnumerable<Currency>> GetCurrencies([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 25) // отримання всіх валют з пагінацією
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 25;

            var paged = currencies
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return Ok(paged); // повертаємо список валют з кодом 200 OK
        }

        [HttpGet("{currencyId}")]
        [SwaggerOperation(
            Summary = "Отримати курс валюти за ID",
            Description = "Повертає конкретний курс валюти",
            OperationId = "getCurrencyByIdV1",
            Tags = new[] { "Currencies" })]
        [ProducesResponseType(typeof(Currency), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<Currency> GetCurrency(int currencyId) // отримання конкретної валюти за її ID
        {
            var currency = currencies.FirstOrDefault(c => c.Id == currencyId); // шукаємо валюту за ID

            if (currency == null)
                return NotFound();

            return Ok(currency); 
        }

        [HttpPost]
        [SwaggerOperation(
            Summary = "Додати новий курс валюти",
            Description = "Створює новий курс валюти для конкретного банку",
            OperationId = "createCurrencyV1",
            Tags = new[] { "Currencies" })]
        [ProducesResponseType(typeof(Currency), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<Currency> AddCurrency([FromBody] Currency currency) // додавання нової валюти
        {
            // прості валідації для 400
            if (currency == null || string.IsNullOrWhiteSpace(currency.Name) || currency.BuyRate <= 0 || currency.SellRate <= 0)
                return BadRequest();

            currency.Id = currencies.Count + 1;
            currencies.Add(currency);

            return CreatedAtAction(nameof(GetCurrency), new { currencyId = currency.Id }, currency);
        }

        [HttpPut("{currencyId}")]
        [SwaggerOperation(
            Summary = "Оновити курс валюти",
            Description = "Оновлює курс валюти за ID",
            OperationId = "updateCurrencyByIdV1",
            Tags = new[] { "Currencies" })]
        [ProducesResponseType(typeof(Currency), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<Currency> UpdateCurrency(int currencyId, [FromBody] Currency updatedCurrency) // оновлення існуючої валюти
        {
            if (updatedCurrency == null || !ModelState.IsValid)
                return BadRequest();

            var currency = currencies.FirstOrDefault(c => c.Id == currencyId);

            if (currency == null)
                return NotFound();

            currency.Name = updatedCurrency.Name; // оновлюємо властивості валюти
            currency.SellRate = updatedCurrency.SellRate; // оновлюємо властивості валюти
            currency.BuyRate = updatedCurrency.BuyRate; // оновлюємо властивості валюти
            currency.BankId = updatedCurrency.BankId; // оновлюємо властивості валюти

            return Ok(currency);
        }

        [HttpDelete("{currencyId}")]
        [SwaggerOperation(
            Summary = "Видалити курс валюти",
            Description = "Видаляє курс валюти за ID",
            OperationId = "deleteCurrencyByIdV1",
            Tags = new[] { "Currencies" })]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult DeleteCurrency(int currencyId) // видалення валюти за її ID
        {
            var currency = currencies.FirstOrDefault(c => c.Id == currencyId); 

            if (currency == null)
                return NotFound();

            currencies.Remove(currency); // видаляємо валюту з колекції

            return NoContent();
        }
    }
}