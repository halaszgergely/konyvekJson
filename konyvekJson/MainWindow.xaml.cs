using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;


namespace konyvekJson
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public class Konyvtar
        {
            public List<Konyv> konyvtar { get; set; }
        }

        public class Konyv
        {
            public string cim { get; set; }
            public List<string> szerzok { get; set; }
            public Kiado kiado { get; set; }
            public int oldalszam { get; set; }
            public List<string> kategoriak { get; set; }
            public int ar { get; set; }
            public bool elkeszult { get; set; }


            public Konyv() { }
            public Konyv(string cim, List<string> szerzok, Kiado kiado, int oldalszam, List<string> kategoriak, int ar, bool elkeszult)
            {
                this.cim = cim;
                this.szerzok = szerzok;
                this.kiado = kiado;
                this.oldalszam = oldalszam;
                this.kategoriak = kategoriak;
                this.ar = ar;
                this.elkeszult = elkeszult;
            }
        }


        public class Kiado
        {
            public string nev { get; set; }
            public int kiadas_ev { get; set; }
            public string orszag { get; set; }

            public override string ToString()
            {
                return nev + " " + kiadas_ev + " " + orszag;
            }

            public Kiado() { }
            public Kiado(string nev, int kiadas_ev, string orszag)
            {
                this.nev = nev;
                this.kiadas_ev = kiadas_ev;
                this.orszag = orszag;
            }
        }



        public MainWindow()
        {
            InitializeComponent();
        }

        List<Konyv> konyvek = new List<Konyv>();
        private void feldolgozas(object sender, RoutedEventArgs e)
        {
            //ha nem így adom meg akkor a debug mappában lévőt olvassa be
            string jsonfile = File.ReadAllText("C:\\Users\\hgery\\source\\repos\\konyvekJson\\konyvekJson\\konyvek.json");
            konyvek = JsonSerializer.Deserialize<Konyvtar>(jsonfile).konyvtar;
            dataGrid.ItemsSource = konyvek;
        }

        private void hozzaadas(object sender, RoutedEventArgs e)
        {
            try
            {
                Kiado kiado = new Kiado(kiadonev.Text, int.Parse(kiadasev.Text), orszag.Text);
                Konyv ujkonyv = new Konyv(cim.Text, new List<string>(szerzok.Text.Split(',')), kiado, int.Parse(oldalszam.Text), new List<string>(kategoriak.Text.Split(',')), int.Parse(ar.Text), elkeszult.IsChecked == true);
                konyvek.Add(ujkonyv);
                dataGrid.Items.Refresh();
                jsonkiiras();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void jsonkiiras()
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            Konyvtar k = new Konyvtar();
            k.konyvtar = konyvek;
            string fajlba = JsonSerializer.Serialize<Konyvtar>(k, options);
            File.WriteAllText("C:\\Users\\hgery\\source\\repos\\konyvekJson\\konyvekJson\\konyvek.json", fajlba);
        }

        private void torles(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Konyv)
            {
                konyvek.Remove((Konyv)dataGrid.SelectedItem);
                dataGrid.Items.Refresh();
                jsonkiiras();
            }
        }

        private void modositas(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Konyv)
            {
                try
                {
                    Konyv k = (Konyv)dataGrid.SelectedItem;
                    k.cim = cim.Text;
                    k.szerzok = new List<string>(szerzok.Text.Split(','));
                    k.kiado.nev = kiadonev.Text;
                    k.kiado.kiadas_ev = int.Parse(kiadasev.Text);
                    k.kiado.orszag = orszag.Text;
                    k.oldalszam = int.Parse(oldalszam.Text);
                    k.kategoriak = new List<string>(kategoriak.Text.Split(','));
                    k.ar = int.Parse(ar.Text);
                    k.elkeszult = elkeszult.IsChecked == true;

                    dataGrid.Items.Refresh();
                    jsonkiiras();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void betoltes(object sender, SelectionChangedEventArgs e)
        {
            if (dataGrid.SelectedItem is Konyv)
            {
                Konyv k = (Konyv)dataGrid.SelectedItem;
                cim.Text = k.cim;
                szerzok.Text = string.Join(",", k.szerzok);
                kiadonev.Text = k.kiado.nev;
                kiadasev.Text = k.kiado.kiadas_ev.ToString();
                orszag.Text = k.kiado.orszag;
                oldalszam.Text = k.oldalszam.ToString();
                kategoriak.Text = string.Join(",", k.kategoriak);
                ar.Text = k.ar.ToString();
                elkeszult.IsChecked = k.elkeszult;
            }
        }
    }
}
