using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace ClickerGame
{
    public partial class MainWindow : Window
    {
        int lucjanki = 0;
        int lucjankiZaKlik = 1;

        int kosztSkinBlue = 150;
        int kosztButtonRed = 200;

        int koszt1 = 20;
        int koszt5 = 100;
        int koszt10 = 300;

        int kosztAuto1 = 50;
        int kosztAuto5 = 200;
        int kosztAuto20 = 800;

        DispatcherTimer auto1 = new DispatcherTimer();
        DispatcherTimer auto5 = new DispatcherTimer();
        DispatcherTimer auto20 = new DispatcherTimer();

        int celLucjanek = 50000;

        public MainWindow()
        {
            InitializeComponent();

            SetImageSourceSafe(ClickerImage, "Images/kotek.png");

            auto1.Interval = TimeSpan.FromSeconds(1);
            auto1.Tick += (s, e) => { lucjanki += 1; UpdateUI(); };

            auto5.Interval = TimeSpan.FromSeconds(1);
            auto5.Tick += (s, e) => { lucjanki += 5; UpdateUI(); };

            auto20.Interval = TimeSpan.FromSeconds(1);
            auto20.Tick += (s, e) => { lucjanki += 20; UpdateUI(); };
        }

        private void UpdateUI()
        {
            LucjankiText.Text = $"Lucjanki: {lucjanki}";
            int dps = 0;
            if (!Auto1.IsEnabled) dps += 1;
            if (!Auto5.IsEnabled) dps += 5;
            if (!Auto20.IsEnabled) dps += 20;
            DpsText.Text = $"DPS: {dps}";
            CelProgressBar.Value = Math.Min(lucjanki, CelProgressBar.Maximum);
        }

        private void PlayButtonAnimation()
        {
            DoubleAnimation animUp = new DoubleAnimation(1, 1.2, TimeSpan.FromMilliseconds(100));
            DoubleAnimation animDown = new DoubleAnimation(1.2, 1, TimeSpan.FromMilliseconds(100)) { BeginTime = TimeSpan.FromMilliseconds(100) };
            ButtonScale.BeginAnimation(ScaleTransform.ScaleXProperty, animUp);
            ButtonScale.BeginAnimation(ScaleTransform.ScaleYProperty, animUp);
            ButtonScale.BeginAnimation(ScaleTransform.ScaleXProperty, animDown);
            ButtonScale.BeginAnimation(ScaleTransform.ScaleYProperty, animDown);
        }

        private void ShowFloatingText()
        {
            FloatingText.Text = $"+{lucjankiZaKlik}";
            FloatingText.Opacity = 1;
            DoubleAnimation moveAnim = new DoubleAnimation(0, -40, TimeSpan.FromMilliseconds(500));
            DoubleAnimation fadeAnim = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(500));
            FloatTransform.BeginAnimation(TranslateTransform.YProperty, moveAnim);
            FloatingText.BeginAnimation(UIElement.OpacityProperty, fadeAnim);
        }

        private void ClickButton_Click(object sender, RoutedEventArgs e)
        {
            lucjanki += lucjankiZaKlik;
            UpdateUI();
            PlayButtonAnimation();
            ShowFloatingText();
        }

        // ----------------- Ulepszenia -----------------
        private void Upgrade1_Click(object sender, RoutedEventArgs e)
        {
            if (lucjanki >= koszt1)
            {
                lucjanki -= koszt1;
                lucjankiZaKlik += 1;
                koszt1 = (int)(koszt1 * 1.5);
                Upgrade1.Content = $"+1 (koszt {koszt1})";
                UpdateUI();
            }
        }
        private void Upgrade5_Click(object sender, RoutedEventArgs e)
        {
            if (lucjanki >= koszt5)
            {
                lucjanki -= koszt5;
                lucjankiZaKlik += 5;
                koszt5 = (int)(koszt5 * 1.7);
                Upgrade5.Content = $"+5 (koszt {koszt5})";
                UpdateUI();
            }
        }
        private void Upgrade10_Click(object sender, RoutedEventArgs e)
        {
            if (lucjanki >= koszt10)
            {
                lucjanki -= koszt10;
                lucjankiZaKlik += 10;
                koszt10 = (int)(koszt10 * 2);
                Upgrade10.Content = $"+10 (koszt {koszt10})";
                UpdateUI();
            }
        }

        // ----------------- Auto-clickery -----------------
        private void Auto1_Click(object sender, RoutedEventArgs e)
        {
            if (lucjanki >= kosztAuto1)
            {
                lucjanki -= kosztAuto1;
                auto1.Start();
                Auto1.Content = "Auto 1/s ✔";
                Auto1.IsEnabled = false;
                UpdateUI();
            }
        }
        private void Auto5_Click(object sender, RoutedEventArgs e)
        {
            if (lucjanki >= kosztAuto5)
            {
                lucjanki -= kosztAuto5;
                auto5.Start();
                Auto5.Content = "Auto 5/s ✔";
                Auto5.IsEnabled = false;
                UpdateUI();
            }
        }
        private void Auto20_Click(object sender, RoutedEventArgs e)
        {
            if (lucjanki >= kosztAuto20)
            {
                lucjanki -= kosztAuto20;
                auto20.Start();
                Auto20.Content = "Auto 20/s ✔";
                Auto20.IsEnabled = false;
                UpdateUI();
            }
        }

        // ----------------- Sklep graficzny -----------------
        private void SkinBlue_Click(object sender, RoutedEventArgs e)
        {
            if (lucjanki >= kosztSkinBlue)
            {
                lucjanki -= kosztSkinBlue;
                SetBackgroundImage("Images/background_blue.png");
                SkinBlue.Content = "Tło kupione ✔";
                SkinBlue.IsEnabled = false;
                UpdateUI();
            }
        }
        private void ButtonRed_Click(object sender, RoutedEventArgs e)
        {
            if (lucjanki >= kosztButtonRed)
            {
                lucjanki -= kosztButtonRed;
                SetImageSourceSafe(ClickerImage, "Images/button_red.png");
                ButtonRed.Content = "Klikacz kupiony ✔";
                ButtonRed.IsEnabled = false;
                UpdateUI();
            }
        }

        // ----------------- Pomocnicze -----------------
        private void SetImageSourceSafe(System.Windows.Controls.Image img, string path)
        {
            try
            {
                img.Source = new BitmapImage(new Uri($"pack://application:,,,/{path}"));
            }
            catch { }
        }

        private void SetBackgroundImage(string path)
        {
            try
            {
                this.Background = new ImageBrush(new BitmapImage(new Uri($"pack://application:,,,/{path}")));
            }
            catch { }
        }
    }
}
