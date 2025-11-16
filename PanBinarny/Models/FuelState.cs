namespace PanBinarny.Models
{
    public class FuelState
    {
        public double Pb95Level;
        public double LpgLevel;

        public FuelState(double pb95Level, double lpgLevel)
        {
            this.Pb95Level = pb95Level;
            this.LpgLevel = lpgLevel;
        }
    }
}
