using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace TP15
{
    public partial class MainWindow : Window
    {
        private Random random = new Random();
        private List<Color> colors = new List<Color>
        {
            Colors.Red,
            Colors.Blue,
            Colors.Green,
            Colors.Yellow,
            Colors.Purple,
            Colors.Orange,
            Colors.Cyan,
            Colors.Magenta
        };

        private List<Button> garlandButtons = new List<Button>();
        private Button selectedButton;
        private DispatcherTimer colorTimer;

        public MainWindow()
        {
            InitializeComponent();
            InitializeTimer();
        }

        private void InitializeTimer()
        {
            colorTimer = new DispatcherTimer();
            colorTimer.Interval = TimeSpan.FromMilliseconds(1000);
            colorTimer.Tick += ColorTimer_Tick;
            colorTimer.Start();
        }


        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Point clickPosition = e.GetPosition(MainCanvas);

            Button newButton = new Button
            {
                Content = $"Клик!",
                Width = 80,
                Height = 35,
                Background = new SolidColorBrush(GetRandomColor()),
                Foreground = Brushes.White,
                FontWeight = FontWeights.Bold,
                BorderThickness = new Thickness(2),
                BorderBrush = Brushes.Black
            };
            Canvas.SetLeft(newButton, clickPosition.X - newButton.Width / 2);
            Canvas.SetTop(newButton, clickPosition.Y - newButton.Height / 2);

            newButton.Click += (s, args) =>
            {
                SelectButton(newButton);
            };

            MainCanvas.Children.Add(newButton);

            SelectButton(newButton);
        }



        private void CreateGarlandBtn_Click(object sender, RoutedEventArgs e)
        {
            foreach (Button btn in garlandButtons)
            {
                MainCanvas.Children.Remove(btn);
            }
            garlandButtons.Clear();

            double startX = 100;
            double y = 150;
            int buttonCount = random.Next(5, 11); // 5-10 кнопок

            for (int i = 0; i < buttonCount; i++)
            {
                Button garlandButton = new Button
                {
                    Content = $"{i + 1}",
                    Width = 50,
                    Height = 50,
                    Background = new SolidColorBrush(GetRandomColorForGarland(i)),
                    Foreground = Brushes.White,
                    FontWeight = FontWeights.Bold,
                    FontSize = 14
                };

                Canvas.SetLeft(garlandButton, startX + i * 70);
                Canvas.SetTop(garlandButton, y);

                garlandButton.Click += (s, args) =>
                {
                    SelectButton(garlandButton);
                };

                MainCanvas.Children.Add(garlandButton);
                garlandButtons.Add(garlandButton);
            }


            if (garlandButtons.Count > 0)
            {
                SelectButton(garlandButtons[0]);
            }
        }

        private void ChangeColorsBtn_Click(object sender, RoutedEventArgs e)
        {
            ChangeGarlandColors();
        }

        private void ColorTimer_Tick(object sender, EventArgs e)
        {
            ChangeGarlandColors();
        }

        private void ChangeGarlandColors()
        {
            for (int i = 0; i < garlandButtons.Count; i++)
            {
                garlandButtons[i].Background = new SolidColorBrush(GetRandomColorForGarland(i));
            }
        }
        private Color GetRandomColorForGarland(int index)
        {
            Color newColor;
            int attempts = 0;

            do
            {
                newColor = GetRandomColor();
                attempts++;
                if (attempts > 20) break;
            }
            while (index > 0 &&
                   garlandButtons.Count > index - 1 &&
                   ((SolidColorBrush)garlandButtons[index - 1].Background).Color == newColor);

            return newColor;
        }


        private void MoveUpBtn_Click(object sender, RoutedEventArgs e)
        {
            MoveSelectedButton(0, -15);
        }

        private void MoveDownBtn_Click(object sender, RoutedEventArgs e)
        {
            MoveSelectedButton(0, 15);
        }

        private void MoveLeftBtn_Click(object sender, RoutedEventArgs e)
        {
            MoveSelectedButton(-15, 0);
        }

        private void MoveRightBtn_Click(object sender, RoutedEventArgs e)
        {
            MoveSelectedButton(15, 0);
        }

        private void MoveSelectedButton(double deltaX, double deltaY)
        {
            if (selectedButton != null)
            {
                double currentX = Canvas.GetLeft(selectedButton);
                double currentY = Canvas.GetTop(selectedButton);
                double newX = currentX + deltaX;
                double newY = currentY + deltaY;


                if (newX >= 0 && newX <= MainCanvas.ActualWidth - selectedButton.Width)
                {
                    Canvas.SetLeft(selectedButton, newX);
                }

                if (newY >= 0 && newY <= MainCanvas.ActualHeight - selectedButton.Height)
                {
                    Canvas.SetTop(selectedButton, newY);
                }
            }
            else
            {
                MessageBox.Show("Сначала выберите объект для перемещения!", "Внимание",
                              MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }


        private void ClearBtn_Click(object sender, RoutedEventArgs e)
        {
            MainCanvas.Children.Clear();
            garlandButtons.Clear();
            selectedButton = null;
        }

        private void SelectButton(Button button)
        {

            foreach (var child in MainCanvas.Children)
            {
                if (child is Button btn)
                {
                    btn.BorderBrush = Brushes.Black;
                    btn.BorderThickness = new Thickness(2);
                }
            }


            selectedButton = button;
            button.BorderBrush = Brushes.Red;
            button.BorderThickness = new Thickness(4);
        }

        private Color GetRandomColor()
        {
            return colors[random.Next(colors.Count)];
        }
    }
}