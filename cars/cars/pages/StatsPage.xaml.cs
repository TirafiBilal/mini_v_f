using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Threading;
using cars;

namespace cars.pages
{
    public partial class StatsPage : Page
    {
        private Utilisateur currentUser;

        private decimal targetRevenue;
        private int targetCount;
        private int countEco, countClass, countPrem;
        private List<KeyValuePair<string, decimal>> topCarsData;

        private DispatcherTimer animTimer;
        private double animationProgress = 0;

        public StatsPage(Utilisateur user)
        {
            InitializeComponent();
            currentUser = user;

            if (currentUser.Cin == "D123456")
                BtnAdmin.Visibility = Visibility.Visible;
            else
                BtnAdmin.Visibility = Visibility.Collapsed;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            PrepareStats();
            StartAnimation();
        }

        // Added this method to fix the error "Nav_Stats_Click" not found
        private void Nav_Stats_Click(object sender, RoutedEventArgs e)
        {
            // Already on Stats Page
        }

        private void PrepareStats()
        {
            var allRentals = ServiceLocation.GetAllRentalsHistory();

            targetRevenue = allRentals.Sum(r => r.DureeJours * r.Voiture.Categorie.PrixParJour);
            targetCount = allRentals.Count;

            var bestCar = allRentals.GroupBy(r => r.Voiture.Modele)
                                    .OrderByDescending(g => g.Count())
                                    .Select(g => g.Key)
                                    .FirstOrDefault();
            TxtBestCar.Text = bestCar ?? "-";

            countEco = allRentals.Count(r => r.Voiture.Categorie.Nom == "Economique");
            countClass = allRentals.Count(r => r.Voiture.Categorie.Nom == "Classique");
            countPrem = allRentals.Count(r => r.Voiture.Categorie.Nom == "Premium");

            topCarsData = allRentals.GroupBy(r => r.Voiture.Modele)
                                    .Select(g => new KeyValuePair<string, decimal>(g.Key, g.Sum(r => r.DureeJours * r.Voiture.Categorie.PrixParJour)))
                                    .OrderByDescending(x => x.Value)
                                    .Take(5)
                                    .ToList();

            ReturnedList.ItemsSource = allRentals.Where(r => r.EstRetournee).OrderByDescending(r => r.DateLocation).Take(20).ToList();
        }

        private void ListView_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (e.Delta != 0)
            {
                MainPageScroller.ScrollToVerticalOffset(MainPageScroller.VerticalOffset - e.Delta);
                e.Handled = true;
            }
        }

        private void StartAnimation()
        {
            animationProgress = 0;
            animTimer = new DispatcherTimer();
            animTimer.Interval = TimeSpan.FromMilliseconds(16);
            animTimer.Tick += AnimationTick;
            animTimer.Start();
        }

        private void AnimationTick(object sender, EventArgs e)
        {
            animationProgress += 0.02;
            if (animationProgress >= 1.0) { animationProgress = 1.0; animTimer.Stop(); }

            decimal currentRev = targetRevenue * (decimal)animationProgress;
            int currentCount = (int)(targetCount * animationProgress);
            TxtRevenue.Text = $"{currentRev:N0} MAD";
            TxtTotalRentals.Text = currentCount.ToString();

            DrawDonutChart(countEco, countClass, countPrem, animationProgress);
            DrawBarChart(animationProgress);
        }

        private void DrawDonutChart(int eco, int classic, int premium, double progress)
        {
            PieChartCanvas.Children.Clear();
            double total = eco + classic + premium;
            if (total == 0) return;

            double[] values = { eco, classic, premium };
            string[] names = { "Economique", "Classique", "Premium" };
            Color[] colors = {
                (Color)ColorConverter.ConvertFromString("#2ecc71"),
                (Color)ColorConverter.ConvertFromString("#f1c40f"),
                (Color)ColorConverter.ConvertFromString("#e74c3c")
            };

            double radius = 100, innerRadius = 60, centerX = 100, centerY = 100, currentAngle = 0;

            for (int i = 0; i < values.Length; i++)
            {
                if (values[i] <= 0) continue;

                int index = i;
                Color baseColor = colors[index];

                double sweep = (values[index] / total) * 360 * progress;
                double middleAngle = currentAngle + (sweep / 2);

                Path path = new Path { Fill = new SolidColorBrush(baseColor) };
                PathGeometry geom = new PathGeometry();
                PathFigure fig = new PathFigure { StartPoint = PointFromAngle(centerX, centerY, radius, currentAngle) };

                fig.Segments.Add(new ArcSegment(PointFromAngle(centerX, centerY, radius, currentAngle + sweep), new Size(radius, radius), 0, sweep > 180, SweepDirection.Clockwise, true));
                fig.Segments.Add(new LineSegment(PointFromAngle(centerX, centerY, innerRadius, currentAngle + sweep), true));
                fig.Segments.Add(new ArcSegment(PointFromAngle(centerX, centerY, innerRadius, currentAngle), new Size(innerRadius, innerRadius), 0, sweep > 180, SweepDirection.Counterclockwise, true));

                geom.Figures.Add(fig);
                path.Data = geom;

                double percentage = (values[index] / total) * 100;
                path.ToolTip = $"{names[index]}\n{values[index]} voitures\n{percentage:0.0}%";

                TranslateTransform trans = new TranslateTransform(0, 0);
                path.RenderTransform = trans;

                path.MouseEnter += (s, e) =>
                {
                    double angleRad = (middleAngle - 90) * (Math.PI / 180);
                    DoubleAnimation animX = new DoubleAnimation(0, 10 * Math.Cos(angleRad), TimeSpan.FromMilliseconds(200));
                    DoubleAnimation animY = new DoubleAnimation(0, 10 * Math.Sin(angleRad), TimeSpan.FromMilliseconds(200));
                    trans.BeginAnimation(TranslateTransform.XProperty, animX);
                    trans.BeginAnimation(TranslateTransform.YProperty, animY);

                    byte r = (byte)Math.Min(255, baseColor.R + 40);
                    byte g = (byte)Math.Min(255, baseColor.G + 40);
                    byte b = (byte)Math.Min(255, baseColor.B + 40);
                    ((Path)s).Fill = new SolidColorBrush(Color.FromRgb(r, g, b));
                };

                path.MouseLeave += (s, e) =>
                {
                    DoubleAnimation animX = new DoubleAnimation(trans.X, 0, TimeSpan.FromMilliseconds(200));
                    DoubleAnimation animY = new DoubleAnimation(trans.Y, 0, TimeSpan.FromMilliseconds(200));
                    trans.BeginAnimation(TranslateTransform.XProperty, animX);
                    trans.BeginAnimation(TranslateTransform.YProperty, animY);
                    ((Path)s).Fill = new SolidColorBrush(baseColor);
                };

                PieChartCanvas.Children.Add(path);
                currentAngle += sweep;
            }
        }

