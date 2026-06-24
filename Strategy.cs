using System;
namespace Lab4_Strategy{
    public interface IDiscountStrategy{
        double ApplyDiscount(double price);}
    public class SeasonalDiscount : IDiscountStrategy{
        public double ApplyDiscount(double price) => price * 0.90;}
    public class LoyaltyDiscount : IDiscountStrategy{
        public double ApplyDiscount(double price) => price * 0.85;}
    public class PromotionalDiscount : IDiscountStrategy{
        public double ApplyDiscount(double price) => price * 0.80;}
    public class ShopOrderContext{
        private IDiscountStrategy? _strategy;
        public void SetStrategy(IDiscountStrategy strategy) => _strategy = strategy;
        public double CalculateTotal(double price){
            if (_strategy == null) return price;
            return _strategy.ApplyDiscount(price);}}
    class Program{
        static void Main(string[] args){
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("--- Тестування патерну Strategy ---");
            ShopOrderContext order = new ShopOrderContext();
            double initialPrice = 1000.0;
            Console.WriteLine($"Початкова вартість товару: {initialPrice} грн.");
            order.SetStrategy(new SeasonalDiscount());
            Console.WriteLine($"Ціна з Сезонною знижкою (10%): {order.CalculateTotal(initialPrice)} грн.");
            order.SetStrategy(new PromotionalDiscount());
            Console.WriteLine($"Ціна з Промо-знижкою (20%): {order.CalculateTotal(initialPrice)} грн.");}}}
            // Оновлений функціонал