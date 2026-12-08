using System.Net.Http;
using System.Net.Http.Json;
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

namespace DartsWPF
{
    public class Player
    {
        public int id { get; set; }
        public string name { get; set; }
        public string birth_date { get; set; }
        public int world_ch_won { get; set; }
        public string profile_url { get; set; }
        public string image_url { get; set; }


        public Player(int id, string name, string birth_date, int world_ch_won, string profile_url, string image_url)
        {
            this.id = id;
            this.name = name;
            this.birth_date = birth_date;
            this.world_ch_won = world_ch_won;
            this.profile_url = profile_url;
            this.image_url = image_url;
        }
    }
    public partial class MainWindow : Window
    {
        private string url = "https://darts.sulla.hu/darts";
        private HttpClient client = new HttpClient();
        List<Player> jatekosok;
        public MainWindow()
        {
            InitializeComponent();
            LoadPlayers();
        }


        public async void LoadPlayers()
        {
            try 
            { 
                jatekosok = await client.GetFromJsonAsync<List<Player>>(url);
                datGrid.ItemsSource = jatekosok;
            }
            catch(Exception ex) 
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void kivalasztas(object sender, SelectionChangedEventArgs e)
        {
            if(datGrid.SelectedItem is Player)
            {
                Player p = datGrid.SelectedItem as Player;
                kep.Source = new BitmapImage(new Uri(p.profile_url));
                nev.Content = p.name;
            }
        }
    }
}