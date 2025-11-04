using System;

namespace PatternsDemo
{
    public interface IReport
    {
        string Generate();
    }

    public class SalesReport : IReport
    {
        public string Generate() => "Отчет по продажам";
    }

    public class ReportDecorator : IReport
    {
        protected IReport _report;
        public ReportDecorator(IReport report)
        {
            _report = report;
        }

        public virtual string Generate()
        {
            return _report.Generate();
        }
    }

    public class FooterReportDecorator : ReportDecorator
    {
        public FooterReportDecorator(IReport report) : base(report) { }

        public override string Generate()
        {
            return base.Generate() + "\nДобавлен нижний колонтитул.";
        }
    }

    public class HeaderReportDecorator : ReportDecorator
    {
        public HeaderReportDecorator(IReport report) : base(report) { }

        public override string Generate()
        {
            return "Добавлен верхний колонтитул.\n" + base.Generate();
        }
    }

    public class TimestampReportDecorator : ReportDecorator
    {
        public TimestampReportDecorator(IReport report) : base(report) { }

        public override string Generate()
        {
            return base.Generate() + $"\nВремя генерации: {DateTime.Now}";
        }
    }

    public interface IInternalDeliveryService
    {
        void Send(string address, string package);
    }

    public class InternalDeliveryService : IInternalDeliveryService
    {
        public void Send(string address, string package)
        {
            Console.WriteLine($"Внутренняя доставка отправляет '{package}' по адресу: {address}");
        }
    }

    public class ExternalLogisticsServiceA
    {
        public void DeliverA(string location, string parcel)
        {
            Console.WriteLine($"Служба A доставляет '{parcel}' по адресу {location}");
        }
    }

    public class ExternalLogisticsServiceB
    {
        public void ShipB(string dest, string item)
        {
            Console.WriteLine($"Служба B перевозит '{item}' в {dest}");
        }
    }

    public class ExternalLogisticsServiceC
    {
        public void ExecuteDelivery(string destination, string goods)
        {
            Console.WriteLine($"Служба C доставляет '{goods}' в {destination}");
        }
    }

    public class LogisticsAdapterA : IInternalDeliveryService
    {
        private ExternalLogisticsServiceA _service;
        public LogisticsAdapterA(ExternalLogisticsServiceA service)
        {
            _service = service;
        }

        public void Send(string address, string package)
        {
            _service.DeliverA(address, package);
        }
    }

    public class LogisticsAdapterB : IInternalDeliveryService
    {
        private ExternalLogisticsServiceB _service;
        public LogisticsAdapterB(ExternalLogisticsServiceB service)
        {
            _service = service;
        }

        public void Send(string address, string package)
        {
            _service.ShipB(address, package);
        }
    }

    public class LogisticsAdapterC : IInternalDeliveryService
    {
        private ExternalLogisticsServiceC _service;
        public LogisticsAdapterC(ExternalLogisticsServiceC service)
        {
            _service = service;
        }

        public void Send(string address, string package)
        {
            _service.ExecuteDelivery(address, package);
        }
    }

    public static class DeliveryServiceFactory
    {
        public static IInternalDeliveryService GetService(string type)
        {
            switch (type?.ToLower())
            {
                case "internal":
                    return new InternalDeliveryService();
                case "a":
                    return new LogisticsAdapterA(new ExternalLogisticsServiceA());
                case "b":
                    return new LogisticsAdapterB(new ExternalLogisticsServiceB());
                case "c":
                    return new LogisticsAdapterC(new ExternalLogisticsServiceC());
                default:
                    throw new ArgumentException("Unknown delivery service type");
            }
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Декоратор ===");
            IReport report = new SalesReport();
            report = new HeaderReportDecorator(report);
            report = new FooterReportDecorator(report);
            report = new TimestampReportDecorator(report);
            Console.WriteLine(report.Generate());

            Console.WriteLine("\n=== Адаптер ===");
            Console.Write("Введите тип службы доставки (internal / A / B / C): ");
            string? type = Console.ReadLine();
            var service = DeliveryServiceFactory.GetService(type);
            service.Send("Алматы, ул. Абая 10", "Посылка #42");
        }
    }
}
