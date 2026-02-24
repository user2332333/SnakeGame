using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SnakeGame
{
    public partial class Form1 : Form
    {

        List<SnakePart> snake = new List<SnakePart>();

        SnakePart food = new SnakePart();

        // Për numra random
        Random random = new Random();

        // Madhësia e çdo katrori
        int boxSize = 20;

        // Drejtimi i gjarprit
        string direction = "right";

        // Pauzë
        bool paused = false;

        // Pikët dhe niveli
        int score = 0;
        int level = 1;

        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true; // shmang dridhjen
        }

        // Kur hapet loja
        private void Form1_Load(object sender, EventArgs e)
        {
            StartGame();
        }

        // Fillimi i lojës
        void StartGame()
        {
            snake.Clear();
            snake.Add(new SnakePart { X = 5, Y = 5 });

            direction = "right";
            score = 0;
            level = 1;
            paused = false;

            gameTimer.Interval = 150;
            CreateFood();
            gameTimer.Start();
        }

        // Krijon ushqimin
        void CreateFood()
        {
            food.X = random.Next(0, ClientSize.Width / boxSize);
            food.Y = random.Next(0, ClientSize.Height / boxSize);
        }

        // Çdo lëvizje e lojës
        private void gameTimer_Tick(object sender, EventArgs e)
        {
            if (paused) return;

            // Trupi ndjek kokën
            for (int i = snake.Count - 1; i > 0; i--)
            {
                snake[i].X = snake[i - 1].X;
                snake[i].Y = snake[i - 1].Y;
            }

            // Lëvizja e kokës
            if (direction == "right") snake[0].X++;
            if (direction == "left") snake[0].X--;
            if (direction == "up") snake[0].Y--;
            if (direction == "down") snake[0].Y++;

            CheckCollision();
            Invalidate(); // rifreskon ekranin
        }

        // Vizaton lojën
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            // Vizato gjarprin
            foreach (SnakePart part in snake)
            {
                g.FillRectangle(Brushes.Lime,
                    part.X * boxSize,
                    part.Y * boxSize,
                    boxSize,
                    boxSize);
            }

            // Vizato ushqimin
            g.FillRectangle(Brushes.Red,
                food.X * boxSize,
                food.Y * boxSize,
                boxSize,
                boxSize);

            // Teksti
            g.DrawString("Score: " + score, Font, Brushes.White, 10, 10);
            g.DrawString("Level: " + level, Font, Brushes.White, 10, 30);

            // Pauza
            if (paused)
            {
                g.DrawString("PAUSED",
                    new Font("Arial", 24, FontStyle.Bold),
                    Brushes.Yellow,
                    Width / 2 - 70,
                    Height / 2 - 30);
            }
        }

        // Kontrollon përplasjet
        void CheckCollision()
        {
            // Nëse ha ushqimin
            if (snake[0].X == food.X && snake[0].Y == food.Y)
            {
                snake.Add(new SnakePart
                {
                    X = snake[snake.Count - 1].X,
                    Y = snake[snake.Count - 1].Y
                });

                score += 10;

                if (score % 50 == 0)
                {
                    level++;
                    if (gameTimer.Interval > 50)
                        gameTimer.Interval -= 15;
                }

                CreateFood();
                return;
            }

            // Përplasje me mur
            if (snake[0].X < 0 || snake[0].Y < 0 ||
                snake[0].X >= ClientSize.Width / boxSize ||
                snake[0].Y >= ClientSize.Height / boxSize)
            {
                GameOver();
            }

            // Përplasje me veten
            for (int i = 1; i < snake.Count; i++)
            {
                if (snake[0].X == snake[i].X &&
                    snake[0].Y == snake[i].Y)
                {
                    GameOver();
                }
            }
        }

        // Fundi i lojës
        
        private void ShowGameOver()
        {
            gameTimer.Stop(); // timer i lojës
            lblFinalScore.Text = "Score: " + score;
            pnlGameOver.BringToFront();
            pnlGameOver.Visible = true;
        }

        void GameOver()
        {
            ShowGameOver();
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            pnlGameOver.Visible = false;
            StartGame();
        }
        // Tastet
        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
                paused = !paused;

            if (e.KeyCode == Keys.R)
                StartGame();

            if (e.KeyCode == Keys.Right && direction != "left")
                direction = "right";
            if (e.KeyCode == Keys.Left && direction != "right")
                direction = "left";
            if (e.KeyCode == Keys.Up && direction != "down")
                direction = "up";
            if (e.KeyCode == Keys.Down && direction != "up")
                direction = "down";
        }

    }
}