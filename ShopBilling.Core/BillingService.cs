namespace ShopBilling.Core;

public class BillingService
{
    public decimal GetSubtotal(List<CartItem> items)
    {
        ArgumentNullException.ThrowIfNull(items);

        decimal subtotal = 0;
        foreach (CartItem item in items)
        {
            subtotal += item.Price * item.Quantity;
        }

        return subtotal;
    }

    public decimal GetDiscount(decimal subtotal, string? coupon)
    {
        if (string.Equals(coupon?.Trim(), "SAVE10", StringComparison.OrdinalIgnoreCase) && subtotal >= 1000)
        {
            return subtotal * 0.10m;
        }

        return 0;
    }

    public decimal GetTotal(decimal subtotal, decimal discount)
    {
        decimal gst = (subtotal - discount) * 0.18m;
        return subtotal - discount + gst;
    }
}