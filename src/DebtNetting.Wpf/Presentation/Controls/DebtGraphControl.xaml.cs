using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using DebtNetting.Wpf.Presentation.Models;

namespace DebtNetting.Wpf.Presentation.Controls;

public partial class DebtGraphControl : UserControl
{
    public DebtGraphControl()
    {
        InitializeComponent();
    }

    #region EdgesSource dependency property

    public static readonly DependencyProperty EdgesSourceProperty =
        DependencyProperty.Register(
            nameof(EdgesSource),
            typeof(IEnumerable<IDebtEdge>),
            typeof(DebtGraphControl),
            new PropertyMetadata(null, OnEdgesSourceChanged));

    public IEnumerable<IDebtEdge> EdgesSource
    {
        get => (IEnumerable<IDebtEdge>)GetValue(EdgesSourceProperty)!;
        set => SetValue(EdgesSourceProperty, value);
    }

    private static void OnEdgesSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var control = (DebtGraphControl)d;

        if (e.OldValue is INotifyCollectionChanged oldCollection)
        {
            oldCollection.CollectionChanged -= control.EdgesCollectionChanged;
        }

        if (e.NewValue is INotifyCollectionChanged newCollection)
        {
            newCollection.CollectionChanged += control.EdgesCollectionChanged;
        }

        control.Redraw();
    }

    private void EdgesCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        Redraw();
    }

    #endregion

    private void GraphCanvas_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        Redraw();
    }

    private void Redraw()
    {
        GraphCanvas.Children.Clear();

        var edges = EdgesSource?.Where(e =>
                e != null &&
                !string.IsNullOrWhiteSpace(e.FromCompany) &&
                !string.IsNullOrWhiteSpace(e.ToCompany) &&
                e.Amount > 0)
            .ToList();

        if (edges == null || edges.Count == 0)
        {
            var emptyText = new TextBlock
            {
                Text = "No data to display.\nRun netting first or load claims.",
                Foreground = Brushes.Gray,
                TextAlignment = TextAlignment.Center
            };

            Canvas.SetLeft(emptyText, 20);
            Canvas.SetTop(emptyText, 20);
            GraphCanvas.Children.Add(emptyText);
            return;
        }

        var companies = edges
            .SelectMany(e => new[] { e.FromCompany.Trim(), e.ToCompany.Trim() })
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(name => name)
            .ToList();

        if (companies.Count == 0)
            return;

        double width = GraphCanvas.ActualWidth;
        double height = GraphCanvas.ActualHeight;

        if (width <= 0)
            width = 600;
        if (height <= 0)
            height = 400;

        var center = new Point(width / 2.0, height / 2.0);
        double nodeRadius = 20;
        double radius = Math.Min(width, height) / 2.0 - nodeRadius - 20;
        if (radius < 50)
            radius = 50;

        var positions = new Dictionary<string, Point>(StringComparer.OrdinalIgnoreCase);

        for (int i = 0; i < companies.Count; i++)
        {
            double angle = 2 * Math.PI * i / companies.Count;
            double x = center.X + radius * Math.Cos(angle);
            double y = center.Y + radius * Math.Sin(angle);

            positions[companies[i]] = new Point(x, y);
        }

        foreach (var edge in edges)
        {
            if (!positions.TryGetValue(edge.FromCompany.Trim(), out var fromPos) ||
                !positions.TryGetValue(edge.ToCompany.Trim(), out var toPos))
                continue;

            var line = new Line
            {
                X1 = fromPos.X,
                Y1 = fromPos.Y,
                X2 = toPos.X,
                Y2 = toPos.Y,
                Stroke = new SolidColorBrush(Color.FromRgb(37, 99, 235)),
                StrokeThickness = 1.5
            };
            GraphCanvas.Children.Add(line);

            DrawArrowHead(fromPos, toPos);

            // amount label in the middle
            var midX = (fromPos.X + toPos.X) / 2.0;
            var midY = (fromPos.Y + toPos.Y) / 2.0;

            var amountText = new TextBlock
            {
                Text = edge.Amount.ToString("N0"),
                Foreground = Brushes.Black,
                FontSize = 11,
                Background = new SolidColorBrush(Color.FromArgb(200, 255, 255, 255))
            };

            var textBorder = new Border
            {
                Child = amountText,
                CornerRadius = new CornerRadius(4),
                Padding = new Thickness(3, 1, 3, 1),
                BorderBrush = new SolidColorBrush(Color.FromRgb(229, 231, 235)), // #E5E7EB
                BorderThickness = new Thickness(1),
                Background = new SolidColorBrush(Color.FromArgb(220, 255, 255, 255))
            };

            Canvas.SetLeft(textBorder, midX - 20);
            Canvas.SetTop(textBorder, midY - 10);
            GraphCanvas.Children.Add(textBorder);
        }

        foreach (var company in companies)
        {
            var pos = positions[company];

            var node = new Ellipse
            {
                Width = nodeRadius * 2,
                Height = nodeRadius * 2,
                Fill = new SolidColorBrush(Color.FromRgb(248, 250, 252)), // #F8FAFC
                Stroke = new SolidColorBrush(Color.FromRgb(148, 163, 184)), // #94A3B8
                StrokeThickness = 1.5
            };

            Canvas.SetLeft(node, pos.X - node.Width / 2);
            Canvas.SetTop(node, pos.Y - node.Height / 2);
            GraphCanvas.Children.Add(node);

            var label = new TextBlock
            {
                Text = company,
                FontSize = 11,
                Foreground = Brushes.Black,
                TextAlignment = TextAlignment.Center
            };

            var labelBorder = new Border
            {
                Child = label,
                Background = Brushes.White,
                CornerRadius = new CornerRadius(4),
                Padding = new Thickness(4, 1, 4, 1)
            };

            Canvas.SetLeft(labelBorder, pos.X - 40);
            Canvas.SetTop(labelBorder, pos.Y + nodeRadius + 2);
            GraphCanvas.Children.Add(labelBorder);
        }
    }

    private void DrawArrowHead(Point from, Point to)
    {
        var direction = new Vector(to.X - from.X, to.Y - from.Y);
        if (direction.Length < 1)
            return;

        direction.Normalize();

        double arrowLength = 10;
        double arrowWidth = 5;

        var arrowEnd = to - direction * 15; // slightly before the node
        var normal = new Vector(-direction.Y, direction.X);

        var p1 = arrowEnd;
        var p2 = arrowEnd - direction * arrowLength + normal * arrowWidth;
        var p3 = arrowEnd - direction * arrowLength - normal * arrowWidth;

        var polygon = new Polygon
        {
            Points = new PointCollection { p1, p2, p3 },
            Fill = new SolidColorBrush(Color.FromRgb(37, 99, 235)),
            Stroke = Brushes.Transparent
        };

        GraphCanvas.Children.Add(polygon);
    }
}
