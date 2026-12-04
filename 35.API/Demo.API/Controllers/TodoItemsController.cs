using Demo.API.Errors;
using Demo.API.Models.Dtos;
using Demo.Core.Abstractions;
using Demo.Core.Entities;
using Demo.Core.Models;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace Demo.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoItemsController : ControllerBase
    {
        //private readonly IGenericRepository<TodoItem> _repository;
        private readonly ITodoItemRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public TodoItemsController(IUnitOfWork unitOfWork)
        {
            _repository = unitOfWork.CustomRepository<ITodoItemRepository>();
            _unitOfWork = unitOfWork;
        }

        // create = httpPost
        // api/TodoItems
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTodoItemDto createTodoItemDto, CancellationToken cancellationToken)
        {
            //TodoItem item = new()
            //{
            //    Title = createTodoItemDto.Title,
            //    Description = createTodoItemDto.Description,
            //    DueDate = createTodoItemDto.DueDate,
            //    CreatedAt = DateTime.UtcNow,
            //    CategoryId = createTodoItemDto.CategoryId,
            //};

            TodoItem item = createTodoItemDto.Adapt<TodoItem>();
            item.CreatedAt = DateTime.UtcNow;

            _repository.Add(item);
            await _unitOfWork.CommitAsync(cancellationToken);

            //return Created();

            return CreatedAtAction(nameof(GetById), new { item.Id }, item);
        }

        // api/TodoItems
        [HttpGet]
        public async Task<IActionResult> Get(CancellationToken cancellationToken)
        {
            var data = await _repository.GetTodoItemsWithCategories(cancellationToken);

            //var dto = data.Select(i => new TodoItemToReturnDto()
            //{
            //    Title = i.Title
            //})

            var dto = data.Adapt<List<TodoItemToReturnDto>>();
            // 200
            return Ok(dto);
        }

        // api/TodoItems/id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] int id, CancellationToken cancellationToken)
        {
            TodoItem? item = await _repository.GetTodoItemWithCategory(id, cancellationToken);
            // 404
            if (item is null) return NotFound(new ApiResponse(StatusCodes.Status404NotFound, $"Item with Code '{id}' not found"));

            //200
            return Ok(item);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateAsync([FromBody] TodoItem itemToUpdate, CancellationToken cancellationToken)
        {
            TodoItem? item = await _repository.GetById(itemToUpdate.Id, cancellationToken);
            // 404
            if (item is null) return NotFound(new ApiResponse(StatusCodes.Status404NotFound, $"Item with Code '{itemToUpdate.Id}' not found"));

            item.Title = itemToUpdate.Title;
            item.Description = itemToUpdate.Description;
            item.DueDate = itemToUpdate.DueDate;
            item.IsCompleted = itemToUpdate.IsCompleted;

            _repository.Update(itemToUpdate);
            await _unitOfWork.CommitAsync(cancellationToken);

            // 204
            return NoContent();
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> MarkTaskAsCompletedAsync([FromRoute] int id, CancellationToken cancellationToken)
        {
            TodoItem? item = await _repository.GetById(id, cancellationToken);
            // 404
            if (item is null) return NotFound(new ApiResponse(StatusCodes.Status404NotFound, $"Item with Code '{id}' not found"));

            item.IsCompleted = true;
            _repository.Update(item);
            await _unitOfWork.CommitAsync(cancellationToken);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
        {
            int result = await _repository.DeleteByIdAsync(id, cancellationToken);

            return result > 0 ? NoContent() : NotFound(new ApiResponse(StatusCodes.Status404NotFound, $"Item with Code '{id}' not found"));
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateCategoryWithNewItem(CrateItemWithCat cat, CancellationToken cancellationToken)
        {
            var categoryDto = cat.categoryDto;
            var createTodoItemDto = cat.createTodoItemDto;
            await _unitOfWork.ExecuteInTransactionAsync( async () =>
            {
                Category category = new()
                {
                    Name = categoryDto.Name,
                    Description = categoryDto.Description,
                };
                _unitOfWork.Repository<Category>().Add(category);
                await _unitOfWork.CommitAsync(cancellationToken);

                //throw new NotImplementedException();

                TodoItem item = new()
                {
                    Title = createTodoItemDto.Title,
                    Description = createTodoItemDto.Description,
                    DueDate = createTodoItemDto.DueDate,
                    CreatedAt = DateTime.UtcNow,
                    CategoryId = category.Id,
                };
                _repository.Add(item);
                await _unitOfWork.CommitAsync(cancellationToken);
            }, cancellationToken);


            return Ok();
        }

        public class CrateItemWithCat
        {
            public CreateCategoryDto categoryDto { get; set; }
            public CreateTodoItemDto createTodoItemDto { get; set; }
        }

        // pagination 

        [HttpPost("pagination")] // post as get
        public async Task<IActionResult> GetPagenatedData([FromBody]PaginationDetiles paginationDetiles)
        {
            return Ok(await _repository.GetWithPagination(paginationDetiles));
        }
    }
}