        private void DrawBarChart(double progress)
        {
            BarChartCanvas.Children.Clear();
            if (topCarsData == null || topCarsData.Count == 0) return;

            decimal maxRevenue = topCarsData.Max(x => x.Value);
            if (maxRevenue == 0) maxRevenue = 1;

            double h = BarChartCanvas.ActualHeight > 0 ? BarChartCanvas.ActualHeight : 200;
            double w = BarChartCanvas.ActualWidth > 0 ? BarChartCanvas.ActualWidth : 400;
            double barW = (w / topCarsData.Count) * 0.6;
            double space = (w / topCarsData.Count) * 0.4;

            for (int i = 0; i < topCarsData.Count; i++)
            {
                int index = i;

                double currentH = (double)(topCarsData[index].Value / maxRevenue) * h * progress;
                double left = index * (barW + space) + (space / 2);
                double top = h - currentH;

                Rectangle bar = new Rectangle
                {
                    Width = barW,
                    Height = currentH,
                    Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2575FC")),
                    RadiusX = 2,
                    RadiusY = 2,
                    RenderTransformOrigin = new Point(0.5, 1)
                };

                ScaleTransform scale = new ScaleTransform(1, 1);
                bar.RenderTransform = scale;
                bar.ToolTip = $"Modèle : {topCarsData[index].Key}\nRevenu : {topCarsData[index].Value:N0} MAD";

                bar.MouseEnter += (s, e) => {
                    scale.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(1, 1.1, TimeSpan.FromMilliseconds(200)));
                    ((Rectangle)s).Fill = new SolidColorBrush(Color.FromRgb(100, 181, 246));
                };
                bar.MouseLeave += (s, e) => {
                    scale.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(scale.ScaleY, 1, TimeSpan.FromMilliseconds(200)));
                    ((Rectangle)s).Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2575FC"));
                };

                Canvas.SetLeft(bar, left); Canvas.SetTop(bar, top); BarChartCanvas.Children.Add(bar);

                if (progress > 0.8)
                {
                    // FIXED: Color is now Black
                    TextBlock val = new TextBlock
                    {
                        Text = $"{topCarsData[index].Value:N0}",
                        FontSize = 10,
                        FontWeight = FontWeights.Bold,
                        Foreground = Brushes.Black
                    };
                    Canvas.SetLeft(val, left + (barW / 2) - 10); Canvas.SetTop(val, top - 15); BarChartCanvas.Children.Add(val);
                }

                // FIXED: Color is now Black
                TextBlock lbl = new TextBlock
                {
                    Text = topCarsData[index].Key.Split(' ').Length > 1 ? topCarsData[index].Key.Split(' ')[1] : topCarsData[index].Key,
                    FontSize = 10,
                    Foreground = Brushes.Black,
                    TextAlignment = TextAlignment.Center,
                    Width = barW + 10
                };
                Canvas.SetLeft(lbl, left - 5); Canvas.SetTop(lbl, h + 5); BarChartCanvas.Children.Add(lbl);
            }
        }

        private Point PointFromAngle(double cx, double cy, double r, double angleDegrees)
        {
            double angleRad = (angleDegrees - 90) * (Math.PI / 180);
            return new Point(cx + r * Math.Cos(angleRad), cy + r * Math.Sin(angleRad));
        }

        private void Nav_Admin_Click(object sender, RoutedEventArgs e)
        {
            string pass = ModernPasswordMsg.Show("Confirmez identité Admin");
            if (pass == "bilal123") this.NavigationService.Navigate(new AdminUsersPage(currentUser));
            else if (pass != null) ModernMsg.Show("Mot de passe incorrect.", "Erreur", "error");
        }
        private void Nav_Back_Click(object sender, RoutedEventArgs e) { if (this.NavigationService.CanGoBack) this.NavigationService.GoBack(); }
        private void Nav_Home_Click(object sender, RoutedEventArgs e) => this.NavigationService.Navigate(new categoriespage(currentUser));
        private void Nav_History_Click(object sender, RoutedEventArgs e) => this.NavigationService.Navigate(new HistoriquePage(currentUser));
        private void Nav_Logout_Click(object sender, RoutedEventArgs e) => this.NavigationService.Navigate(new loginpage());
        private void Nav_AddCar_Click(object sender, RoutedEventArgs e) => this.NavigationService.Navigate(new AddCarPage(currentUser));
    }
}