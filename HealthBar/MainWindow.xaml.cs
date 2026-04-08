using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Animation;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace HealthBar
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private int currentHealth = 100;
        private const int maxHealth = 100;

        public MainWindow()
        {
            InitializeComponent();
            UpdateHealthBar();
        }

        private void UpdateHealthBar()
        {
            try
            {
                // Calculate health percentage
                double healthPercentage = (currentHealth / (double)maxHealth) * 100;
                double healthWidth = (currentHealth / (double)maxHealth) * 500; // 500 is the container width

                // Determine health color based on health value
                SolidColorBrush healthColor;
                if (currentHealth > 66)
                    healthColor = (SolidColorBrush)Application.Current.Resources["HealthHighBrush"];
                else if (currentHealth > 33)
                    healthColor = (SolidColorBrush)Application.Current.Resources["HealthMediumBrush"];
                else
                    healthColor = (SolidColorBrush)Application.Current.Resources["HealthLowBrush"];

                // Animate health bar width change
                var widthAnimation = new DoubleAnimation(healthWidth, TimeSpan.FromMilliseconds(500));
                HealthBar.BeginAnimation(Rectangle.WidthProperty, widthAnimation);

                // Animate color change - clone the brush to make it mutable
                var currentColor = ((SolidColorBrush)HealthBar.Fill).Color;
                var newColor = healthColor.Color;

                // Create a new brush that we can animate
                var animatableBrush = new SolidColorBrush(currentColor);
                HealthBar.Fill = animatableBrush;

                var colorAnimation = new ColorAnimation(currentColor, newColor, TimeSpan.FromMilliseconds(300));
                animatableBrush.BeginAnimation(SolidColorBrush.ColorProperty, colorAnimation);

                // Trigger fade animation
                if (Application.Current.Resources["FadeHealthBar"] is Storyboard fadeStoryboard)
                {
                    fadeStoryboard.Begin(HealthBar, true);
                }

                // Trigger pulse animation if low health
                if (currentHealth <= 33)
                {
                    if (Application.Current.Resources["PulseHealthBar"] is Storyboard pulseStoryboard)
                    {
                        pulseStoryboard.Begin(HealthBar, true);
                    }
                }
                else
                {
                    HealthBar.BeginAnimation(UIElement.OpacityProperty, null);
                    HealthBar.Opacity = 1;
                }

                // Update text displays
                HealthValueDisplay.Text = $"Health: {currentHealth}/{maxHealth}";
                HealthTextOverlay.Text = $"{healthPercentage:F0}%";

                // Update status
                if (currentHealth <= 0)
                    StatusText.Text = "Defeated!";
                else if (currentHealth <= 33)
                    StatusText.Text = "Critical Health!";
                else if (currentHealth < 100)
                    StatusText.Text = "Damaged";
                else
                    StatusText.Text = "Full Health";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating health bar: {ex.Message}", "Error");
            }
        }

        private void OnTakeDamage(object sender, RoutedEventArgs e)
        {
            currentHealth = Math.Max(0, currentHealth - 10);
            UpdateHealthBar();
        }

        private void OnHeal(object sender, RoutedEventArgs e)
        {
            currentHealth = Math.Min(maxHealth, currentHealth + 20);
            UpdateHealthBar();
        }

        private void OnCriticalDamage(object sender, RoutedEventArgs e)
        {
            currentHealth = Math.Max(0, currentHealth - 50);
            UpdateHealthBar();
        }

        private void OnReset(object sender, RoutedEventArgs e)
        {
            currentHealth = maxHealth;
            UpdateHealthBar();
        }
    }
}