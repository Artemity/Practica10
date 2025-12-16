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
        private Random random;
        private int[] originalArray;
        private int[] swappedArray;

        public MainWindow()
        {
            InitializeComponent();
            random = new Random();
            arrayItems = new ObservableCollection<ArrayItem>();
            ArrayItemsControl.ItemsSource = arrayItems;
        }

        private void CreateArrayBtn_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(SizeTextBox.Text, out int size) && size > 0 && size <= 100)
            {
                arrayItems.Clear();
                originalArray = new int[size];
                swappedArray = new int[size];

                for (int i = 0; i < size; i++)
                {
                    arrayItems.Add(new ArrayItem { Index = i, Value = 0 });
                    originalArray[i] = 0;
                    swappedArray[i] = 0;
                }

                StatusText.Text = $"Массив размером {size} создан успешно.";
                UpdateArrayInfo();
                DrawGraphs();
            }
            else
            {
                MessageBox.Show("Введите корректный размер массива (1-100)", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RandomFillBtn_Click(object sender, RoutedEventArgs e)
        {
            if (arrayItems.Count == 0)
            {
                MessageBox.Show("Сначала создайте массив", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            for (int i = 0; i < arrayItems.Count; i++)
            {
                int value = random.Next(-100, 101);
                arrayItems[i].Value = value;
                originalArray[i] = value;
                swappedArray[i] = value;
            }

            StatusText.Text = "Массив заполнен случайными значениями.";
            UpdateArrayInfo();
            DrawGraphs();
        }

        private void SwapMinMaxBtn_Click(object sender, RoutedEventArgs e)
        {
            if (arrayItems.Count == 0)
            {
                MessageBox.Show("Сначала создайте массив", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int[] arrayToProcess = (int[])originalArray.Clone();

            ArrayProcessor processor = new ArrayProcessor(arrayToProcess);
            swappedArray = processor.SwapMinMax();

            SwapInfoText.Text = processor.GetSwapInfo();

            StatusText.Text = "Минимальный и максимальный элементы поменяны местами во втором графике.";
            DrawGraphs();
        }

        private void UpdateGraphsBtn_Click(object sender, RoutedEventArgs e)
        {
            if (arrayItems.Count == 0)
            {
                MessageBox.Show("Сначала создайте массив", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            for (int i = 0; i < arrayItems.Count; i++)
            {
                originalArray[i] = arrayItems[i].Value;
            }

            swappedArray = (int[])originalArray.Clone();

            StatusText.Text = "Графики обновлены. Исходный массив сохранен.";
            UpdateArrayInfo();
            DrawGraphs();
        }

        private void ArrayItem_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (arrayItems.Count > 0)
            {
                for (int i = 0; i < arrayItems.Count; i++)
                {
                    originalArray[i] = arrayItems[i].Value;
                }
                swappedArray = (int[])originalArray.Clone();

                UpdateArrayInfo();
                DrawGraphs();
            }
        }

        private void UpdateArrayInfo()
        {
            if (arrayItems.Count == 0) return;

            ArrayProcessor processor = new ArrayProcessor(originalArray);

            ArrayInfoText.Text = $"Размер массива: {arrayItems.Count}";
            MinElementText.Text = $"Минимальный элемент: {processor.GetMinValue()} (индекс: {processor.GetMinIndex()})";
            MaxElementText.Text = $"Максимальный элемент: {processor.GetMaxValue()} (индекс: {processor.GetMaxIndex()})";
            SumText.Text = $"Сумма элементов: {processor.GetSum()}";
            AverageText.Text = $"Среднее значение: {processor.GetAverage():F2}";
        }

        private void DrawGraphs()
        {
            if (arrayItems.Count == 0) return;

            DrawGraph(OriginalGraphCanvas, originalArray, Brushes.Green, "Исходный массив");
            DrawGraph(SwappedGraphCanvas, swappedArray, Brushes.Orange, "После замены min и max");
        }

        private void DrawGraph(Canvas canvas, int[] array, Brush color, string title)
        {
            canvas.Children.Clear();

            if (array == null || array.Length == 0) return;

            double canvasWidth = canvas.ActualWidth;
            double canvasHeight = canvas.ActualHeight;

            if (canvasWidth == 0 || canvasHeight == 0)
            {
                canvasWidth = 400;
                canvasHeight = 300;
            }

            int minValue = int.MaxValue;
            int maxValue = int.MinValue;

            foreach (int value in array)
            {
                if (value < minValue) minValue = value;
                if (value > maxValue) maxValue = value;
            }

            if (minValue == maxValue)
            {
                minValue -= 1;
                maxValue += 1;
            }

            double valueRange = maxValue - minValue;
            double xStep = (canvasWidth - 40) / (array.Length - 1);
            double yScale = (canvasHeight - 80) / valueRange;

            DrawAxis(canvas, canvasWidth, canvasHeight);

            Polyline polyline = new Polyline
            {
                Stroke = color,
                StrokeThickness = 2,
                Points = new PointCollection()
            };

            ArrayProcessor processor = new ArrayProcessor(array);
            int minIdx = processor.GetMinIndex();
            int maxIdx = processor.GetMaxIndex();

            for (int i = 0; i < array.Length; i++)
            {
                double x = 30 + i * xStep;
                double y = canvasHeight - 50 - (array[i] - minValue) * yScale;

                polyline.Points.Add(new Point(x, y));

                Brush pointBrush = color;
                if (i == minIdx && i == maxIdx)
                {
                    pointBrush = Brushes.Purple;
                }
                else if (i == minIdx)
                {
                    pointBrush = Brushes.Red;
                }
                else if (i == maxIdx)
                {
                    pointBrush = Brushes.Blue;
                }

                Ellipse point = new Ellipse
                {
                    Width = 8,
                    Height = 8,
                    Fill = pointBrush,
                    Stroke = Brushes.Black,
                    StrokeThickness = 1
                };

                Canvas.SetLeft(point, x - 4);
                Canvas.SetTop(point, y - 4);
                canvas.Children.Add(point);

                TextBlock valueText = new TextBlock
                {
                    Text = array[i].ToString(),
                    FontSize = 10,
                    Foreground = Brushes.Black,
                    Background = Brushes.White,
                    Padding = new Thickness(2)
                };

                Canvas.SetLeft(valueText, x - 12);
                Canvas.SetTop(valueText, y - 25);
                canvas.Children.Add(valueText);

                TextBlock indexText = new TextBlock
                {
                    Text = i.ToString(),
                    FontSize = 10,
                    Foreground = Brushes.Black
                };

                Canvas.SetLeft(indexText, x - 5);
                Canvas.SetTop(indexText, canvasHeight - 35);
                canvas.Children.Add(indexText);

                if (i == minIdx || i == maxIdx)
                {
                    string label = i == minIdx ? "MIN" : "MAX";
                    Brush labelColor = i == minIdx ? Brushes.Red : Brushes.Blue;

                    TextBlock specialLabel = new TextBlock
                    {
                        Text = label,
                        FontSize = 9,
                        FontWeight = FontWeights.Bold,
                        Foreground = labelColor,
                        Background = Brushes.White
                    };

                    Canvas.SetLeft(specialLabel, x - 10);
                    Canvas.SetTop(specialLabel, y + 5);
                    canvas.Children.Add(specialLabel);
                }
            }

            canvas.Children.Add(polyline);

            TextBlock titleText = new TextBlock
            {
                Text = title,
                FontSize = 12,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.Black,
                HorizontalAlignment = HorizontalAlignment.Center
            };

            Canvas.SetLeft(titleText, canvasWidth / 2 - 60);
            Canvas.SetTop(titleText, 10);
            canvas.Children.Add(titleText);
        }

   

        private void DrawAxis(Canvas canvas, double width, double height)
        {
            Line xAxis = new Line
            {
                X1 = 30,
                Y1 = height - 50,
                X2 = width - 10,
                Y2 = height - 50,
                Stroke = Brushes.Black,
                StrokeThickness = 2
            };
            canvas.Children.Add(xAxis);

            Line yAxis = new Line
            {
                X1 = 30,
                Y1 = 30,
                X2 = 30,
                Y2 = height - 50,
                Stroke = Brushes.Black,
                StrokeThickness = 2
            };
            canvas.Children.Add(yAxis);

            Polygon xArrow = new Polygon
            {
                Points = new PointCollection
                {
                    new Point(width - 10, height - 50),
                    new Point(width - 20, height - 45),
                    new Point(width - 20, height - 55)
                },
                Fill = Brushes.Black
            };
            canvas.Children.Add(xArrow);

            Polygon yArrow = new Polygon
            {
                Points = new PointCollection
                {
                    new Point(30, 30),
                    new Point(25, 40),
                    new Point(35, 40)
                },
                Fill = Brushes.Black
            };
            canvas.Children.Add(yArrow);

            TextBlock xLabel = new TextBlock
            {
                Text = "Индекс",
                FontSize = 11,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.Black
            };
            Canvas.SetLeft(xLabel, width - 40);
            Canvas.SetTop(xLabel, height - 45);
            canvas.Children.Add(xLabel);

            TextBlock yLabel = new TextBlock
            {
                Text = "Значение",
                FontSize = 11,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.Black,
                RenderTransform = new RotateTransform(-90)
            };
            Canvas.SetLeft(yLabel, 5);
            Canvas.SetTop(yLabel, height / 2 - 30);
            canvas.Children.Add(yLabel);
        }
    }

    public class ArrayProcessor
    {
        private int[] array;
        private int minIndex;
        private int maxIndex;

        public ArrayProcessor(int[] array)
        {
            this.array = array;
            FindMinMax();
        }

        private void FindMinMax()
        {
            if (array == null || array.Length == 0)
            {
                minIndex = maxIndex = -1;
                return;
            }

            minIndex = maxIndex = 0;

            for (int i = 1; i < array.Length; i++)
            {
                if (array[i] < array[minIndex])
                {
                    minIndex = i;
                }
                if (array[i] > array[maxIndex])
                {
                    maxIndex = i;
                }
            }
        }

        public int[] SwapMinMax()
        {
            if (array == null || array.Length == 0)
                return array;

            int[] result = (int[])array.Clone();

            int temp = result[minIndex];
            result[minIndex] = result[maxIndex];
            result[maxIndex] = temp;

            return result;
        }

        public string GetSwapInfo()
        {
            if (array == null || array.Length == 0)
                return "Массив пуст";

            return $"Замена выполнена во втором графике: элемент [{minIndex}] = {array[minIndex]} ↔ элемент [{maxIndex}] = {array[maxIndex]}";
        }

        public int GetMinValue() => array != null && array.Length > 0 ? array[minIndex] : 0;
        public int GetMaxValue() => array != null && array.Length > 0 ? array[maxIndex] : 0;
        public int GetMinIndex() => minIndex;
        public int GetMaxIndex() => maxIndex;
        public int GetSum()
        {
            int sum = 0;
            if (array != null)
            {
                foreach (int value in array)
                {
                    sum += value;
                }
            }
            return sum;
        }
        public double GetAverage() => array != null && array.Length > 0 ? (double)GetSum() / array.Length : 0;
    }

    public class ArrayItem : NotifyPropertyChanged
    {
        private int index;
        private int value;

        public int Index
        {
            get => index;
            set { index = value; OnPropertyChanged(); }
        }

        public int Value
        {
            get => this.value;
            set { this.value = value; OnPropertyChanged(); }
        }
    }

    public class NotifyPropertyChanged : System.ComponentModel.INotifyPropertyChanged
    {
        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(propertyName));
        }
    }
}