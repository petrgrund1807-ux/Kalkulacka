using System;
using System.Windows;
using System.Windows.Media;

namespace Kalkulačka
{
	public partial class MainWindow : Window
	{
		public MainWindow()
		{
			InitializeComponent();
		}

		private void Scitani_Click(object sender, RoutedEventArgs e)
		{
			double cislo1;
			double cislo2;

			if (!double.TryParse(cislo1TextBox.Text, out cislo1) ||
				!double.TryParse(cislo2TextBox.Text, out cislo2))
			{
				vysledekTextBlock.Text = "Neplatný vstup!";
				this.Background = Brushes.DarkRed;
				return;
			}

			if (cislo1 < 0 || cislo2 < 0)
			{
				vysledekTextBlock.Text = "Neplatný vstup: Záporná čísla nemůžete používat.";
				this.Background = Brushes.DarkRed;
				return;
			}

			vysledekTextBlock.Text = (cislo1 + cislo2).ToString();
		}

		private void Odcitani_Click(object sender, RoutedEventArgs e)
		{
			double cislo1;
			double cislo2;

			if (!double.TryParse(cislo1TextBox.Text, out cislo1) ||
				!double.TryParse(cislo2TextBox.Text, out cislo2))
			{
				vysledekTextBlock.Text = "Neplatný vstup!";
				this.Background = Brushes.DarkRed;
				return;
			}

			if (cislo1 < 0 || cislo2 < 0)
			{
				vysledekTextBlock.Text = "Neplatný vstup: Záporná čísla nemůžete používat.";
				this.Background = Brushes.DarkRed;
				return;
			}

			vysledekTextBlock.Text = (cislo1 - cislo2).ToString();
		}

		private void Nasobeni_Click(object sender, RoutedEventArgs e)
		{
			double cislo1;
			double cislo2;

			if (!double.TryParse(cislo1TextBox.Text, out cislo1) ||
				!double.TryParse(cislo2TextBox.Text, out cislo2))
			{
				vysledekTextBlock.Text = "Neplatný vstup!";
				this.Background = Brushes.DarkRed;
				return;
			}

			if (cislo2 == 0)
			{
				MessageBox.Show("Násobit nulou nelze!");
				this.Background = Brushes.DarkRed;
				vysledekTextBlock.Text = "Nulou nelze násobit!";
				return;
			}

			if (cislo1 == 0)
			{
				MessageBox.Show("Násobit nulou nelze!");
				this.Background = Brushes.DarkRed;
				vysledekTextBlock.Text = "Nulou nelze násobit!";
				return;
			}

			if (cislo1 < 0 || cislo2 < 0)
			{
				vysledekTextBlock.Text = "Neplatný vstup: Záporná čísla nemůžete používat.";
				this.Background = Brushes.DarkRed;
				return;
			}

			vysledekTextBlock.Text = (cislo1 * cislo2).ToString();
		}

		private void Deleni_Click(object sender, RoutedEventArgs e)
		{
			double cislo1;
			double cislo2;

			if (!double.TryParse(cislo1TextBox.Text, out cislo1) ||
				!double.TryParse(cislo2TextBox.Text, out cislo2))
			{
				vysledekTextBlock.Text = "Neplatný vstup!";
				this.Background = Brushes.DarkRed;
				return;
			}

			if (cislo1 < 0 || cislo2 < 0)
			{
				vysledekTextBlock.Text = "Neplatný vstup: Záporná čísla nemůžete používat.";
				this.Background = Brushes.DarkRed;
				return;
			}

			if (cislo2 == 0)
			{
				MessageBox.Show("Dělit nulou nelze!");
				vysledekTextBlock.Text = "Nulou nelze dělit!";
				this.Background = Brushes.DarkRed;
				return;
			}

			if (cislo1 == 0)
			{
				MessageBox.Show("Dělit nulou nelze!");
				vysledekTextBlock.Text = "Nulou nelze dělit!";
				this.Background = Brushes.DarkRed;
				return;
			}

			vysledekTextBlock.Text = (cislo1 / cislo2).ToString();
		}

		private void Reset_Click(object sender, RoutedEventArgs e)
		{
			cislo1TextBox.Text = "";
			cislo2TextBox.Text = "";
			vysledekTextBlock.Text = "Výsledek";
			this.Background = new SolidColorBrush(Color.FromRgb(0, 128, 255));
		}
	}
}
