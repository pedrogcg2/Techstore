using Microsoft.JSInterop;
using System.Text.Json;
using TechStoreModel.Models.Products;

namespace TechStore.Services;

public class CartService
{
    private readonly IJSRuntime _jsRuntime;
    private readonly UserStateService _userStateService;
    private List<CartItem> _cartItems = new();
    private const string CartCookiePrefix = "techstore_cart";
    private bool _initialized = false;
    private int? _currentUserId = null;

    public event Action? OnCartChanged;

    public CartService(IJSRuntime jsRuntime, UserStateService userStateService)
    {
        _jsRuntime = jsRuntime;
        _userStateService = userStateService;
    }

    private string GetCartCookieName()
    {
        var userId = _userStateService.CurrentUser?.Id ?? 0;
        return $"{CartCookiePrefix}_{userId}";
    }

    public async Task InitializeAsync()
    {
        var currentUserId = _userStateService.CurrentUser?.Id ?? 0;
        
        // Re-initialize if user changed
        if (_initialized && _currentUserId != currentUserId)
        {
            _initialized = false;
            _cartItems = new();
        }

        if (_initialized) return;

        _currentUserId = currentUserId;

        try
        {
            var cartJson = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", GetCartCookieName());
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

    public async Task RefreshCartAsync()
    {
        _initialized = false;
        await InitializeAsync();
        OnCartChanged?.Invoke();
    }

    public async Task<bool> AddToCartAsync(Product product, int quantity = 1)
    {
        await InitializeAsync();

        var existingItem = _cartItems.FirstOrDefault(i => i.ProductId == product.Id);
        if (existingItem != null)
        {
            if (existingItem.Quantity + quantity > product.Stock)
            {
                return false;
            }
        }
        else
        {
            if (quantity > product.Stock)
            {
                return false; 
            }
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
        return true;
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

    public async Task<bool> UpdateQuantityAsync(int productId, int quantity, uint? maxStock = null)
    {
        await InitializeAsync();

        var item = _cartItems.FirstOrDefault(i => i.ProductId == productId);
        if (item != null)
        {
            if (quantity <= 0)
            {
                await RemoveFromCartAsync(productId);
                return true;
            }
            else
            {
                // Check if quantity exceeds stock if maxStock is provided
                if (maxStock.HasValue && quantity > maxStock.Value)
                {
                    return false; // Cannot update, exceeds stock
                }
                item.Quantity = quantity;
                await SaveCartAsync();
                OnCartChanged?.Invoke();
                return true;
            }
        }
        return false;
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
            await _jsRuntime.InvokeVoidAsync("localStorage.setItem", GetCartCookieName(), cartJson);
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
