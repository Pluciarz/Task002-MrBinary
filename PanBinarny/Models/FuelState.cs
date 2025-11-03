using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PanBinarny.Models
{
    public class FuelState
    {
        public double LevelPb95 { get; set; }
        public double LevelLPG { get; set; }

        public FuelState(int LevelPb95, int LevelLPG)
        {
            this.LevelPb95 = LevelPb95;
            this.LevelLPG = LevelLPG;
        }

        public void MaxCapacityPB95()
        {
            LevelPb95 = 45.0;
        }

        public void MaxCapacityLPG()
        {
            LevelLPG = 30.0;
        }
    }
}
