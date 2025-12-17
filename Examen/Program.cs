using System;

namespace OrderProcessingSystem
{
    
    public interface IDeliveryMethod
    {
        double CalculateCost();
        string TrackStatus();
    }

    // доставка

    public class CourierDelivery : IDeliveryMethod
    {
        public double CalculateCost()
        {
            return 1500;
        }

        public string TrackStatus()
        {
            return "Курьер в пути";
        }
    }

    public class PickupDelivery : IDeliveryMethod
    {
        public double CalculateCost()
        {
            return 0;
        }

        public string TrackStatus()
        {
            return "Готово к самовывозу";
        }
    }

    public class PostalDelivery : IDeliveryMethod
    {
        public double CalculateCost()
        {
            return 800;
        }

        public string TrackStatus()
        {
            return "Отправлено почтой";
        }
    }

   // оплата
    public interface IPaymentMethod
    {
        void ProcessPayment();
        void Refund();
        bool ConfirmPayment();
    }

 

    public class CardPayment : IPaymentMethod
    {
        public void ProcessPayment()
        {
            Console.WriteLine("Оплата картой обработана");
        }

        public void Refund()
        {
            Console.WriteLine("Возврат на карту выполнен");
        }

        public bool ConfirmPayment()
        {
            return true;
        }
    }

    public class CashPayment : IPaymentMethod
    {
        public void ProcessPayment()
        {
            Console.WriteLine("Оплата наличными при получении");
        }

        public void Refund()
        {
            Console.WriteLine("Возврат наличными выполнен");
        }

        public bool ConfirmPayment()
        {
            return true;
        }
    }

    public class OnlinePayment : IPaymentMethod
    {
        public void ProcessPayment()
        {
            Console.WriteLine("Онлайн-оплата выполнена");
        }

        public void Refund()
        {
            Console.WriteLine("Онлайн-возврат выполнен");
        }

        public bool ConfirmPayment()
        {
            return true;
        }
    }

    // фабрика 
    public interface IOrderFactory
    {
        IDeliveryMethod CreateDelivery();
        IPaymentMethod CreatePayment();
    }


    public class OnlineOrderFactory : IOrderFactory
    {
        public IDeliveryMethod CreateDelivery()
        {
            return new CourierDelivery();
        }

        public IPaymentMethod CreatePayment()
        {
            return new OnlinePayment();
        }
    }

    public class PickupOrderFactory : IOrderFactory
    {
        public IDeliveryMethod CreateDelivery()
        {
            return new PickupDelivery();
        }

        public IPaymentMethod CreatePayment()
        {
            return new CashPayment();
        }
    }

  //заказ
    public class Order
    {
        private readonly IDeliveryMethod _delivery;
        private readonly IPaymentMethod _payment;

        public Order(IDeliveryMethod delivery, IPaymentMethod payment)
        {
            _delivery = delivery;
            _payment = payment;
        }

        public void Process()
        {
            Console.WriteLine($"Стоимость доставки: {_delivery.CalculateCost()} тг");
            Console.WriteLine($"Статус доставки: {_delivery.TrackStatus()}");

            _payment.ProcessPayment();
            Console.WriteLine($"Платеж подтвержден: {_payment.ConfirmPayment()}");
        }
    }

    // мэйн

    class Program
    {
        static void Main()
        {
            
            IOrderFactory factory = new OnlineOrderFactory();

            IDeliveryMethod delivery = factory.CreateDelivery();
            IPaymentMethod payment = factory.CreatePayment();

            Order order = new Order(delivery, payment);
            order.Process();

            Console.ReadLine();
        }
    }
}


// в проекте реализовал паттерн фабрику позволяет создавать связанные объекты доставки и оплат

