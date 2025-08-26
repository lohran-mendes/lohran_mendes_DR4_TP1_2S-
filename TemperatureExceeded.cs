namespace lohran_mendes_DR4_TP1;

public class TemperatureExceeded(float temperature)
{
    private float Temperature { get; } = temperature;

    public void CheckTemperature()
    {
        Action alert = AlertTemperature;
        if (!(Temperature > 100)) Console.WriteLine($"A temperatura de {Temperature}°C é aceita.");
        else alert();
    }

    private void AlertTemperature()
    {
        if (!(Temperature > 40)) return;
        Console.WriteLine("ALERTA!!!");
        Console.WriteLine($"A temperatura de {Temperature}°C excede o limite permitido!");
    }
}