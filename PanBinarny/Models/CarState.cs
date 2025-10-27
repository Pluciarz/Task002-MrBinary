using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PanBinarny.Models
{
    public class CarState
    {
        public FuelState Fuel {  get; init; }
        public Trip Trip { get; init; }
    }
}
