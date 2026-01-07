using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static System.Net.Mime.MediaTypeNames;


namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    /// Creating Robot Objects [5 Marks]
//    Write a method that creates 6 robots- 3 Household and 3 Delivery.
//    Name them as follows:
//Household: HouseBot, GardenMate and Housemate 3000
//Delivery: DeliverBot, FlyBot and Driver
    public partial class MainWindow : Window
    {
        

        public MainWindow()
        {
            InitializeComponent();
        }

        public void CreateRobots()
        {
            // Create Household Robots
            HouseHoldRobot houseBot = new HouseHoldRobot("HouseBot");
            houseBot.Skills.Add(HouseholdSkill.Cleaning);
            houseBot.Skills.Add(HouseholdSkill.Gardening);
            houseBot.PowercapaciykWH = 10;
            houseBot.CurrentPowerkWH = 7;
            HouseHoldRobot gardenMate = new HouseHoldRobot("GardenMate");
            gardenMate.Skills.Add(HouseholdSkill.Gardening);
            gardenMate.PowercapaciykWH = 8;
            gardenMate.CurrentPowerkWH = 5;
            HouseHoldRobot housemate3000 = new HouseHoldRobot("Housemate 3000");
            housemate3000.Skills.Add(HouseholdSkill.Cooking);
            housemate3000.Skills.Add(HouseholdSkill.Laundry);
            housemate3000.PowercapaciykWH = 12;
            housemate3000.CurrentPowerkWH = 9;
            // Create Delivery Robots
            DeliveryRobot deliverBot = new DeliveryRobot("DeliverBot", 15, 10, DeliveryRobot.DeliveryMode.Walking, 20);
            DeliveryRobot flyBot = new DeliveryRobot("FlyBot", 20, 15, DeliveryRobot.DeliveryMode.Flying, 10);
            DeliveryRobot driver = new DeliveryRobot("Driver", 25, 20, DeliveryRobot.DeliveryMode.Driving, 50);
            // Display robot information (for demonstration purposes)
            MessageBox.Show(houseBot.DescribeRobot());
            MessageBox.Show(gardenMate.DescribeRobot());
            MessageBox.Show(housemate3000.DescribeRobot());
            MessageBox.Show(deliverBot.DescribeRobot());
            MessageBox.Show(flyBot.DescribeRobot());
            MessageBox.Show(driver.DescribeRobot());

        }

       


    }
}
 //< TextBlock Text = "Housebot" Grid.Row = "1" Grid.Column = "1" HorizontalAlignment = "Left" VerticalAlignment = "Top" Margin = "10,10,0,0" Width = "262" Height = "26" />
 //       < TextBlock Text = "GardenMate" Grid.Row = "1" Grid.Column = "1" HorizontalAlignment = "Left" VerticalAlignment = "Top" Margin = "10,50,0,0" Width = "262" Height = "26" />
 //       < TextBlock Text = "housemate" Grid.Row = "1" Grid.Column = "1" HorizontalAlignment = "Left" VerticalAlignment = "Top" Margin = "10,100,0,0" Width = "262" Height = "26" />
 //       < TextBlock Text = "deliverbot" Grid.Row = "1" Grid.Column = "1" HorizontalAlignment = "Left" VerticalAlignment = "Top" Margin = "10,150,0,0" Width = "262" Height = "26" />
 //       < TextBlock Text = "flybot" Grid.Row = "1" Grid.Column = "1" HorizontalAlignment = "Left" VerticalAlignment = "Top" Margin = "10,200,0,0" Width = "262" Height = "26" />
 //       < TextBlock Text = "driver" Grid.Row = "1" Grid.Column = "1" HorizontalAlignment = "Left" VerticalAlignment = "Top" Margin = "10,250,0,0" Width = "262" Height = "26" />