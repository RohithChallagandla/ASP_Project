using RohithsFoodHub.Models;

namespace RohithsFoodHub.Services;

public static class OrderRules
{
    // Changes the order status and keeps the (simulated) payment in step with it.
    public static void ApplyStatus(Order order, string status)
    {
        order.Status = status;
        var payment = order.Payments.FirstOrDefault();
        if (payment == null) return;

        if (status == OrderStatus.Cancelled && payment.Status == "Paid")
            payment.Status = "Refunded";
        else if (status == OrderStatus.Delivered && payment.Status == "Pending")
        {
            payment.Status = "Paid";           // cash collected on delivery
            payment.PaidAt = DateTime.Now;
        }
        else if (status == OrderStatus.Cancelled && payment.Status == "Pending")
            payment.Status = "Cancelled";
    }
}
