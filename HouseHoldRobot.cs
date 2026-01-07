using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using static WpfApp1.HouseHoldRobot;

namespace WpfApp1
{
    public class HouseHoldRobot
    {

        public HouseHoldRobot() { }
        public HouseHoldRobot(string name) { RobotName = name; }
        public string RobotName { get; set; }
        public string Name { get; set; }
        public List<HouseholdSkill> Skills { get; set; } = new List<HouseholdSkill>();



        public string DescribeRobot()
        {
            string skillsList = Skills.Count > 0 ? string.Join(", ", Skills) : "No skills assigned";
            return $"{RobotName} is a Household Robot \n Skills: {skillsList}\n battery info: {DisplayBatteryInformation()}\n capacityinfo: {PowercapaciykWH} kWH\n current power : {CurrentPowerkWH} kWH \n battery level : {GetBatteryPercentage():F2}%";
        }
        public double PowercapaciykWH { get; set; }
        public double CurrentPowerkWH { get; set; }
        public double GetBatteryPercentage()
        {
            return (CurrentPowerkWH / PowercapaciykWH) * 100;
        }
        public string DisplayBatteryInformation()
        {
            return $"{RobotName} Battery: {GetBatteryPercentage():F2}% ({CurrentPowerkWH} kWH of {PowercapaciykWH} kWH)";
        }

        public enum HouseholdSkill
        {
            Cooking,
            Cleaning,
            Laundry,
            Gardening,
            ChildCare
        }
        public enum DeliveryMode
        {
            Walking,
            Driving,
            Flying
        }
        public abstract class Robot
        {

            public string RobotName { get; set; }
            public double PowercapaciykWH { get; set; }
            public double CurrentPowerkWH { get; set; }



        }

        public class DeliveryRobot : HouseHoldRobot.Robot
        {
            public DeliveryRobot(string robotName, double powerCapacitykWH, double currentPowerkWH)
            {
                RobotName = robotName;
                PowercapaciykWH = powerCapacitykWH;
                CurrentPowerkWH = currentPowerkWH;
            }
        }

        //        Add a new method to DeliveryRobot named DownloadSkill.This will take a
        public void DownloadSkill(HouseholdSkill skill)
        {
            Skills.Add(skill);


        }


        //HouseholdSkill enum as a parameter and add it to the list of skills for the robot.
        public void CreateRobots()
        {
            // Create Household Robots
            HouseHoldRobot houseBot = new HouseHoldRobot("HouseBot");
            houseBot.Skills.Add(HouseHoldRobot.HouseholdSkill.Cleaning);
            houseBot.Skills.Add(HouseHoldRobot.HouseholdSkill.Gardening);
            houseBot.PowercapaciykWH = 10;
            houseBot.CurrentPowerkWH = 7;
            HouseHoldRobot gardenMate = new HouseHoldRobot("GardenMate");
            gardenMate.Skills.Add(HouseHoldRobot.HouseholdSkill.Gardening);
            gardenMate.PowercapaciykWH = 8;
            gardenMate.CurrentPowerkWH = 5;
            HouseHoldRobot housemate3000 = new HouseHoldRobot("Housemate 3000");
            housemate3000.Skills.Add(HouseHoldRobot.HouseholdSkill.Cooking);
            housemate3000.Skills.Add(HouseHoldRobot.HouseholdSkill.Laundry);
            housemate3000.PowercapaciykWH = 12;
            housemate3000.CurrentPowerkWH = 9;
            // Create Delivery Robots
            DeliveryRobot deliverBot = new DeliveryRobot("DeliverBot", 15, 10);
            DeliveryRobot flyBot = new DeliveryRobot("FlyBot", 20, 15);
            DeliveryRobot driver = new DeliveryRobot("Driver", 25, 20);
        }
       

            









        }

}
    
