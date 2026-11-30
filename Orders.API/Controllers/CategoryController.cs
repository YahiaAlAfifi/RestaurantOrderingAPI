using Microsoft.AspNetCore.Mvc;
using Orders.Core.Dtos;
using Microsoft.Extensions.Localization;
using Orders.Core.Constant;
using Orders.Core.Resources;
using Orders.Infrastructure.Services.Categories;

namespace Orders.API.Controllers
{
    public class CategoryController : BaseController
    {
        private readonly ICategoryService _categoryService;
        private readonly IStringLocalizer<Messages> _localizedMessages;

        public CategoryController(
            ICategoryService categoryService,
            IStringLocalizer<Messages> localizedMessages)
        {
            _categoryService = categoryService;
            _localizedMessages = localizedMessages;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            string? searchKey = null)
        {
            var categories =
                await _categoryService.GetAll(searchKey);

            return Ok(await GetResponse(
                categories,
                _localizedMessages[MessagesKey.WelcomeMessage]));
        }

        [HttpGet]
        public async Task<IActionResult> Get(int id)
        {
            var category =
                await _categoryService.Get(id);

            return Ok(await GetResponse(category));
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateCategoryDto dto)
        {
            var savedId =
                await _categoryService.Create(dto);

            return Ok(await GetResponse(savedId));
        }

        [HttpPut]
        public async Task<IActionResult> Update(
            UpdateCategoryDto dto)
        {
            var savedId =
                await _categoryService.Update(dto);

            return Ok(await GetResponse(savedId));
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var deletedId =
                await _categoryService.Delete(id);

            return Ok(await GetResponse(deletedId));
        }
    }
}
