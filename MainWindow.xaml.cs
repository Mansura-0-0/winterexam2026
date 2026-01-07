using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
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

    public partial class MainWindow : Window
    {
        // Change the type of the Robot list to match the actual base class or interface of your robot types.
        // Based on the provided signatures, HouseHoldRobot does not inherit from WpfApp1.Robot.
        // If all your robot types (HouseHoldRobot, DeliveryRobot, etc.) share a common base class or interface, use that type.
        // Otherwise, you can use object or a suitable interface if available.

        private List<object> Robot = new List<object>();


        public MainWindow()
        {
            InitializeComponent();
        }

        private void window_Loaded(object sender, RoutedEventArgs e)
        {

            CreateRobots();

        }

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
            DeliveryRobot deliverBot = new DeliveryRobot("DeliverBot", 15, 10, DeliveryRobot.DeliveryMode.DeliverBot, 20);
            DeliveryRobot flyBot = new DeliveryRobot("FlyBot", 20, 15, DeliveryRobot.DeliveryMode.Flying, 10);
            DeliveryRobot driver = new DeliveryRobot("Driver", 25, 20, DeliveryRobot.DeliveryMode.Driving, 50);
            // Display robot information (for demonstration purposes)
            MessageBox.Show(houseBot.DescribeRobot());
            MessageBox.Show(gardenMate.DescribeRobot());
            MessageBox.Show(housemate3000.DescribeRobot());
            MessageBox.Show(deliverBot.DescribeRobot());
            MessageBox.Show(flyBot.DescribeRobot());
            MessageBox.Show(driver.DescribeRobot());

            Robot.Add(houseBot);
            Robot.Add(gardenMate);
            Robot.Add(housemate3000);


            Robot.Add(deliverBot);
            Robot.Add(flyBot);
            Robot.Add(driver);

            Robotlist.ItemsSource = Robot;


        }
        //if radio buttion all robot is lcicked it should show all robots name in robotlsit
        public void allrobot_Checked(object sender, RoutedEventArgs e)
        {
            Robotlist.ItemsSource = Robot;
        }
        //if radio buttion household robot is lcicked it should show household robots name in robotlsit
        public void householdrobot_Checked(object sender, RoutedEventArgs e)
        {
            var householdRobots = Robot.OfType<HouseHoldRobot>().ToList();
            Robotlist.ItemsSource = householdRobots;
        }
        //if radio buttion delivery robot is lcicked it should show delivery robots name in robotlsit
        public void deliveryrobot_Checked(object sender, RoutedEventArgs e)
        {
            var deliveryRobots = Robot.OfType<DeliveryRobot>().ToList();
            Robotlist.ItemsSource = deliveryRobots;
        }

        private void Robotlist_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedRobot = Robotlist.SelectedItem;
            if (selectedRobot != null)
            {
                MessageBox.Show(selectedRobot.ToString());
            }
        }





        
        //radioi 
        public void allrobot_Checked_1(object sender, RoutedEventArgs e)
        {
            Robotlist.ItemsSource = Robot;
        }
        public void householdrobot_Checked_1(object sender, RoutedEventArgs e)
        {
            var householdRobots = Robot.OfType<HouseHoldRobot>().ToList();
            Robotlist.ItemsSource = householdRobots;
        }
        public void deliveryrobot_Checked_1(object sender, RoutedEventArgs e)
        {
            var deliveryRobots = Robot.OfType<DeliveryRobot>().ToList();
            Robotlist.ItemsSource = deliveryRobots;
        }
        public void Robotlist_SelectionChanged_1(object sender, SelectionChangedEventArgs e)
        {
            var selectedRobot = Robotlist.SelectedItem;
            if (selectedRobot != null)
            {
                MessageBox.Show(selectedRobot.ToString());
            }
        }

        //button to show charging time
        private void Button_Click(object sender, RoutedEventArgs e)
        {
             

            if (Robotlist.SelectedItem != null)
            {
                MessageBox.Show("It will take 3.20 min to charge");
            }
            else
            {
                MessageBox.Show(" robot is fully charge.");
            }

        }
    }
}
 