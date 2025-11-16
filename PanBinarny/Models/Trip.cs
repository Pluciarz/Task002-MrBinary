namespace PanBinarny.Models
{
    public class Trip
    {
        public DateTime Date;
        public double DistanceKm;

        public Trip(DateTime date, double distanceKm)
        {
            this.Date = date;
            this.DistanceKm = distanceKm;
        }
    }
}
