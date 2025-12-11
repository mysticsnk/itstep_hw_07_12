namespace Task4.IRemoteControl;

public enum ApplianceState
{
    On,
    Off
}

public interface IRemoteControl
{
    void TurnOn();
    void TurnOff();
    void SetChannel(int channel);
}

