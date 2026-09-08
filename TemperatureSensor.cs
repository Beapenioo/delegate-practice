public class TemperatureSensor
{
    public event Action<double>? OnHighTemperature;

    public void CheckTemperature(double temp)
    {
        if (temp > 40)
        {
            OnHighTemperature?.Invoke(temp);
        }
    }
}

