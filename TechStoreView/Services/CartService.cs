using Microsoft.JSInterop;
using System.Text.Json;
using TechStoreModel.Models.Products;

namespace TechStore.Services;

public class CartService
{
    private readonly IJSRuntime _jsRuntime;
    private List<CartItem> _cartItems = new();
    private const string CartCookieName = "techstore_cart";
    private bool _initialized = false;

    public event Action? OnCartChanged;

    public CartService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public async Task InitializeAsync()
    {
        if (_initialized) return;

        try
        {
            var cartJson = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", CartCookieName);
            if (!string.IsNullOrEmpty(cartJson))
            {
                _cartItems = JsonSerializer.Deserialize<List<CartItem>>(cartJson) ?? new();
            }
        }
        catch
        {
            _cartItems = new();
        }

        _initialized = true;
    }

    public async Task AddToCartAsync(Product product, int quantity = 1)
    {
        await InitializeAsync();

        var existingItem = _cartItems.FirstOrDefault(i => i.ProductId == product.Id);
        if (existingItem != null)
        {
            existingItem.Quantity += quantity;
        }
        else
        {
            _cartItems.Add(new CartItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                ProductBrand = product.Brand,
                ProductPrice = product.Price,
                ProductPicture = product.Picture,
                Quantity = quantity
            });
        }

        await SaveCartAsync();
        OnCartChanged?.Invoke();
    }

    public async Task RemoveFromCartAsync(int productId)
    {
        await InitializeAsync();

        var item = _cartItems.FirstOrDefault(i => i.ProductId == productId);
        if (item != null)
        {
            _cartItems.Remove(item);
            await SaveCartAsync();
            OnCartChanged?.Invoke();
        }
    }

    public async Task UpdateQuantityAsync(int productId, int quantity)
    {
        await InitializeAsync();

        var item = _cartItems.FirstOrDefault(i => i.ProductId == productId);
        if (item != null)
        {
            if (quantity <= 0)
            {
                await RemoveFromCartAsync(productId);
            }
            else
            {
                item.Quantity = quantity;
                await SaveCartAsync();
                OnCartChanged?.Invoke();
            }
        }
    }

    public async Task ClearCartAsync()
    {
        await InitializeAsync();
        _cartItems.Clear();
        await SaveCartAsync();
        OnCartChanged?.Invoke();
    }

    public async Task<List<CartItem>> GetCartItemsAsync()
    {
        await InitializeAsync();
        return _cartItems;
    }

    public async Task<int> GetCartCountAsync()
    {
        await InitializeAsync();
        return _cartItems.Sum(i => i.Quantity);
    }

    public async Task<decimal> GetCartTotalAsync()
    {
        await InitializeAsync();
        return _cartItems.Sum(i => i.ProductPrice * i.Quantity);
    }

    private async Task SaveCartAsync()
    {
        try
        {
            var cartJson = JsonSerializer.Serialize(_cartItems);
            await _jsRuntime.InvokeVoidAsync("localStorage.setItem", CartCookieName, cartJson);
        }
        catch
        {
        }
    }
}

public class CartItem
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductBrand { get; set; } = string.Empty;
    public decimal ProductPrice { get; set; }
    public string ProductPicture { get; set; } = string.Empty;
    public int Quantity { get; set; }
}
