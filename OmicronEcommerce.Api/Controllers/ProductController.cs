using Microsoft.AspNetCore.Mvc;
using OmicronECommerce.Application.Interfaces;
using OmicronECommerce.Application.Products.DTOs;

namespace OmicronECommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateProductRequest request)
    {
        var id = await _productService.CreateAsync(request);
        return Ok(id);
    }

    [HttpGet("GetAllProducts")]
    public async Task<IActionResult> GetAll()
    {
        var products = await _productService.GetAllAsync();
        return Ok(products);
    }

    [HttpGet("GetProductById")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var product = await _productService.GetByIdAsync(id);

        if (product == null)
            return NotFound();

        return Ok(product);
    }

    [HttpPut("UpdateProductById")]
    public async Task<IActionResult> Update(Guid id, UpdateProductRequest request)
    {
        await _productService.UpdateAsync(id, request);
        return NoContent();
    }

    [HttpDelete("DeleteProduct")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _productService.DeleteAsync(id);
        return NoContent();
    }

    [HttpPatch("MakeProductLive")]
    public async Task<IActionResult> MakeLive(Guid id)
    {
        await _productService.MakeLiveAsync(id);
        return NoContent();
    }

    [HttpPatch("MakeProductPassive")]
    public async Task<IActionResult> MakePassive(Guid id)
    {
        await _productService.MakePassiveAsync(id);
        return NoContent();
    }

    [HttpGet("ProductFilter")]
    public async Task<IActionResult> Filter([FromQuery] ProductFilterRequest request)
    {
        var products = await _productService.FilterAsync(request);
        return Ok(products);
    }
}