using System;

// SRP: класс только хранит данные запроса на оплату
public class PaymentRequest
{
    public decimal Amount { get; }
    public string Currency { get; }
    public string Description { get; }

    public PaymentRequest(decimal amount, string currency, string description)
    {
        Amount = amount;
        Currency = currency;
        Description = description;
    }
}

// SRP: класс только хранит результат оплаты
public class PaymentResult
{
    public bool Success { get; }
    public string Message { get; }
    public string TransactionId { get; }

    public PaymentResult(bool success, string message, string transactionId = null)
    {
        Success = success;
        Message = message;
        TransactionId = transactionId;
    }
}

// ISP: специализированный интерфейс только для обработки платежей
public interface IPaymentProcessor
{
    PaymentResult ProcessPayment(PaymentRequest request);
}

// OCP: добавление нового способа оплаты не требует изменения существующих классов
// LSP: этот класс можно подставить вместо любого IPaymentProcessor
public class CreditCardPaymentProcessor : IPaymentProcessor
{
    public PaymentResult ProcessPayment(PaymentRequest request)
    {
        if (request.Amount <= 0)
            return new PaymentResult(false, "Сумма должна быть больше нуля");

        if (request.Currency != "RUB")
            return new PaymentResult(false, "Карта поддерживает только RUB");

        string transactionId = Guid.NewGuid().ToString();
        return new PaymentResult(true, $"Оплата картой {request.Amount} {request.Currency} успешна", transactionId);
    }
}

// LSP: этот класс также корректен как замена IPaymentProcessor
public class EWalletPaymentProcessor : IPaymentProcessor
{
    public PaymentResult ProcessPayment(PaymentRequest request)
    {
        if (request.Amount <= 0)
            return new PaymentResult(false, "Сумма должна быть больше нуля");

        if (request.Currency != "USD" && request.Currency != "EUR")
            return new PaymentResult(false, "Электронный кошелёк поддерживает только USD или EUR");

        string transactionId = Guid.NewGuid().ToString();
        return new PaymentResult(true, $"Оплата через кошелёк {request.Amount} {request.Currency} успешна", transactionId);
    }
}

// SRP: класс только координирует процесс оплаты, не занимаясь логикой конкретных платежей
// DIP: зависит от абстракции IPaymentProcessor, а не от конкретных реализаций
public class PaymentService
{
    private readonly IPaymentProcessor _paymentProcessor;

    public PaymentService(IPaymentProcessor paymentProcessor)
    {
        _paymentProcessor = paymentProcessor;
    }

    public PaymentResult ProcessPayment(PaymentRequest request)
    {
        Console.WriteLine($"Обработка платежа: {request.Description}, сумма {request.Amount} {request.Currency}");
        var result = _paymentProcessor.ProcessPayment(request);
        Console.WriteLine($"Результат: {result.Message}\n");
        return result;
    }
}

public static class Program
{
    public static void Main()
    {
        var requestRub = new PaymentRequest(1500.00m, "RUB", "Покупка товара");
        var requestUsd = new PaymentRequest(50.00m, "USD", "Подписка на сервис");
        var requestInvalid = new PaymentRequest(-100m, "RUB", "Ошибочный платёж");

        var cardProcessor = new CreditCardPaymentProcessor();
        var walletProcessor = new EWalletPaymentProcessor();

        var paymentServiceWithCard = new PaymentService(cardProcessor);
        var paymentServiceWithWallet = new PaymentService(walletProcessor);

        Console.WriteLine("Оплата картой (RUB)");
        paymentServiceWithCard.ProcessPayment(requestRub);

        Console.WriteLine("Оплата картой (неверная валюта)");
        paymentServiceWithCard.ProcessPayment(requestUsd);

        Console.WriteLine("Оплата кошельком (USD)");
        paymentServiceWithWallet.ProcessPayment(requestUsd);

        Console.WriteLine("Ошибка: отрицательная сумма");
        paymentServiceWithCard.ProcessPayment(requestInvalid);
    }
}