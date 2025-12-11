namespace Task4.Appliances;
using Task4.IRemoteControl;

public class Tv : IRemoteControl
{
    public string Name { get; set; }
    public int CurrentChannel { get; set; }
    private ApplianceState state = ApplianceState.Off;

    public void TurnOn()
    {
        state = ApplianceState.On;
    }

    public void TurnOff()
    {
        state = ApplianceState.Off;
    }

    public void SetChannel(int channel)
    {
        CurrentChannel = channel;
    }

    public void Print()
    {
        string status = state == ApplianceState.On ? "on" : "off";
        Console.WriteLine($"{Name} on channel {CurrentChannel} is currently {status}");
    }
}