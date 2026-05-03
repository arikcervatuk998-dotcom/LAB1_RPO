using System.Windows;
using System.Windows.Media;

namespace TetrisWPF
{
    public class TetrisBoard : FrameworkElement
    {
        // Палитра фигур (локальная, чтобы не зависеть от MainWindow в дизайнере)
        private static readonly Color[] PieceColors = {
            Colors.Transparent, Colors.Cyan, Colors.Gold, Colors.MediumPurple,
            Colors.LimeGreen, Colors.Tomato, Colors.RoyalBlue, Colors.DarkOrange
        };

        public int[,] Grid { get; set; }
        public byte[,] CurrentPiece { get; set; }
        public int CurrentPieceX { get; set; }
        public int CurrentPieceY { get; set; }
        public int CurrentPieceType { get; set; }
        public int BlockSize { get; set; } = 30;
        public int Cols { get; set; } = 10;
        public int Rows { get; set; } = 20;

        protected override void OnRender(DrawingContext dc)
        {
            base.OnRender(dc);
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, RenderSize.Width, RenderSize.Height));

            if (Grid != null)
            {
                Pen gridPen = new Pen(new SolidColorBrush(Color.FromRgb(45, 45, 65)), 1);
                double w = Cols * BlockSize;
                double h = Rows * BlockSize;

                for (int i = 0; i <= Cols; i++)
                    dc.DrawLine(gridPen, new System.Windows.Point(i * BlockSize, 0), new System.Windows.Point(i * BlockSize, h));
                for (int i = 0; i <= Rows; i++)
                    dc.DrawLine(gridPen, new System.Windows.Point(0, i * BlockSize), new System.Windows.Point(w, i * BlockSize));

                for (int r = 0; r < Rows; r++)
                    for (int c = 0; c < Cols; c++)
                        if (Grid[r, c] > 0)
                            DrawBlock(dc, c, r, PieceColors[Grid[r, c]]);
            }

            if (CurrentPiece != null && CurrentPieceType > 0)
            {
                Color color = PieceColors[CurrentPieceType];
                for (int r = 0; r < 4; r++)
                    for (int c = 0; c < 4; c++)
                        if (CurrentPiece[r, c] == 1 && CurrentPieceY + r >= 0)
                            DrawBlock(dc, CurrentPieceX + c, CurrentPieceY + r, color);
            }
        }

        private void DrawBlock(DrawingContext dc, int x, int y, Color color)
        {
            Rect rect = new Rect(x * BlockSize + 1, y * BlockSize + 1, BlockSize - 2, BlockSize - 2);
            dc.DrawRectangle(new SolidColorBrush(color), new Pen(new SolidColorBrush(Color.FromRgb(70, 70, 90)), 1), rect);
        }
    }
}