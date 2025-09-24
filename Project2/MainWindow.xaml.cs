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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Threading;
using System.Windows.Threading;

namespace Project2
{
    public class WpfApplication : Application
    {
        /// <summary>
        /// Processes all messages currently in the message queue.
        /// </summary>
        /// <remarks>
        /// This method can potentially cause code re-entrancy problem, so use it with great care.
        /// </remarks>
        public static void DoEvents()
        {
            Application.Current.Dispatcher.Invoke(DispatcherPriority.Background, new ThreadStart(delegate { }));
        }
    }

    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private int varSimon1 = 0, varSimon2 = 0, varSimon3 = 0, varSimon4 = 0;
        private int randomNum = 0;
        private int counter = 0;
        private int numCorrect = 0;


        public MainWindow()
        {
            
            InitializeComponent();

            playGame();

        }

        private void playGame() //runs after clicking Play Again and at the start of the application, to reset the variables so each game can be new
        {

            varSimon1 = 0;
            varSimon2 = 0;
            varSimon3 = 0;
            varSimon4 = 0;
            randomNum = 0;
            counter = 0;
            numCorrect = 0;

            lblScore.Content = numCorrect.ToString();

            buttonPlayAgain.Visibility = Visibility.Hidden;
            lblCongrats.Visibility = Visibility.Hidden;
            lblLose.Visibility = Visibility.Hidden;
            simon1light.Visibility = Visibility.Hidden;
            simon2light.Visibility = Visibility.Hidden;
            simon3light.Visibility = Visibility.Hidden;
            simon4light.Visibility = Visibility.Hidden;

            randomNumSelector();

        }//end playGame

        private void randomNumSelector() //this will select a random number from 1 to 4 and light up one of the quadrants based on that number
        {
            randomNum = 0;

            Random r = new Random();

            randomNum = r.Next(1 , 5);

            simon1light.Visibility = Visibility.Hidden;
            simon2light.Visibility = Visibility.Hidden;
            simon3light.Visibility = Visibility.Hidden;
            simon4light.Visibility = Visibility.Hidden;

            if (randomNum == 1)
            {
                simon1light.Visibility = Visibility.Visible;

                System.Threading.Thread.Sleep(1200);
                WpfApplication.DoEvents();

                simon1light.Visibility = Visibility.Hidden;

                System.Threading.Thread.Sleep(1200);
                WpfApplication.DoEvents();

            }
            else if(randomNum == 2)
            {
                simon2light.Visibility = Visibility.Visible;

                System.Threading.Thread.Sleep(1200);
                WpfApplication.DoEvents();

                simon2light.Visibility = Visibility.Hidden;

                System.Threading.Thread.Sleep(1200);
                WpfApplication.DoEvents();

            }
            else if (randomNum == 3)
            {
                simon3light.Visibility = Visibility.Visible;

                System.Threading.Thread.Sleep(1200);
                WpfApplication.DoEvents();

                simon3light.Visibility = Visibility.Hidden;

                System.Threading.Thread.Sleep(1200);
                WpfApplication.DoEvents();

            }
            else if (randomNum == 4)
            {
                simon4light.Visibility = Visibility.Visible;

                System.Threading.Thread.Sleep(1200);
                WpfApplication.DoEvents();

                simon4light.Visibility = Visibility.Hidden;

                System.Threading.Thread.Sleep(1200);
                WpfApplication.DoEvents();

            }

        }//end randomNumSelector

        private void GreenSimonClick(object sender, EventArgs e) //tracks if the correct input is made for the green quadrant
        {
            lblScore.Content = numCorrect.ToString();

            if (randomNum == 1)
            {

                numCorrect++;

                simon1light.Visibility = Visibility.Visible;

                System.Threading.Thread.Sleep(1200);
                WpfApplication.DoEvents();

                simon1light.Visibility = Visibility.Hidden;

                randomNumSelector();

                if (numCorrect == 11)
                {

                    lblCongrats.Visibility = Visibility.Visible;
                    buttonPlayAgain.Visibility = Visibility.Visible;

                }

            }
            else
            {
                lblLose.Visibility = Visibility.Visible;
                buttonPlayAgain.Visibility = Visibility.Visible;
            }

        }//end GreenSimonClick

        private void RedSimonClick(object sender, EventArgs e) //tracks if the correct input is made for the red quadrant
        {
            lblScore.Content = numCorrect.ToString();

            if (randomNum == 2)
            {

                numCorrect++;

                simon2light.Visibility = Visibility.Visible;

                System.Threading.Thread.Sleep(1200);
                WpfApplication.DoEvents();

                simon2light.Visibility = Visibility.Hidden;

                randomNumSelector();

                if (numCorrect == 11)
                {

                    lblCongrats.Visibility = Visibility.Visible;
                    buttonPlayAgain.Visibility = Visibility.Visible;

                }

            }
            else
            {
                lblLose.Visibility = Visibility.Visible;
                buttonPlayAgain.Visibility = Visibility.Visible;
            }

        }//end RedSimonClick

        private void BlueSimonClick(object sender, EventArgs e) //tracks if the correct input is made for the blue quadrant
        {
            lblScore.Content = numCorrect.ToString();

            if (randomNum == 3)
            {

                numCorrect++;

                simon3light.Visibility = Visibility.Visible;

                System.Threading.Thread.Sleep(1200);
                WpfApplication.DoEvents();

                simon3light.Visibility = Visibility.Hidden;

                randomNumSelector();

                if (numCorrect == 11)
                {

                    lblCongrats.Visibility = Visibility.Visible;
                    buttonPlayAgain.Visibility = Visibility.Visible;

                }

            }
            else
            {
                lblLose.Visibility = Visibility.Visible;
                buttonPlayAgain.Visibility = Visibility.Visible;
            }

        }//end BlueSimonClick

        private void YellowSimonClick(object sender, EventArgs e) //tracks if the correct input is made for the yellow quadrant
        {
            lblScore.Content = numCorrect.ToString();

            if (randomNum == 4)
            {

                numCorrect++;

                simon4light.Visibility = Visibility.Visible;

                System.Threading.Thread.Sleep(1200);
                WpfApplication.DoEvents();

                simon4light.Visibility = Visibility.Hidden;

                randomNumSelector();

                if (numCorrect == 11)
                {

                    lblCongrats.Visibility = Visibility.Visible;
                    buttonPlayAgain.Visibility = Visibility.Visible;

                }

            }
            else
            {
                lblLose.Visibility = Visibility.Visible;
                buttonPlayAgain.Visibility = Visibility.Visible;
            }

        }//end YellowSimonClick

        private void BtnStartClick(object sender, RoutedEventArgs e)
        {

            buttonStart.Visibility = Visibility.Hidden;

            playGame();

        }

        private void BtnPlayAgainClick(object sender, RoutedEventArgs e)
        {

            playGame();

        }

    }//MainWindow class

}//namespace
