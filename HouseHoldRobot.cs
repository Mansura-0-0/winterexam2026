using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;

namespace WpfApp1
{
    public class HouseHoldRobot
    {
//        Create a derived class named HouseholdRobot that extends the Robot class.
//Additional Members:
//private List<HouseholdSkill> Skills
//Override DescribeRobot() to return a formatted string as shown below(Figure 4)
//describing the robot’s name, skills, and battery level.
public HouseHoldRobot() { }
        public HouseHoldRobot(string name) { RobotName = name; }
        public string RobotName { get; set; }
        public string Name { get; set; }
        public List<HouseholdSkill> Skills { get; set; } = new List<HouseholdSkill>();


        //properties


        //constructor

        //methods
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


    }
}
