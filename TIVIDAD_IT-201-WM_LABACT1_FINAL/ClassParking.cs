using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TIVIDAD_IT_201_WM_LABACT1_FINAL
{
    internal class ClassParking
    {
        public string platenum;
        public string ridetype;
        public int parkedhrs;
        public string assignedslot;
        public double parkingfee;

        public class ParkingRegistry
        {
            public int parkedhrs {  get; set; }
            public string assignedslot { get; set; }
            public string ridetype { get; set; }
            public string platenum { get; set; }
            public double parkingfee { get; private set; }

            private const double ServiceCharge = 20;

        }

        public void Registered(string platenumber, string vehicle, int hours, string slotoccupy)
        {
            platenum = platenumber;
            ridetype = vehicle;
            parkedhrs = hours;
            assignedslot = slotoccupy;
        }

        private double Rating()
        {
            double hourlyrate = 0;

                switch (ridetype.ToLower())
                {
                    case "car":
                        hourlyrate = 50;
                        break;
                    case "motorcycle":
                        hourlyrate = 30;
                        break;
                    case "van":
                        hourlyrate = 70;
                        break;
                    default:
                        hourlyrate = 50;
                        break;
                }
            return hourlyrate;

        }
        private double ComputeFee()
        {
            return Rating() * parkedhrs;
        }

        private double Overtime()
        {
            if (parkedhrs > 8)
            {
                int overtimehrs = parkedhrs - 8;
                return overtimehrs * (Rating() * 0.25);
            }
            return parkedhrs;
        }

        private double Diskky(double subtotal, bool isSenior, bool isEmployee)
        {
            if (isSenior)
                return subtotal * 0.20;
            else if (isEmployee)
                return subtotal * 0.10;

            return 0;
        }

        public double ComputeTotal(bool isSenior, bool isEmployee)
        {
            double fee = ComputeFee();
            double overtime = Overtime();
            double subtotal = fee + overtime + ServiceCharge;
            double discount = Diskky(isSenior, isEmployee, subtotal);
            return subtotal - discount;
        }

        public string GetInfo()
        {
            try
            {
                string platenumber = PlateNum_textBox.text;
            }
        }

        public string GenerateReceipt()
        {
            double finalfee = ComputeFee();
            double finalovertime = Overtime();
            double finalsubtotal = finalfee + finalovertime + ServiceCharge;
            double finaldiscount = Diskky(isSenior, isEmployee, subtotal);
            double finaltotal = finalsubtotal - finaldiscount;
        }
    }
}
