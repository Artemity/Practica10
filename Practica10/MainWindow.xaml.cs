using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Practica10
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<ArrayItem> arrayItems;
        private Random random = new Random();
        private int[] originalArray;
        private int[] swappedArray;

        public MainWindow()
        {
            InitializeComponent();
            arrayItems = new ObservableCollection<ArrayItem>();
            ArrayItemsControl.ItemsSource = arrayItems;
        }

        private void CreateArrayBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(SizeTextBox.Text, out int size) || size < 1 || size > 100)
            {
                MessageBox.Show("Введите размер от 1 до 100", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            arrayItems.Clear();
            originalArray = new int[size];
            swappedArray = new int[size];

            for (int i = 0; i < size; i++)
            {
                arrayItems.Add(new ArrayItem { Index = i, Value = 0 });
                originalArray[i] = swappedArray[i] = 0;
            }
            UpdateAll();
        }

        private void RandomFillBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateArray()) return;

            for (int i = 0; i < arrayItems.Count; i++)
            {
                int value = random.Next(-100, 101);
                arrayItems[i].Value = value;
                originalArray[i] = swappedArray[i] = value;
            }
            UpdateAll();
        }

        private void SwapMinMaxBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateArray()) return;

            var processor = new ArrayProcessor(originalArray);
            swappedArray = processor.SwapMinMax();
            SwapInfoText.Text = processor.GetSwapInfo();
            DrawGraphs();
        }

        private void ArrayItem_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (arrayItems.Count == 0) return;

            for (int i = 0; i < arrayItems.Count; i++)
                originalArray[i] = arrayItems[i].Value;

            swappedArray = (int[])originalArray.Clone();
            UpdateAll();
        }

        private bool ValidateArray()
        {
            if (arrayItems.Count == 0)
            {
                MessageBox.Show("Сначала создайте массив", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            return true;
        }

        private void UpdateAll()
        {
            UpdateArrayInfo();
            DrawGraphs();
        }

        private void UpdateArrayInfo()
        {
            if (arrayItems.Count == 0) return;

            var processor = new ArrayProcessor(originalArray);
            ArrayInfoText.Text = $"Размер: {arrayItems.Count}";
            MinElementText.Text = $"Min: {processor.GetMinValue()} (индекс {processor.GetMinIndex()})";
            MaxElementText.Text = $"Max: {processor.GetMaxValue()} (индекс {processor.GetMaxIndex()})";
            SumText.Text = $"Сумма: {processor.GetSum()}";
            AverageText.Text = $"Среднее: {processor.GetAverage():F2}";
        }

        private void DrawGraphs()
        {
            DrawGraph(OriginalGraphCanvas, originalArray, Brushes.Green);
            DrawGraph(SwappedGraphCanvas, swappedArray, Brushes.Orange);
        }

        private void DrawGraph(Canvas canvas, int[] array, Brush color)
        {
            canvas.Children.Clear();
            if (array == null || array.Length == 0) return;

            double width = canvas.ActualWidth;
            double height = canvas.ActualHeight;
            if (width == 0 || height == 0) return;

            // Находим min и max значения
            int min = int.MaxValue, max = int.MinValue;
            foreach (int val in array)
            {
                if (val < min) min = val;
                if (val > max) max = val;
            }
            if (min == max) { min--; max++; }

            // Масштабирование
            double xStep = (width - 40) / Math.Max(1, array.Length - 1);
            double yScale = (height - 40) / (max - min);

            // Оси
            DrawAxis(canvas, width, height);

            // Линия графика
            var points = new PointCollection();
            for (int i = 0; i < array.Length; i++)
            {
                double x = 20 + i * xStep;
                double y = height - 20 - (array[i] - min) * yScale;
                points.Add(new Point(x, y));

                // Точка
                var ellipse = new Ellipse
                {
                    Width = 6,
                    Height = 6,
                    Fill = color,
                    Stroke = Brushes.Black
                };
                Canvas.SetLeft(ellipse, x - 3);
                Canvas.SetTop(ellipse, y - 3);
                canvas.Children.Add(ellipse);

                // Подпись значения
                if (array.Length <= 20) // Не перегружать при большом массиве
                {
                    var text = new TextBlock
                    {
                        Text = array[i].ToString(),
                        FontSize = 9,
                        Foreground = Brushes.Black
                    };
                    Canvas.SetLeft(text, x - 10);
                    Canvas.SetTop(text, y - 20);
                    canvas.Children.Add(text);
                }
            }

            var polyline = new Polyline
            {
                Points = points,
                Stroke = color,
                StrokeThickness = 2
            };
            canvas.Children.Insert(0, polyline);
        }

        private void DrawAxis(Canvas canvas, double width, double height)
        {
            // Ось X
            var xAxis = new Line
            {
                X1 = 20,
                Y1 = height - 20,
                X2 = width,
                Y2 = height - 20,
                Stroke = Brushes.Black,
                StrokeThickness = 1
            };
            canvas.Children.Add(xAxis);

            // Ось Y
            var yAxis = new Line
            {
                X1 = 20,
                Y1 = 20,
                X2 = 20,
                Y2 = height - 20,
                Stroke = Brushes.Black,
                StrokeThickness = 1
            };
            canvas.Children.Add(yAxis);
        }
    }

    public class ArrayProcessor
    {
        private readonly int[] array;
        private int minIndex, maxIndex;

        public ArrayProcessor(int[] array)
        {
            this.array = array ?? new int[0];
            FindMinMax();
        }

        private void FindMinMax()
        {
            if (array.Length == 0) return;

            minIndex = maxIndex = 0;
            for (int i = 1; i < array.Length; i++)
            {
                if (array[i] < array[minIndex]) minIndex = i;
                if (array[i] > array[maxIndex]) maxIndex = i;
            }
        }

        public int[] SwapMinMax()
        {
            if (array.Length == 0) return array;

            var result = (int[])array.Clone();
            (result[minIndex], result[maxIndex]) = (result[maxIndex], result[minIndex]);
            return result;
        }

        public string GetSwapInfo() =>
            array.Length > 0
                ? $"Замена: [{minIndex}]={array[minIndex]} ↔ [{maxIndex}]={array[maxIndex]}"
                : "Массив пуст";

        public int GetMinValue() => array.Length > 0 ? array[minIndex] : 0;
        public int GetMaxValue() => array.Length > 0 ? array[maxIndex] : 0;
        public int GetMinIndex() => minIndex;
        public int GetMaxIndex() => maxIndex;

        public int GetSum()
        {
            int sum = 0;
            foreach (int val in array) sum += val;
            return sum;
        }

        public double GetAverage() =>
            array.Length > 0 ? (double)GetSum() / array.Length : 0;
    }

    public class ArrayItem : NotifyPropertyChanged
    {
        public int Index { get; set; }

        private int _value;
        public int Value
        {
            get => _value;
            set { _value = value; OnPropertyChanged(); }
        }
    }

    public class NotifyPropertyChanged : System.ComponentModel.INotifyPropertyChanged
    {
        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(name));
        }
    }
}