using Task4.Appliances;

var coolTv = new Tv {Name = "CoolTV", CurrentChannel = 4};
var coolRadio = new Radio {Name = "CoolRadio", CurrentChannel = 1};

Console.WriteLine("--- Before pashalochka --- ");
coolTv.Print();
coolRadio.Print();

coolTv.SetChannel(14);
coolRadio.SetChannel(88);
coolTv.TurnOn();
coolRadio.TurnOn();

Console.WriteLine("--- After pashalochka --- ");
coolTv.Print();
coolRadio.Print();
