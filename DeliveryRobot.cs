using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1
{
    //    Create a derived class named DeliveryRobot that extends Robot.
    //Additional Members:
    //ModeOfDelivery (Enum - DeliveryMode)
    //MaxLoadKG(double)
    //Override the abstract method DescribeRobot() –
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
        //        Add a new method to DeliveryRobot named DownloadSkill.This will take a


        public void DownloadSkill(HouseholdSkill skill)
        {
            // This method is not applicable for DeliveryRobot

            throw new NotImplementedException("DownloadSkill method is not applicable for DeliveryRobot.");


            //HouseholdSkill enum as a parameter and add it to the list of skills for the robot.

            //Applying this method to 2 of the household robots. This involves editing the code above



            //• Add Gardening to GardenMate
            //• Add Cooking and Laundry to Housemate 3000.
            //Also amend the constructor for Household robot so that all Household robots have
            //Cleaning added as a skill by using the DownloadSkill method.




        }

    }
}
