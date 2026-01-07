using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Xml.Linq;

namespace WpfApp1
{
    //Create two enums for use across your application:
    //public enum HouseholdSkill { Cooking, Cleaning, Laundry, Gardening, ChildCare }
    //public enum DeliveryMode { Walking, Driving, Flying }
    //Ensure these are implemented and used appropriately within the derived robot
    //classes.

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



    public abstract class   Robot
    {
        // Properties
        public string RobotName { get; set; }
        public double PowercapaciykWH { get; set; }

        public double CurrentPowerkWH { get; set; }
        // Constructor




        public Robot(string robotName, double powerCapacitykWH, double currentPowerkWH)
        {
            RobotName = robotName;
            PowercapaciykWH = powerCapacitykWH;
            CurrentPowerkWH = currentPowerkWH;
        }
        public double GetBatteryPercentage()
        {
            return (CurrentPowerkWH / PowercapaciykWH) * 100;
        }
        public string DisplayBatteryInformation()
        {
            return $"{RobotName} Battery: {GetBatteryPercentage():F2}% ({CurrentPowerkWH} kWH of {PowercapaciykWH} kWH)";
        }
        public abstract string DescribeRobot();

        //it should return robot name and type of robot
        public abstract string DescribeRobotName();
        public override string ToString()
        {
            return $"{RobotName} - {this.GetType().Name} ";


        }




    }
}
