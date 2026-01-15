using AutoMapper;
using GlazySkin.Domain.UseCases.Category.CreateCategory;
using GlazySkin.Domain.UseCases.Category.DeleteCategory;
using GlazySkin.Domain.UseCases.Category.GetCategories;
using GlazySkin.Domain.UseCases.Category.GetCategory;
using GlazySkin.Domain.UseCases.Category.UpdateCategory;
using GlazySkinBackend.Models.Requests.ForPost;
using GlazySkinBackend.Models.Requests.ForUpdate;
using Microsoft.AspNetCore.Mvc;

namespace GlazySkinBackend.Controllers
{
    [ApiController]
    [Route("categories")]
    public class CategoryController(IMapper _mapper):ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetCategories(
            [FromServices] IGetCategoriesUseCase getCategoryUseCase, 
            CancellationToken cancellationToken)
        {
            var categories = await getCategoryUseCase.Execute(cancellationToken); 
            return Ok(categories); 
        }

        [HttpGet("{Id:guid}", Name = nameof(GetSingleCategory))]
        public async Task<IActionResult> GetSingleCategory(
            [FromServices] IGetCategoryUseCase getCategoryUseCase,
            Guid Id, CancellationToken cancellationToken)
        {
            var command = new GetCategoryCommand(Id); 
            var category = await getCategoryUseCase.Execute(command, cancellationToken);
            return Ok(category); 
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory(
            [FromServices] ICreateCategoryUseCase categoryUseCase,
            [FromBody]CreateCategoryRequest request,
            CancellationToken cancellationToken)
        {
            var command = new CreateCategoryCommand(request.Title); 
            var categoryDto = await categoryUseCase.Execute(command, cancellationToken);
            return CreatedAtRoute(
                routeName:nameof(GetSingleCategory),
                routeValues:new{Id=categoryDto.Id},
                value: categoryDto); 
        }

        
        [HttpPut("{categoryId:guid}")]
        public async Task<IActionResult> UpdateCategory(
            Guid categoryId,
            [FromBody] UpdateCategoryRequest updateCategoryRequest,
            [FromServices] IUpdateCategoryUseCase updateCategoryUseCase,
            CancellationToken cancellationToken)
        {
            var command = new UpdateCategoryCommand(categoryId,updateCategoryRequest.Title);
            var categoryDto = await updateCategoryUseCase.Execute(command, cancellationToken);
            var result = _mapper.Map<UpdateCategoryResponse>(categoryDto); 
            return Ok(result); 
        }

        [HttpDelete("{categoryId:guid}")]
        public async Task<IActionResult> DeleteCategory(
            Guid categoryId,
            [FromServices] IDeleteCategoryUseCase deleteCategory,
            CancellationToken cancellationToken)
        {
            var command = new DeleteCategoryCommand(categoryId);
            await deleteCategory.Execute(command, cancellationToken); 
            return NoContent(); 
        }
        
        [HttpPatch]
        public async Task<IActionResult> UpadatePartiallyCategory()
        {
            return Ok(); 
        }
        
    }
}
