using AutoMapper;
using GlazySkin.Domain.UseCases.Category.DeleteCategory;
using GlazySkin.Domain.UseCases.Category.GetCategories;
using GlazySkin.Domain.UseCases.Category.GetCategory;
using GlazySkin.Domain.UseCases.Category.UpdateCategory;
using GlazySkin.Domain.UseCases.Category.UpdateCategoryPartially;
using GlazySkinBackend.Domain.Models;
using GlazySkinBackend.Models.Requests.ForPost;
using GlazySkinBackend.Models.Requests.ForUpdate;
using MediatR;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;

namespace GlazySkinBackend.Controllers
{
    [ApiController]
    [Route("categories")]
    public class CategoryController(IMapper _mapper, ISender _sender):ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<CategoryDto>), 200)]
        public async Task<IActionResult> GetCategories(
            CancellationToken cancellationToken)
        {
            var query = new GetCategoriesQuery();
            var categories = await _sender.Send(query,cancellationToken); 
            return Ok(categories); 
        }

        [HttpGet("{Id:guid}", Name = nameof(GetSingleCategory))]
        [ProducesResponseType(typeof(CategoryDto), 200)]
        public async Task<IActionResult> GetSingleCategory(
            Guid Id, CancellationToken cancellationToken)
        {
            var command = new GetCategoryCommand(Id); 
            var category = await _sender.Send(command, cancellationToken);
            return Ok(category); 
        }

        [HttpPost]  //This endpoint only for admin
        public async Task<IActionResult> CreateCategory(
            [FromBody]CreateCategoryRequest request,
            CancellationToken cancellationToken)
        {
            var categoryDto = await _sender.Send(new CreateCategoryCommand(request.Title), cancellationToken);
            return CreatedAtRoute(
                routeName:nameof(GetSingleCategory),
                routeValues:new{Id=categoryDto.Id},
                value: categoryDto); 
        }

        
        [HttpPut("{categoryId:guid}")]  //This endpoint only for admin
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

        [HttpDelete("{categoryId:guid}")]   //This endpoint only for admin
        public async Task<IActionResult> DeleteCategory(
            Guid categoryId,
            CancellationToken cancellationToken)
        {
            var command = new DeleteCategoryCommand(categoryId);
            await _sender.Send(command, cancellationToken); 
            return NoContent(); 
        }
        
        [HttpPatch("{categoryId:guid}")]  //This endpoint only for admin
        public async Task<IActionResult> UpadatePartiallyCategory(
            Guid categoryId, 
            [FromBody] JsonPatchDocument<CategoryDto> updateCategoryPartially, 
            [FromServices] IUpdateCategoryPartiallyUseCase updateCategoryPartiallyUseCase,
            CancellationToken cancellationToken)
        {
            if (updateCategoryPartially == null)
            {
                return NoContent(); 
            }
            var resutl = await updateCategoryPartiallyUseCase.Execute(categoryId, updateCategoryPartially, cancellationToken); 
            return Ok(resutl); 
        }
    }
}
