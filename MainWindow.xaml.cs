using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO.Ports;
using System.Windows.Threading;
using System.IO;

namespace Project
{

    public class Speler
    {
        public string Naam { get; set; }
        public int Score { get; set; }

        public Speler(string naam, int score = 0)
        {
            Naam = naam;
            Score = score;
        }

        public override string ToString()
        {
            return Naam + " - " + Score;
        }
    }

    public partial class MainWindow : Window
    {
        private Speler? huidigeSpeler;
        private SerialPort? serialPort;
        Random rnd = new Random();
        int huidigGetal;
        DispatcherTimer timer = new DispatcherTimer();
        DispatcherTimer timer2 = new DispatcherTimer();
        private List<Speler> spelers = new List<Speler>();


        public MainWindow()
        {
            InitializeComponent();

            LaadHighscores();

            timer.Interval = TimeSpan.FromMilliseconds(2000);
            timer.Tick += Timer_Tick;

            string[] poorten = SerialPort.GetPortNames();

            foreach (string poort in poorten)
            {
                cbxComPoort.Items.Add(poort);
            }

            if (cbxComPoort.Items.Count > 0)
            {
                cbxComPoort.SelectedIndex = 0;
            }
        }

        private void LaadHighscores()
        {
            if (!File.Exists("highscores.txt"))
                return;

            string[] lijnen = File.ReadAllLines("highscores.txt");

            foreach (string lijn in lijnen)
            {
                string[] delen = lijn.Split(';');

                if (delen.Length == 2)
                {
                    spelers.Add(new Speler(delen[0], int.Parse(delen[1])));
                }
            }
        }

        private void cbxComPoort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }



        private void btnStart_Click_1(object sender, RoutedEventArgs e)
        {
            
            try
            {
                if (cbxComPoort.SelectedItem == null)
                {
                    MessageBox.Show("Selecteer eerst een COM-poort.");
                    return;
                }

                serialPort = new SerialPort(
                    cbxComPoort.SelectedItem.ToString(), 9600);

                serialPort.DataReceived += serialPort_DataReceived;

                serialPort.Open();

                MessageBox.Show("Verbonden met " + serialPort.PortName);

                huidigeSpeler = new Speler(txtNaam.Text);
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            huidigGetal = rnd.Next(1, 5); 
            lblGetal.Content = huidigGetal.ToString();

            lblGetal.Background = Brushes.LightGreen;

            timer.Start();

        }

        private void serialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            

            string data = serialPort!.ReadExisting();

            Dispatcher.Invoke(() =>
            {
                

                switch (data.Trim())
                {
                    case "1":
                        ControleerAntwoord(1);
                        break;

                    case "2":
                        ControleerAntwoord(2);
                        break;

                    case "3":
                        ControleerAntwoord(3);
                        break;

                    case "4":
                        ControleerAntwoord(4);
                        break;
                }
            });
        }

        private void EindeSpel()
        {
            var bestaandeSpeler =
                spelers.FirstOrDefault(s => s.Naam == huidigeSpeler!.Naam);

            if (bestaandeSpeler == null)
            {
                spelers.Add(
                    new Speler(huidigeSpeler!.Naam, huidigeSpeler!.Score));
            }
            else
            {
                if (huidigeSpeler!.Score > bestaandeSpeler!.Score)
                {
                    bestaandeSpeler.Score = huidigeSpeler!.Score;
                }
            }

            spelers = spelers.OrderByDescending(s => s.Score).ToList();

            spelers = spelers.OrderByDescending(s => s.Score).ToList();

            BewaarHighscores();

            ToonTop3NaarOLED();
        }

        private void BewaarHighscores()
        {
            using (StreamWriter writer = new StreamWriter("highscores.txt"))
            {
                foreach (Speler speler in spelers)
                {
                    writer.WriteLine($"{speler.Naam};{speler.Score}");
                }
            }
        }

        private void ToonTop3NaarOLED()
        {
            

            var top3 = spelers.OrderByDescending(s => s.Score).Take(3).ToList();

            string naam1 = top3.Count > 0 ? top3[0].Naam : "---";
            int score1 = top3.Count > 0 ? top3[0].Score : 0;

            string naam2 = top3.Count > 1 ? top3[1].Naam : "---";
            int score2 = top3.Count > 1 ? top3[1].Score : 0;

            string naam3 = top3.Count > 2 ? top3[2].Naam : "---";
            int score3 = top3.Count > 2 ? top3[2].Score : 0;

            string bericht =
                "T;" +
                naam1 + ";" + score1 + ";" +
                naam2 + ";" + score2 + ";" +
                naam3 + ";" + score3 + "\n";

            

            serialPort!.Write(bericht);
        }

        private void ControleerAntwoord(int knop)
        {
   

            if (knop == huidigGetal)
            {
                timer.Stop();

                huidigeSpeler!.Score++;

                serialPort!.Write(new byte[] { (byte)huidigeSpeler.Score }, 0, 1);

                lblGetal.Background = Brushes.LightGreen;

                huidigGetal = rnd.Next(1, 5);
                lblGetal.Content = huidigGetal.ToString();

                lblScore.Content = "Score: " + huidigeSpeler.Score.ToString();

                timer.Start();
            }
            else
            {
                timer.Stop();
                EindeSpel();
                serialPort!.Write("V");

                lblGetal.Background = Brushes.Red;

                

                MessageBoxResult resultaat = MessageBox.Show(
                    "Fout! Je score is: " + huidigeSpeler!.Score + "\n\nWil je opnieuw spelen?",
                    "Game Over",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (resultaat == MessageBoxResult.Yes)
                {
                    huidigeSpeler!.Score = 0;
                    lblScore.Content = "Score: 0";

                    lblGetal.Background = Brushes.LightGreen;

                    huidigGetal = rnd.Next(1, 5);
                    lblGetal.Content = huidigGetal.ToString();
                    
                    serialPort!.Write(new byte[] { 0 }, 0, 1);
                    
                    timer.Start();
                }
                else
                {
                    serialPort!.Write(new byte[] { 0 }, 0, 1);

                    Close(); 
                }
            }

        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            

            timer.Stop();
            EindeSpel();
            serialPort!.Write("V");

            lblGetal.Background = Brushes.Red;

            

            MessageBoxResult resultaat = MessageBox.Show(
                "Te laat! Je score is: " + huidigeSpeler!.Score + "\n\nWil je opnieuw spelen?",
                "Game Over",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (resultaat == MessageBoxResult.Yes)
            {
                serialPort!.Write(new byte[] { 0 }, 0, 1);
                huidigeSpeler!.Score = 0;
                lblScore.Content = "Score: 0";

                lblGetal.Background = Brushes.LightGreen;

                huidigGetal = rnd.Next(1, 5);
                lblGetal.Content = huidigGetal.ToString();

                timer.Start();
            }
            else
            {
                serialPort!.Write(new byte[] { 0 }, 0, 1);

                Close();

            }
        }

        
        

        
    }
}
