using System.Diagnostics;
using Core.Flash;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Session;
using RecoHouse.Entities;
using RecoHouse.Models;
using RecoHouse.Repositories.Interfaces;
using RecoHouse.Services.Interfaces;

namespace RecoHouse.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IInterestedRepo _interested;
        private readonly IProductSaleRepo _productSale;
        private readonly IFlasher _flasher;
        private readonly ITokenService _tokenService;
        private readonly IConfiguration _configuration;
        private readonly IGetInTouchRepo _getInTouchRepo;

        public HomeController(ILogger<HomeController> logger
            , IInterestedRepo interested
            , IProductSaleRepo productSale
            , IFlasher flasher
            , ITokenService tokenService
            , IConfiguration configuration
            , IGetInTouchRepo getInTouchRepo
            )
        {
            _logger = logger;
            _interested = interested;
            _productSale = productSale;
            _flasher = flasher;
            _tokenService = tokenService;
            _configuration = configuration;
            _getInTouchRepo = getInTouchRepo;
        }

        public IActionResult Index()
        {
            string token = HttpContext.Session.GetString("Token") ?? String.Empty;
            if (!string.IsNullOrEmpty(token))
            {
                var userName = _tokenService.GetTokenValue(_configuration["Jwt:Key"].ToString(), token);
            }


            ViewBag.Vehicles = _productSale.Get(x => x.Approved && x.RecStatus == "A");
            return View();
        }

        public IActionResult Interested(int productId)
        {
            ViewBag.ProductDetails = _productSale.GetByID(productId);
            return View();
        }

        [HttpPost]
        public IActionResult Interested(Interested interested)
        {
            ViewBag.ProductDetails = _productSale.GetByID(interested.ProductId);
            if (!ModelState.IsValid)
            {
                _flasher.Warning("Please submit all the required forms!");
                return View(interested);
            }
            _interested.AddInterested(interested);
            _flasher.Success("Your request has been successfully submited!");
            return RedirectToAction(nameof(Index));
        }

        public IActionResult ProductSale()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ProductSale(ProductSale productSale)
        {
            if (!ModelState.IsValid) { return View(productSale); }

            await UploadFile(productSale.UploadedFile);

            productSale.PhotoLocation = productSale.UploadedFile.FileName;

            _productSale.AddProductSale(productSale);
            _flasher.Success("Congratulations! Your item will be placed shortly!");
            return RedirectToAction(nameof(Index));
        }

        public IActionResult EditProductSale(int productId)
        {
            var product = _productSale.GetByID(productId);
            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> EditProductSale(ProductSale productSale)
        {
            //var product = _productSale.GetByID(productSale.Id);

            if (!ModelState.IsValid) { return View(productSale); }

            await UploadFile(productSale.UploadedFile);

            productSale.PhotoLocation = productSale.UploadedFile.FileName;

            _productSale.EditProductSale(productSale);
            _flasher.Success("Your have successfully edited the product info!");
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Report()
        {
            ViewBag.ProductSaleReport = _productSale.Get(x=>x.RecStatus == "A");

            ViewBag.InterestedReport = _interested.Get();

            ViewBag.Messages = _getInTouchRepo.Get();
            return View();
        }

        public IActionResult ApproveProductSale(int productId)
        {
            _productSale.ApproveProduct(productId);

            _flasher.Success("The product is now approved!");
            return RedirectToAction(nameof(Report));
        }

        public IActionResult DisApproveProductSale(int productId)
        {
            _productSale.DisApproveProduct(productId);

            _flasher.Success("The product is now approved!");
            return RedirectToAction(nameof(Report));
        }

        public IActionResult CancelProductSale(int productId)
        {
            _productSale.CancelProduct(productId);

            _flasher.Success("The product status is updated!");
            return RedirectToAction(nameof(Report));
        }

        [HttpPost]
        public IActionResult GetInTouch(GetInTouch getInTouch)
        {
            if (!ModelState.IsValid) { return RedirectToAction(nameof(Index), getInTouch); }

            _getInTouchRepo.AddMessage(getInTouch);
            _flasher.Success("Your message is successfully sent!");

            return RedirectToAction(nameof(Index));
        }




        public IActionResult PasswordNotMatched()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public async Task<bool> UploadFile(IFormFile file)
        {
            string path = "";
            try
            {
                if (file.Length > 0)
                {
                    path = Path.GetFullPath(Path.Combine(Environment.CurrentDirectory, "wwwroot/image/UploadedFiles"));
                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }
                    using (var fileStream = new FileStream(Path.Combine(path, file.FileName), FileMode.Create))
                    {
                        await file.CopyToAsync(fileStream);
                    }
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("File Copy Failed", ex);
            }
        }
    }
}