using myclass;
using Newtonsoft.Json;
using HtmlAgilityPack;
using System.Runtime.CompilerServices;
using static lab9.SmartHome;
using static lab9.SmartHome.TemperatureSensor;
namespace lab9

{
    internal class Program
    {

        //public delegate void MessageHandler(string text);
        //public delegate void NumberHandler(int number);
        
        static void Main(string[] args)
        {
            var tempSensor = new TemperatureSensor();
            var motionSensor = new MotionSensor();
            var smartLight = new SmartLight();

            tempSensor.OnOverheat += Notifier.SendTemperatureAlert;
            motionSensor.OnMotionDetected += Notifier.LogMotionEvent;
            motionSensor.OnMotionDetected += smartLight.TurnON;
            Console.WriteLine("=== Симуляция умного дома ===");

            motionSensor.DetectMotion(true);
            smartLight.TurnON("Обнаружение движения");
            Thread.Sleep(3000);
            smartLight.TurnOff();
            //tempSensor.CheckTemperature(15);
            //tempSensor.CheckTemperature(35);
            //motionSensor.DetectMotion(false);
            //motionSensor.DetectMotion(true);
            //Player player = new();
            //player.OnDeath += PlayerDie;
            //player.OnDeath += ShowGame;
            //player.TakeDamage(100);

            //MessageHandler handler = ShowMessage;
            //handler("Hello");
            //NumberHandler handler2 = Double;
            //handler2 += Square;
            //handler2(15);
            //int? number = null;
            //Console.WriteLine(number);
            //number = 10;
            //Console.WriteLine(number);
            //string name = null;
            //Console.WriteLine((name?.Length));
            //string? name2 = null;
            //string result = name ?? "Default";
            //Console.WriteLine{result};
            //Console.Write("Введите URL сайта:");
            //string? url = Console.ReadLine();
            //if (!string.IsNullOrWhiteSpace(url)) {
            //    try {
            //        HttpClient client = new HttpClient();
            //        string html = await client.GetStringAsync(url);
            //        HtmlDocument doc = new HtmlDocument();
            //        doc.LoadHtml(html);
            //        var titleNode = doc.DocumentNode.SelectSingleNode("//title");
            //        if (titleNode != null) {
            //            Console.WriteLine($"Заголовок страницы:{titleNode.InnerText}");
            //        } else {
            //            Console.WriteLine("Заголовок страницы не найден");
            //        }

            //    }
            //    catch(Exception ex) {
            //        Console.WriteLine("Ошибка: "+ ex.Message);
            //    }
            //}
            //else {
            //    Console.WriteLine("URL не может быть пустым. ");
            }
        //static void ShowMessage(string text) {
        //    Console.WriteLine("$Message: {message}");
        //}
        //static void Double(int num) {
        //    Console.WriteLine($"Удвоенно: {num*2}");
        //    }
        //    static void Square(int num) {
        //    Console.WriteLine($"Квадрат:{num*num}");
        //}
        //static void ShowGame() {
        //    Console.WriteLine("Game Over");

        //}
        //static void PlayerDie() {
        //    Console.WriteLine("Враги победили");
        //}
            //Person anton = new("Anton");
            //Fruit apple = new() { Name = "Яблоко", Quantity = 5 };
            //string json = JsonConvert.SerializeObject(apple);
            //Console.WriteLine("B JSON"+json);
            //var deserialized = JsonConvert.DeserializeObject<Fruit>(json);
            //Console.WriteLine($"Объект: {deserialized?.Name}-{deserialized?.Quantity}шт.");
        //}
    }
}
