using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;
using OnlineShoppingApi.Controllers;
using OnlineShoppingApi.DTOs;
using OnlineShoppingApi.Services;

namespace OnlineShoppingApi.Tests.Controllers;

[TestFixture]
public class ProductsControllerTests
{
    private Mock<IProductService> _productServiceMock = null!;
    private ProductsController _controller = null!;

    [SetUp]
    public void Setup()
    {
        _productServiceMock = new Mock<IProductService>();
        _controller = new ProductsController(_productServiceMock.Object);
    }

    [Test]
    public async Task GetProduct_ExistingProduct_ReturnsOk()
    {
        var product = new ProductDto
        {
            ProductId = 1,
            ProductName = "Wireless Headphones",
            Description = "Bluetooth wireless headphones with noise cancellation.",
            CategoryId = 1,
            CategoryName = "Electronics",
            Price = 2999.99m,
            AvailableQuantity = 25,
            ProductUrl = null
        };

        _productServiceMock
            .Setup(service => service.GetProductAsync(1))
            .ReturnsAsync(product);

        var result = await _controller.GetProduct(1);

        Assert.That(result, Is.TypeOf<OkObjectResult>());

        var okResult = (OkObjectResult)result;
        var returnedProduct = (ProductDto)okResult.Value!;

        Assert.That(returnedProduct.ProductId, Is.EqualTo(1));
        Assert.That(returnedProduct.ProductName, Is.EqualTo("Wireless Headphones"));
        Assert.That(returnedProduct.CategoryName, Is.EqualTo("Electronics"));
        Assert.That(returnedProduct.Price, Is.EqualTo(2999.99m));
        Assert.That(returnedProduct.AvailableQuantity, Is.EqualTo(25));

        _productServiceMock.Verify(
            service => service.GetProductAsync(1),
            Times.Once);
    }

    [Test]
    public async Task GetProduct_NonExistingProduct_ReturnsNotFound()
    {
        _productServiceMock
            .Setup(service => service.GetProductAsync(999))
            .ReturnsAsync((ProductDto)null!);

        var result = await _controller.GetProduct(999);

        Assert.That(result, Is.TypeOf<NotFoundObjectResult>());

        var notFoundResult = (NotFoundObjectResult)result;

        Assert.That(
            notFoundResult.Value,
            Is.EqualTo("Product with ID 999 was not found."));

        _productServiceMock.Verify(
            service => service.GetProductAsync(999),
            Times.Once);
    }
}
