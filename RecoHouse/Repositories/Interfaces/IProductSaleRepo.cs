using RecoHouse.Entities;

namespace RecoHouse.Repositories.Interfaces
{
    public interface IProductSaleRepo : IRepository<ProductSale>
    {
        void AddProductSale(ProductSale productSale);
        void ApproveProduct(int productId);
        void CancelProduct(int productId);
        void EditProductSale(ProductSale productSale);
        void DisApproveProduct(int productId);
    }
}
