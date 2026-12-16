namespace DigitalClock;

public class ClockPainter : IDrawable
{
    // Размеры и отступы
    private const float DotSize = 15f;
    private const float Gap = 6f;
    private const float SpaceBetweenChars = 28f;

    private static readonly Color ActiveDotColor = Color.FromArgb("#FF1111");

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        var timeNow = DateTime.Now;
        string timeText = timeNow.ToString("HH:mm:ss");

        // Вычисляем ширину для центрирования
        float totalWidth = 0;
        foreach (var c in timeText)
            totalWidth += (5 * (DotSize + Gap)) + SpaceBetweenChars;

        float startX = (dirtyRect.Width - totalWidth) / 2 + SpaceBetweenChars / 2;
        float startY = (dirtyRect.Height - (7 * (DotSize + Gap))) / 2;

        float currentX = startX;

        foreach (char c in timeText)
        {
            if (c == ':')
            {
                DrawChar(canvas, PixelFont.ColonPattern, currentX, startY, 5);
            }
            else if (char.IsDigit(c))
            {
                int index = c - '0';
                DrawChar(canvas, PixelFont.DigitPatterns[index], currentX, startY, 5);
            }

            currentX += (5 * (DotSize + Gap)) + SpaceBetweenChars;
        }
    }

    private void DrawChar(ICanvas canvas, string pattern, float startX, float startY, int columns)
    {
        canvas.FillColor = ActiveDotColor;

        for (int row = 0; row < 7; row++)
        {
            for (int col = 0; col < columns; col++)
            {
                char pixelState = pattern[row * columns + col];

                if (pixelState == '1')
                {
                    float x = startX + col * (DotSize + Gap);
                    float y = startY + row * (DotSize + Gap);

                    canvas.FillEllipse(x, y, DotSize, DotSize);
                }
            }
        }
    }
}