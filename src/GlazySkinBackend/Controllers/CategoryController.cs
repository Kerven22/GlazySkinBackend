using AutoMapper;
using GlazySkin.Domain.UseCases.Category.DeleteCategory;
using GlazySkin.Domain.UseCases.Category.GetCategories;
using GlazySkin.Domain.UseCases.Category.GetCategory;
using GlazySkin.Domain.UseCases.Category.UpdateCategory;
using GlazySkinBackend.Models.Requests.ForPost;
using GlazySkinBackend.Models.Requests.ForUpdate;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GlazySkinBackend.Controllers
{
    [ApiController]
    [Route("categories")]
    public class CategoryController(IMapper _mapper, ISender _sender):ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetCategories(
            CancellationToken cancellationToken)
        {
            var query = new GetCategoriesQuery();
            var categories = await _sender.Send(query,cancellationToken); 
            return Ok(categories); 
        }

        [HttpGet("{Id:guid}", Name = nameof(GetSingleCategory))]
        public async Task<IActionResult> GetSingleCategory(
            Guid Id, CancellationToken cancellationToken)
        {
            var command = new GetCategoryCommand(Id); 
            var category = await _sender.Send(command, cancellationToken);
            return Ok(category); 
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory(
            [FromBody]CreateCategoryRequest request,
            CancellationToken cancellationToken)
        {
            var command = new CreateCategoryCommand(request.Title); 
            var categoryDto = await _sender.Send(command, cancellationToken);
            return CreatedAtRoute(
                routeName:nameof(GetSingleCategory),
                routeValues:new{Id=categoryDto.Id},
                value: categoryDto); 
        }

        
        [HttpPut("{categoryId:guid}")]
        public async Task<IActionResult> UpdateCategory(
            Guid categoryId,
            [FromBody] UpdateCategoryRequest updateCategoryRequest,
            CancellationToken cancellationToken)
        {
            var command = new UpdateCategoryCommand(categoryId,updateCategoryRequest.Title);
            var categoryDto = await _sender.Send(command, cancellationToken);
            var result = _mapper.Map<UpdateCategoryResponse>(categoryDto); 
            return Ok(result); 
        }

        [HttpDelete("{categoryId:guid}")]
        public async Task<IActionResult> DeleteCategory(
            Guid categoryId,
            CancellationToken cancellationToken)
        {
            var command = new DeleteCategoryCommand(categoryId);
            await _sender.Send(command, cancellationToken); 
            return NoContent(); 
        }
        
        [HttpPatch]
        public async Task<IActionResult> UpadatePartiallyCategory()
        {
            return Ok(); 
        }
        
    }
}
