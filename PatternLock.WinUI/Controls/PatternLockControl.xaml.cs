using Microsoft.UI;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using System;
using System.Collections.Generic;
using System.Linq;
using Windows.Foundation;


// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace PatternLock.WinUI.Controls
{
    public sealed partial class PatternLockControl : UserControl
    {
        private const int GridSize = 3;
        private const double DotSize = 28;
        private const double Spacing = 100;

        private readonly List<Ellipse> _dots = new();
        private readonly List<int> _pattern = new();
        private readonly List<Line> _lines = new();

        private bool _isDrawing;
        private Ellipse? _lastDot;
        private Line? _tempLine;

        public event EventHandler<string>? PatternCompleted;

        public PatternLockControl()
        {
            this.InitializeComponent();
            CreateDots();
        }

        private void CreateDots()
        {
            int index = 0;

            for (int row = 0; row < GridSize; row++)
            {
                for (int col = 0; col < GridSize; col++)
                {
                    var dot = new Ellipse
                    {
                        Width = DotSize,
                        Height = DotSize,
                        Fill = new SolidColorBrush(Colors.White),
                        Tag = index
                    };

                    Canvas.SetLeft(dot, col * Spacing + 40);
                    Canvas.SetTop(dot, row * Spacing + 40);

                    _dots.Add(dot);
                    RootCanvas.Children.Add(dot);
                    index++;
                }
            }
        }

        private void OnPointerPressed(object sender, PointerRoutedEventArgs e)
        {
            Reset();
            _isDrawing = true;
            TrySelectDot(e.GetCurrentPoint(RootCanvas).Position);
        }

        private void OnPointerMoved(object sender, PointerRoutedEventArgs e)
        {
            if (!_isDrawing) return;

            var pos = e.GetCurrentPoint(RootCanvas).Position;

            UpdateTempLine(pos);
            TrySelectDot(pos);
        }

        private void OnPointerReleased(object sender, PointerRoutedEventArgs e)
        {
            _isDrawing = false;
            RemoveTempLine();

            if (_pattern.Count >= 4)
            {
                string result = string.Join("-", _pattern);
                PatternCompleted?.Invoke(this, result);
            }
            else
            {
                Reset();
            }
        }

        private void TrySelectDot(Point pos)
        {
            foreach (var dot in _dots)
            {
                int index = (int)dot.Tag;
                if (_pattern.Contains(index)) continue;

                var center = GetCenter(dot);
                double dx = pos.X - center.X;
                double dy = pos.Y - center.Y;

                if (dx * dx + dy * dy <= (DotSize / 2) * (DotSize / 2))
                {
                    AutoSelectIntermediate(dot);
                    SelectDot(dot);
                }
            }
        }

        private void AutoSelectIntermediate(Ellipse newDot)
        {
            if (_lastDot == null) return;

            int last = (int)_lastDot.Tag;
            int current = (int)newDot.Tag;

            int middle = GetMiddleDot(last, current);

            if (middle >= 0 && !_pattern.Contains(middle))
            {
                var midDot = _dots.First(d => (int)d.Tag == middle);
                SelectDot(midDot);
            }
        }

        private int GetMiddleDot(int a, int b)
        {
            int[,] skip =
            {
                {0,1,-1},{0,2,1},{0,3,-1},{0,6,3},
                {2,8,5},{6,8,7},{0,8,4},{2,6,4}
            };

            for (int i = 0; i < skip.GetLength(0); i++)
                if ((skip[i, 0] == a && skip[i, 1] == b) ||
                    (skip[i, 0] == b && skip[i, 1] == a))
                    return skip[i, 2];

            return -1;
        }

        private void SelectDot(Ellipse dot)
        {
            dot.Fill = new SolidColorBrush(Colors.DeepSkyBlue);
            _pattern.Add((int)dot.Tag);

            if (_lastDot != null)
                DrawLine(_lastDot, dot);

            _lastDot = dot;
        }

        private void DrawLine(Ellipse from, Ellipse to)
        {
            var line = new Line
            {
                Stroke = new SolidColorBrush(Colors.DeepSkyBlue),
                StrokeThickness = 4
            };

            var c1 = GetCenter(from);
            var c2 = GetCenter(to);

            line.X1 = c1.X;
            line.Y1 = c1.Y;
            line.X2 = c2.X;
            line.Y2 = c2.Y;

            _lines.Add(line);
            RootCanvas.Children.Insert(0, line);
        }

        private void UpdateTempLine(Point pos)
        {
            if (_lastDot == null) return;

            if (_tempLine == null)
            {
                _tempLine = new Line
                {
                    Stroke = new SolidColorBrush(Colors.LightSkyBlue),
                    StrokeThickness = 2
                };
                RootCanvas.Children.Insert(0, _tempLine);
            }

            var center = GetCenter(_lastDot);

            _tempLine.X1 = center.X;
            _tempLine.Y1 = center.Y;
            _tempLine.X2 = pos.X;
            _tempLine.Y2 = pos.Y;
        }

        private void RemoveTempLine()
        {
            if (_tempLine != null)
                RootCanvas.Children.Remove(_tempLine);

            _tempLine = null;
        }

        private Point GetCenter(Ellipse e)
        {
            return new Point(
                Canvas.GetLeft(e) + DotSize / 2,
                Canvas.GetTop(e) + DotSize / 2);
        }

        public void Reset()
        {
            _pattern.Clear();
            _lastDot = null;

            foreach (var dot in _dots)
                dot.Fill = new SolidColorBrush(Colors.White);

            foreach (var line in _lines)
                RootCanvas.Children.Remove(line);

            _lines.Clear();
        }
    }
}
