using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1
{
   
    public class DeliveryRobot : Robot
    {
        public enum DeliveryMode
        {
            Flying,
            Driving,
            DeliverBot

        }
        public DeliveryRobot(string robotName, double powerCapacitykWH, double currentPowerkWH, DeliveryMode modeOfDelivery, double maxLoadKG)
            : base(robotName, powerCapacitykWH, currentPowerkWH)
        {
            RobotName = robotName;
            PowercapaciykWH = powerCapacitykWH;
            CurrentPowerkWH = currentPowerkWH;
            ModeOfDelivery = modeOfDelivery;
            MaxLoadKG = maxLoadKG;
        }

        public string RobotName { get; set; }
        public DeliveryMode ModeOfDelivery { get; set; }
        public double MaxLoadKG { get; set; }

        public override string DescribeRobot()
        {
            return $"{RobotName} is a Delivery Robot \n i specialise in {ModeOfDelivery} \n and can carry up to {MaxLoadKG} kg.\n battery info: {DisplayBatteryInformation()}\n capacityinfo: {PowercapaciykWH} kWH\n current power : {CurrentPowerkWH} kWH \n battery level : {GetBatteryPercentage():F2}%";
        }

        public override string DescribeRobotName()
        {
            return $"Delivery Robot Name: {RobotName}";
        }
               




        

    }
}
