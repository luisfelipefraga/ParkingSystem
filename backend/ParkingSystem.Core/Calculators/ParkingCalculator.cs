namespace ParkingSystem.Core.Calculators;

public class ParkingCalculator
{
    public decimal CalculatePrice(
        int totalMinutes,
        decimal initialHourPrice,
        decimal additionalHourPrice)
    {
        if (totalMinutes < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(totalMinutes),
                "O tempo de permanência não pode ser negativo."
            );
        }

        if (initialHourPrice < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(initialHourPrice),
                "O preço da hora inicial não pode ser negativo."
            );
        }

        if (additionalHourPrice < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(additionalHourPrice),
                "O preço da hora adicional não pode ser negativo."
            );
        }

        decimal totalPrice;

        if (totalMinutes <= 30)
        {
            totalPrice = initialHourPrice / 2;
        }
        else if (totalMinutes <= 60)
        {
            totalPrice = initialHourPrice;
        }
        else
        {
            int hours = totalMinutes / 60;
            int remainingMinutes = totalMinutes % 60;

            int multiplier = hours - 1;

            if (remainingMinutes > 10)
            {
                multiplier++;
            }

            totalPrice = initialHourPrice
                + (multiplier * additionalHourPrice);
        }

        return Math.Round(
            totalPrice, 2, MidpointRounding.AwayFromZero
        );
    }
}