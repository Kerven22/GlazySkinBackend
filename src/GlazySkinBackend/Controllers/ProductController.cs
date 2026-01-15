using AutoMapper;
using GlazySkin.Domain.UseCases.Product.CreateProduct;
using GlazySkin.Domain.UseCases.Product.DeleteProduct;
using GlazySkin.Domain.UseCases.Product.GetProduct;
using GlazySkin.Domain.UseCases.Product.GetProducts;
using GlazySkin.Domain.UseCases.Product.UpdateProduc;
using GlazySkin.Domain.UseCases.ProductUseCases.Models;
using GlazySkinBackend.Models.Requests.ForPost;
using GlazySkinBackend.Models.Requests.ForUpdate;
using GlazySkinBackend.Models.Responses.ForGet;
using Microsoft.AspNetCore.Mvc;

namespace GlazySkinBackend.Controllers;

[ApiController]
[Route("categories/{categoryId:guid}/products")]
public class ProductController(IMapper _mapper):ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetProducts(
    [FromServices] IGetProductsUseCase getProductsUseCase,
        Guid categoryId, 
        CancellationToken cancellationToken)
    {
        var query = new GetProductsQuery(categoryId);
        var productsDto = await getProductsUseCase.Execute(query, cancellationToken);
        var result = _mapper.Map<IEnumerable<GetProductResponse>>(productsDto);
        return Ok(result); 
    }
    
    [HttpGet("{productId:guid}", Name = "GetProduct")]
    public async Task<IActionResult> GetProduct(
        Guid categoryId,
        Guid productId,
        [FromServices] IGetProductUseCase getProductUseCase,
        CancellationToken cancellationToken)
    {
        var query = new GetProductQuery(categoryId, productId);
        var productDto = await getProductUseCase.Execute(query, cancellationToken);
        var response = _mapper.Map<GetProductResponse>(productDto);
        return Ok(response);
    }

    [HttpPost]
    public async Task<IActionResult> CreateProduct(
        Guid categoryId,
        [FromBody] CreateProductRequest productRequest,
        [FromServices] ICreateProductUseCase createProduct,
        CancellationToken cancellationToken)
    {
        var command = new CreateProductCommand(categoryId, productRequest.Title, productRequest.Price);
        var productDto = await createProduct.Execute(command, cancellationToken); 
        var response = _mapper.Map<GetProductResponse>(productDto);
        return CreatedAtRoute(
            routeName: nameof(GetProduct),
            routeValues: new { categoryId = response.CategoryId, productId = response.ProductId },
            value: response);
    }

    [HttpPut("{productId:guid}")]
    public async Task<IActionResult> UpdateProduct(
        Guid categoryId,
        Guid productId,
        [FromServices] IUpdateProductUseCase updateProduct,
        [FromBody] UpdateProductRequest updateProductRequest,
        CancellationToken cancellationToken)
    {
        var command = new UpdateProductCommand(categoryId, productId, updateProductRequest.Title,
            updateProductRequest.Price);
        var productDto = await updateProduct.Execute(command, cancellationToken);
        return Ok(_mapper.Map<GetProductResponse>(productDto)); 
    }

    [HttpDelete("{productId:guid}")]
    public async Task<IActionResult> DeleteProduct(
        Guid categoryId,
        Guid productId,
        [FromServices] IDeleteProductUseCase deleteProduct,
        CancellationToken cancellationToken)
    {
        var command = new DeleteProductCommand(categoryId, productId);
        await deleteProduct.Execute(command, cancellationToken);
        return NoContent(); 
    }
    
    [HttpPatch]
    public async Task<IActionResult> UpdatePartiallyProduct()
    {
        return Ok(); 
    }
}
