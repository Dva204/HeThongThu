using System;
using System.Windows;
using System.Windows.Controls;

namespace HeThongPhat;

public sealed class CenteredCardPanel : Panel
{
    private const double Gap = 20;
    private int columns;
    private double cardWidth;
    private double cardHeight;

    protected override Size MeasureOverride(Size availableSize)
    {
        int count = InternalChildren.Count;
        if (count == 0) return new Size();

        // Prefer two balanced rows for the six diagrams and seven folders.
        int limit = count == 6 ? 3 : Math.Min(count, 4);
        columns = Math.Max(1, (int)Math.Min(limit, Math.Floor((availableSize.Width + Gap) / 280)));
        // Use the same width across sections even when a row has only one item.
        double width = availableSize.Width;
        cardWidth = width >= 1460 ? 350 : width >= 1260 ? 300 : Math.Min(260, width);
        cardHeight = 270;
        foreach (UIElement child in InternalChildren)
        {
            child.Measure(new Size(cardWidth, double.PositiveInfinity));
            cardHeight = Math.Max(cardHeight, child.DesiredSize.Height);
        }

        int rows = (count + columns - 1) / columns;
        return new Size(columns * (cardWidth + Gap) - Gap, rows * (cardHeight + Gap) - Gap);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        for (int i = 0; i < InternalChildren.Count; i++)
        {
            int row = i / columns;
            int rowCount = Math.Min(columns, InternalChildren.Count - row * columns);
            double left = (finalSize.Width - rowCount * (cardWidth + Gap) + Gap) / 2;
            double x = left + (i % columns) * (cardWidth + Gap);
            InternalChildren[i].Arrange(new Rect(x, row * (cardHeight + Gap), cardWidth, cardHeight));
        }
        return finalSize;
    }
}
