
using ShopBilling.Core;

var billing = new BillingService();

PrintBill("Bill 1", null,
    [new("Keyboard", 800, 1), new("Mouse", 400, 2)]);

PrintBill("Bill 2", "save10",
    [new("Notebook", 50, 10), new("Bag", 500, 1)]);

PrintBill("Bill 3", "SAVE10",
    [new("Pen", 10, 5)]);

void PrintBill(string title, string? coupon, List<CartItem> items)
{
    decimal subtotal = billing.GetSubtotal(items);
    decimal discount = billing.GetDiscount(subtotal, coupon);
    decimal total = billing.GetTotal(subtotal, discount);

    Console.WriteLine(
        $"{title}: {subtotal:F2} | {discount:F2} | {total:F2}");
}
