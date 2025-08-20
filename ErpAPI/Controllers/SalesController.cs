using System;

namespace ErpAPI.Controllers

{
    [ApiController]
    [Route("[controller]")]
    public class SaleController : ControllerBase
    {
        private ISaleService _saleService;

        public SaleController(ISaleService saleService)
        {
             _saleService = saleService;
        }

        [HttpGet(Name = "GetSale")]
        public IActionResult GetSale()
        {
            List<Sale> sale = _saleService.GetSale();
            return Ok(sale);
        }
        
        [HttpPost(Name = "CreateSale")]
        public IActionResult Postsale([FromBody] Sale sale)
        {
            _saleService.CreateSale(sale);
            return Ok();
        }
    }
}
