using CST324Lab3MyGuitarShop.api.Abstract;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyGuitarShop.Common.DTOs;
using MyGuitarShop.Data.EFCore.Entities;
using MyGuitarShop.Data.EFCore.Repositories;

namespace CST324Lab3MyGuitarShop.api.Controllers.EFCoreControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsEFCoreController(ProductRepository repository, ILogger<ProductsEFCoreController> logger) 
        : BaseController<ProductDto, Product>(logger, repository)
    {

    }
}
