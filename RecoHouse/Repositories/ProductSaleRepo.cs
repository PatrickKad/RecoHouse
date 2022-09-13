using Microsoft.EntityFrameworkCore;
using NuGet.Protocol.Core.Types;
using RecoHouse.Data;
using RecoHouse.Entities;
using RecoHouse.Repositories.Interfaces;

namespace RecoHouse.Repositories
{
    public class ProductSaleRepo : Repository<ProductSale>, IProductSaleRepo
    {
        public ProductSaleRepo(ApplicationDbContext context) : base(context)
        {
        }

        public void AddProductSale(ProductSale productSale)
        {
            Insert(productSale);
            Context.SaveChanges();
        }
        public void ApproveProduct(int productId)
        {
            var product = GetByID(productId);
            product.Approved = true;
            product.RecStatus = "A";

            Update(product);

            Context.SaveChanges();
        }

        public void CancelProduct(int productId)
        {
            var product = GetByID(productId);

            if(product.RecStatus == "D")
            {
                product.RecStatus = "A";
            }
            else
            {
                product.RecStatus = "D";
            }

            Update(product);

            Context.SaveChanges();
        }

        public void DisApproveProduct(int productId)
        {
            var product = GetByID(productId);
            product.Approved = false;

            Update(product);

            Context.SaveChanges();
        }

        public void EditProductSale(ProductSale productSale)
        {
            Update(productSale);
            Context.SaveChanges();
        }
    }
}
