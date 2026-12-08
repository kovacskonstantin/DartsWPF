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
                kep.Source = new BitmapImage(new Uri(p.image_url));
                nev.Content = p.name;
                gyozelmek.Text = p.world_ch_won.ToString();
            }
        }

        private async void hozzaadas(object sender, RoutedEventArgs e)
        {
            try
            {
                Player player = new Player(-1, "Kovács Konstantin", "2007-11-30", 100, "https://hu.wikipedia.org/wiki/G%C3%A1sp%C3%A1r_Gy%C5%91z%C5%91", "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRc5NQKq7grxnlhIb_pjNeTz4yTNeRyMQ2Nd2pBS_d2KAScico7h6xFkpTN&s=10");
                var t = await client.PostAsJsonAsync(url, player);
                LoadPlayers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}");
            }
        }

        private async void torles(object sender, RoutedEventArgs e)
        {
            try
            {
                if (datGrid.SelectedItem is Player)
                {
                    Player player = datGrid.SelectedItem as Player;
                    var t = await client.DeleteAsync(url + $"/id={player.id}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private async void modositas(object sender, RoutedEventArgs e)
        {
            if (datGrid.SelectedItem is not Player kivalasztott)
            {
                MessageBox.Show("Nincs kiválasztva játékos!");
                return;
            }

            if (!int.TryParse(gyozelmek.Text, out int ujGyozelmek) || ujGyozelmek < 0)
            {
                MessageBox.Show("Érvényes, nem negatív egész számot adj meg!");
                return;
            }

            try
            {
                Player modositott = new Player(
                    kivalasztott.id,
                    kivalasztott.name,
                    kivalasztott.birth_date,
                    ujGyozelmek,
                    kivalasztott.profile_url,
                    kivalasztott.image_url
                );

                var response = await client.PutAsJsonAsync($"{url}/{kivalasztott.id}", modositott);
                response.EnsureSuccessStatusCode();

                LoadPlayers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}