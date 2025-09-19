using Grocery.Core.Interfaces.Repositories;
using Grocery.Core.Interfaces.Services;
using Grocery.Core.Models;

namespace Grocery.Core.Services
{
    public class GroceryListService : IGroceryListService
    {
        private readonly IGroceryListRepository _groceryRepository;
        private readonly IProductRepository _productRepository;
        private readonly IGroceryListItemsService _groceryListItemsService;

        public GroceryListService(
            IGroceryListRepository groceryRepository,
            IProductRepository productRepository,
            IGroceryListItemsService groceryListItemsService)
        {
            _groceryRepository = groceryRepository;
            _productRepository = productRepository;
            _groceryListItemsService = groceryListItemsService;
        }

        public List<GroceryList> GetAll()
        {
            return _groceryRepository.GetAll();
        }

        public GroceryList Add(GroceryList item)
        {
            return _groceryRepository.Add(item);
        }

        public GroceryList? Delete(GroceryList item)
        {
            return _groceryRepository.Delete(item);
        }

        public GroceryList? Get(int id)
        {
            return _groceryRepository.Get(id);
        }

        public GroceryList? Update(GroceryList item)
        {
            return _groceryRepository.Update(item);
        }

        // UC05 - beschikbare producten ophalen
        public List<Product> GetAvailableProducts(int groceryListId)
        {
            var allProducts = _productRepository.GetAll();
            var groceryList = _groceryRepository.Get(groceryListId);

            if (groceryList == null)
                throw new InvalidOperationException("Boodschappenlijst bestaat niet.");

            // alle producten die voorraad hebben en nog NIET op de lijst staan
            var availableProducts = allProducts
                .Where(p => p.Stock > 0 && !groceryList.Items.Any(i => i.ProductId == p.Id))
                .ToList();

            return availableProducts;
        }

        // UC05 - product toevoegen via GroceryListItemsService
        public void AddProduct(int groceryListId, int productId)
        {
            var availableProducts = GetAvailableProducts(groceryListId);
            var product = availableProducts.FirstOrDefault(p => p.Id == productId);

            if (product == null)
                throw new InvalidOperationException("Product niet beschikbaar of al op de lijst.");

            // via GroceryListItemsService toevoegen
            _groceryListItemsService.AddItemToList(groceryListId, product);

            // optioneel: voorraad bijwerken
            product.Stock--;
            _productRepository.Update(product);
        }
    }
}

