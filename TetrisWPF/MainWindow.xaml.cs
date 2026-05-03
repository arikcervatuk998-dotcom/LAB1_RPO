using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace TetrisWPF
{
    public partial class MainWindow : Window
    {
        #region Константы
        private const int COLS = 10, ROWS = 20;
        #endregion

        #region Состояние игры
        private int[,] _board = new int[ROWS, COLS];
        private byte[,] _currentShape = new byte[4, 4];
        private byte[,] _nextShape = new byte[4, 4];
        private byte[,,] _shapes = new byte[8, 4, 4];

        private int _currentType, _nextType;
        private int _posX, _posY;
        private int _score = 0, _lines = 0, _level = 1;
        private bool _isGameOver = false, _isPaused = false, _isRunning = false;
        private int _tickInterval = 1000;
        private DispatcherTimer _timer;
        #endregion

        public MainWindow()
        {
            InitializeComponent();
            LoadShapes();
            _nextType = GetRandomPiece();
            UpdateNextBoard();
            SetupTimer();
        }

        #region Инициализация
        private void LoadShapes()
        {
            // I
            _shapes[1, 0, 1] = 1; _shapes[1, 0, 2] = 1; _shapes[1, 0, 3] = 1; _shapes[1, 1, 3] = 1;
            // O
            _shapes[2, 1, 1] = 1; _shapes[2, 1, 2] = 1; _shapes[2, 2, 1] = 1; _shapes[2, 2, 2] = 1;
            // T
            _shapes[3, 1, 1] = 1; _shapes[3, 1, 2] = 1; _shapes[3, 1, 3] = 1; _shapes[3, 2, 2] = 1;
            // S
            _shapes[4, 1, 2] = 1; _shapes[4, 1, 3] = 1; _shapes[4, 2, 1] = 1; _shapes[4, 2, 2] = 1;
            // Z
            _shapes[5, 1, 1] = 1; _shapes[5, 1, 2] = 1; _shapes[5, 2, 2] = 1; _shapes[5, 2, 3] = 1;
            // J
            _shapes[6, 1, 1] = 1; _shapes[6, 2, 1] = 1; _shapes[6, 2, 2] = 1; _shapes[6, 2, 3] = 1;
            // L
            _shapes[7, 1, 3] = 1; _shapes[7, 2, 1] = 1; _shapes[7, 2, 2] = 1; _shapes[7, 2, 3] = 1;
        }

        private void CopyShape(int type, byte[,] dest)
        {
            for (int r = 0; r < 4; r++)
                for (int c = 0; c < 4; c++)
                    dest[r, c] = _shapes[type, r, c];
        }

        private void SetupTimer()
        {
            _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(_tickInterval) };
            _timer.Tick += GameTick;
        }
        #endregion

        #region Игровой цикл
        private int GetRandomPiece() => new Random().Next(1, 8);

        private void StartGame()
        {
            Array.Clear(_board, 0, _board.Length);
            _score = 0; _lines = 0; _level = 1;
            _isGameOver = false; _isPaused = false; _isRunning = true;
            _tickInterval = 1000;
            _timer.Interval = TimeSpan.FromMilliseconds(_tickInterval);

            LblGameOver.Visibility = Visibility.Collapsed;
            BtnStart.Content = "RESTART";
            UpdateUI();
            SpawnPiece(); // Теперь корректно обновляет доску
            _timer.Start();
        }

        private void TogglePause()
        {
            if (!_isRunning || _isGameOver) return;
            _isPaused = !_isPaused;
            BtnPause.Content = _isPaused ? "RESUME" : "PAUSE";
            if (_isPaused) _timer.Stop(); else _timer.Start();
        }

        private void GameTick(object sender, EventArgs e)
        {
            if (!_isRunning || _isPaused || _isGameOver) return;
            if (!Move(0, 1)) LockPiece();
        }
        #endregion

        #region Механики
        private void SpawnPiece()
        {
            _currentType = _nextType;
            _nextType = GetRandomPiece();
            CopyShape(_currentType, _currentShape);
            CopyShape(_nextType, _nextShape);

            _posX = COLS / 2 - 2;
            _posY = 0;

            if (!IsValid(_currentShape, _posX, _posY))
            {
                _isGameOver = true;
                _isRunning = false;
                _timer.Stop();
                LblGameOver.Visibility = Visibility.Visible;
                BtnStart.Content = "START";
            }
            UpdateNextBoard();
            UpdateGameBoard(); // <--- ГЛАВНОЕ ИСПРАВЛЕНИЕ: Синхронизация
        }

        private bool IsValid(byte[,] shape, int x, int y)
        {
            for (int r = 0; r < 4; r++)
                for (int c = 0; c < 4; c++)
                    if (shape[r, c] == 1)
                    {
                        int bx = x + c, by = y + r;
                        if (bx < 0 || bx >= COLS || by >= ROWS) return false;
                        if (by >= 0 && _board[by, bx] != 0) return false;
                    }
            return true;
        }

        private void LockPiece()
        {
            for (int r = 0; r < 4; r++)
                for (int c = 0; c < 4; c++)
                    if (_currentShape[r, c] == 1 && _posY + r >= 0)
                        _board[_posY + r, _posX + c] = _currentType;

            ClearLines();
            SpawnPiece(); // Вызовет UpdateGameBoard внутри
        }

        private void ClearLines()
        {
            int cleared = 0;
            for (int r = ROWS - 1; r >= 0; r--)
            {
                bool full = true;
                for (int c = 0; c < COLS; c++) if (_board[r, c] == 0) { full = false; break; }
                if (full)
                {
                    cleared++;
                    for (int row = r; row > 0; row--)
                        for (int col = 0; col < COLS; col++)
                            _board[row, col] = _board[row - 1, col];
                    for (int col = 0; col < COLS; col++) _board[0, col] = 0;
                    r++;
                }
            }

            if (cleared > 0)
            {
                int[] lineScores = { 0, 100, 300, 500, 800 };
                _score += lineScores[cleared] * _level;
                _lines += cleared;
                _level = (_lines / 10) + 1;
                _tickInterval = Math.Max(100, 1000 - (_level - 1) * 80);
                _timer.Interval = TimeSpan.FromMilliseconds(_tickInterval);
                UpdateUI();
            }
        }

        private bool Move(int dx, int dy)
        {
            if (IsValid(_currentShape, _posX + dx, _posY + dy))
            {
                _posX += dx;
                _posY += dy;
                UpdateGameBoard(); // <--- Синхронизация при движении
                return true;
            }
            return false;
        }

        private void RotatePiece()
        {
            byte[,] rotated = new byte[4, 4];
            for (int r = 0; r < 4; r++)
                for (int c = 0; c < 4; c++)
                    rotated[c, 3 - r] = _currentShape[r, c];

            if (IsValid(rotated, _posX, _posY))
            {
                _currentShape = rotated;
                UpdateGameBoard(); // <--- Синхронизация при повороте
                return;
            }
            // Wall Kick
            int[] kicks = { -1, 1, -2, 2 };
            foreach (int k in kicks)
                if (IsValid(rotated, _posX + k, _posY))
                {
                    _currentShape = rotated;
                    _posX += k;
                    UpdateGameBoard(); // <--- Синхронизация при Wall Kick
                    return;
                }
        }

        private void HardDrop()
        {
            while (IsValid(_currentShape, _posX, _posY + 1)) _posY++;
            LockPiece();
        }

        private void UpdateUI()
        {
            TxtScore.Text = $"Score: {_score}";
            TxtLines.Text = $"Lines: {_lines}";
            TxtLevel.Text = $"Level: {_level}";
        }

        private void UpdateNextBoard()
        {
            NextBoard.Grid = null;
            NextBoard.CurrentPiece = _nextShape;
            NextBoard.CurrentPieceType = _nextType;
            NextBoard.BlockSize = 32;
            NextBoard.Cols = 4;
            NextBoard.Rows = 4;
            NextBoard.InvalidateVisual();
        }

        // НОВЫЙ МЕТОД: Связывает логику с UI
        private void UpdateGameBoard()
        {
            GameBoard.Grid = _board;
            GameBoard.CurrentPiece = _currentShape;
            GameBoard.CurrentPieceX = _posX;
            GameBoard.CurrentPieceY = _posY;
            GameBoard.CurrentPieceType = _currentType;
            GameBoard.InvalidateVisual();
        }
        #endregion

        #region Ввод и события
        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (!_isRunning || _isPaused || _isGameOver)
            {
                if (e.Key == Key.Enter || e.Key == Key.Space) StartGame();
                return;
            }

            switch (e.Key)
            {
                case Key.Left: Move(-1, 0); break;
                case Key.Right: Move(1, 0); break;
                case Key.Down: if (!Move(0, 1)) LockPiece(); break;
                case Key.Up: RotatePiece(); break;
                case Key.Space: HardDrop(); break;
                case Key.P: TogglePause(); break;
            }
            e.Handled = true;
        }

        private void BtnStart_Click(object sender, RoutedEventArgs e) => StartGame();
        private void BtnPause_Click(object sender, RoutedEventArgs e) => TogglePause();
        #endregion
    }
}