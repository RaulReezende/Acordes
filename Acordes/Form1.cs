//using System;
//using System.Collections.Generic;
//using System.Drawing;
//using System.Windows.Forms;
//using System.Timers;
//using System.Linq;

//namespace Acordes
//{
//    public partial class MainForm : Form
//    {
//        private System.Timers.Timer timer;
//        private int currentChordIndex = 0;
//        private List<Chord> chords;
//        private List<Chord> availableChords;
//        private List<Chord> playedChords;
//        private int countdownValue = 5;
//        private bool isPaused = false;
//        private Random random = new Random();

//        // Cores personalizadas para um visual moderno
//        private Color backgroundColor = Color.FromArgb(45, 45, 48);
//        private Color panelColor = Color.FromArgb(62, 62, 66);
//        private Color textColor = Color.FromArgb(241, 241, 241);
//        private Color accentColor = Color.FromArgb(0, 122, 204);

//        // Componentes da interface
//        private Panel chordDiagramPanel;
//        private Panel infoPanel;
//        private Label chordNameLabel;
//        private Label chordInfoLabel;
//        private Label countdownLabel;
//        private Label chordCounterLabel;
//        private Button pauseButton;
//        private Label modeLabel;

//        public MainForm()
//        {
//            InitializeChords();
//            InitializeUI();
//            SetupTimer();
//            ResetRandomSequence();
//            DisplayCurrentChord();
//            StartCountdown();
//        }

//        private void InitializeUI()
//        {
//            this.Text = "Acordes de Violão Aleatórios";
//            this.Size = new Size(700, 600);
//            this.BackColor = backgroundColor;
//            this.FormBorderStyle = FormBorderStyle.FixedSingle;
//            this.MaximizeBox = false;
//            this.StartPosition = FormStartPosition.CenterScreen;

//            // Painel principal
//            Panel mainPanel = new Panel();
//            mainPanel.Dock = DockStyle.Fill;
//            mainPanel.BackColor = backgroundColor;
//            this.Controls.Add(mainPanel);

//            // Título
//            Label titleLabel = new Label();
//            titleLabel.Text = "Acordes de Violão Aleatórios";
//            titleLabel.Font = new Font("Segoe UI", 22, FontStyle.Bold);
//            titleLabel.ForeColor = textColor;
//            titleLabel.AutoSize = false;
//            titleLabel.Size = new Size(650, 60);
//            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
//            titleLabel.Location = new Point(25, 20);
//            mainPanel.Controls.Add(titleLabel);

//            // Modo atual
//            modeLabel = new Label();
//            modeLabel.Text = "Modo: Aleatório";
//            modeLabel.Font = new Font("Segoe UI", 12, FontStyle.Bold);
//            modeLabel.ForeColor = Color.Gold;
//            modeLabel.AutoSize = false;
//            modeLabel.Size = new Size(200, 30);
//            modeLabel.Location = new Point(25, 70);
//            modeLabel.TextAlign = ContentAlignment.MiddleLeft;
//            mainPanel.Controls.Add(modeLabel);

//            // Painel do diagrama do acorde
//            chordDiagramPanel = new Panel();
//            chordDiagramPanel.Size = new Size(350, 350);
//            chordDiagramPanel.Location = new Point(25, 120);
//            chordDiagramPanel.BackColor = panelColor;
//            chordDiagramPanel.BorderStyle = BorderStyle.FixedSingle;
//            chordDiagramPanel.Paint += ChordDiagramPanel_Paint;
//            mainPanel.Controls.Add(chordDiagramPanel);

//            // Painel de informações
//            infoPanel = new Panel();
//            infoPanel.Size = new Size(280, 350);
//            infoPanel.Location = new Point(395, 120);
//            infoPanel.BackColor = panelColor;
//            infoPanel.BorderStyle = BorderStyle.FixedSingle;
//            mainPanel.Controls.Add(infoPanel);

//            // Nome do acorde atual
//            chordNameLabel = new Label();
//            chordNameLabel.Font = new Font("Segoe UI", 32, FontStyle.Bold);
//            chordNameLabel.ForeColor = accentColor;
//            chordNameLabel.AutoSize = false;
//            chordNameLabel.Size = new Size(260, 70);
//            chordNameLabel.Location = new Point(10, 20);
//            chordNameLabel.TextAlign = ContentAlignment.MiddleCenter;
//            infoPanel.Controls.Add(chordNameLabel);

//            // Informações do acorde
//            chordInfoLabel = new Label();
//            chordInfoLabel.Font = new Font("Segoe UI", 12);
//            chordInfoLabel.ForeColor = textColor;
//            chordInfoLabel.AutoSize = false;
//            chordInfoLabel.Size = new Size(260, 150);
//            chordInfoLabel.Location = new Point(10, 110);
//            chordInfoLabel.TextAlign = ContentAlignment.TopLeft;
//            infoPanel.Controls.Add(chordInfoLabel);

//            // Controle de tempo
//            Label timerLabel = new Label();
//            timerLabel.Text = "Próximo acorde em:";
//            timerLabel.Font = new Font("Segoe UI", 12);
//            timerLabel.ForeColor = textColor;
//            timerLabel.AutoSize = false;
//            timerLabel.Size = new Size(150, 30);
//            timerLabel.Location = new Point(10, 280);
//            infoPanel.Controls.Add(timerLabel);

//            // Contador regressivo
//            countdownLabel = new Label();
//            countdownLabel.Text = "5";
//            countdownLabel.Font = new Font("Segoe UI", 24, FontStyle.Bold);
//            countdownLabel.ForeColor = Color.LightGreen;
//            countdownLabel.AutoSize = false;
//            countdownLabel.Size = new Size(80, 40);
//            countdownLabel.Location = new Point(180, 270);
//            countdownLabel.TextAlign = ContentAlignment.MiddleCenter;
//            infoPanel.Controls.Add(countdownLabel);

//            // Controles manuais - Linha 1
//            Button prevButton = new Button();
//            prevButton.Text = "◀ Anterior";
//            prevButton.Font = new Font("Segoe UI", 11);
//            prevButton.Size = new Size(120, 40);
//            prevButton.Location = new Point(25, 490);
//            prevButton.BackColor = accentColor;
//            prevButton.ForeColor = Color.White;
//            prevButton.FlatStyle = FlatStyle.Flat;
//            prevButton.Click += PrevButton_Click;
//            mainPanel.Controls.Add(prevButton);

//            Button nextButton = new Button();
//            nextButton.Text = "Próximo ▶";
//            nextButton.Font = new Font("Segoe UI", 11);
//            nextButton.Size = new Size(120, 40);
//            nextButton.Location = new Point(165, 490);
//            nextButton.BackColor = accentColor;
//            nextButton.ForeColor = Color.White;
//            nextButton.FlatStyle = FlatStyle.Flat;
//            nextButton.Click += NextButton_Click;
//            mainPanel.Controls.Add(nextButton);

//            // Botão de pausa
//            pauseButton = new Button();
//            pauseButton.Text = "⏸ Pausar";
//            pauseButton.Font = new Font("Segoe UI", 11);
//            pauseButton.Size = new Size(120, 40);
//            pauseButton.Location = new Point(305, 490);
//            pauseButton.BackColor = Color.FromArgb(180, 180, 180);
//            pauseButton.ForeColor = Color.Black;
//            pauseButton.FlatStyle = FlatStyle.Flat;
//            pauseButton.Click += PauseButton_Click;
//            mainPanel.Controls.Add(pauseButton);

//            Button resetButton = new Button();
//            resetButton.Text = "↻ Reiniciar";
//            resetButton.Font = new Font("Segoe UI", 11);
//            resetButton.Size = new Size(120, 40);
//            resetButton.Location = new Point(445, 490);
//            resetButton.BackColor = Color.FromArgb(180, 180, 180);
//            resetButton.ForeColor = Color.Black;
//            resetButton.FlatStyle = FlatStyle.Flat;
//            resetButton.Click += ResetButton_Click;
//            mainPanel.Controls.Add(resetButton);

//            // Controles adicionais - Linha 2
//            Button randomButton = new Button();
//            randomButton.Text = "🎲 Novo Aleatório";
//            randomButton.Font = new Font("Segoe UI", 11);
//            randomButton.Size = new Size(140, 40);
//            randomButton.Location = new Point(25, 540);
//            randomButton.BackColor = Color.FromArgb(156, 39, 176); // Roxo
//            randomButton.ForeColor = Color.White;
//            randomButton.FlatStyle = FlatStyle.Flat;
//            randomButton.Click += RandomButton_Click;
//            mainPanel.Controls.Add(randomButton);

//            Button sequenceButton = new Button();
//            sequenceButton.Text = "🔀 Nova Sequência";
//            sequenceButton.Font = new Font("Segoe UI", 11);
//            sequenceButton.Size = new Size(140, 40);
//            sequenceButton.Location = new Point(185, 540);
//            sequenceButton.BackColor = Color.FromArgb(255, 152, 0); // Laranja
//            sequenceButton.ForeColor = Color.White;
//            sequenceButton.FlatStyle = FlatStyle.Flat;
//            sequenceButton.Click += SequenceButton_Click;
//            mainPanel.Controls.Add(sequenceButton);

//            Button toggleModeButton = new Button();
//            toggleModeButton.Text = "🔄 Alternar Modo";
//            toggleModeButton.Font = new Font("Segoe UI", 11);
//            toggleModeButton.Size = new Size(140, 40);
//            toggleModeButton.Location = new Point(345, 540);
//            toggleModeButton.BackColor = Color.FromArgb(76, 175, 80); // Verde
//            toggleModeButton.ForeColor = Color.White;
//            toggleModeButton.FlatStyle = FlatStyle.Flat;
//            toggleModeButton.Click += ToggleModeButton_Click;
//            mainPanel.Controls.Add(toggleModeButton);

//            // Contador de acordes
//            chordCounterLabel = new Label();
//            chordCounterLabel.Font = new Font("Segoe UI", 12);
//            chordCounterLabel.ForeColor = textColor;
//            chordCounterLabel.AutoSize = false;
//            chordCounterLabel.Size = new Size(200, 30);
//            chordCounterLabel.Location = new Point(475, 70);
//            chordCounterLabel.TextAlign = ContentAlignment.MiddleRight;
//            mainPanel.Controls.Add(chordCounterLabel);

//            // Histórico de acordes
//            Label historyLabel = new Label();
//            historyLabel.Text = "Histórico:";
//            historyLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
//            historyLabel.ForeColor = textColor;
//            historyLabel.AutoSize = false;
//            historyLabel.Size = new Size(100, 30);
//            historyLabel.Location = new Point(395, 480);
//            historyLabel.TextAlign = ContentAlignment.MiddleLeft;
//            mainPanel.Controls.Add(historyLabel);

//            // Acordes já tocados
//            playedChordsLabel = new Label();
//            playedChordsLabel.Font = new Font("Segoe UI", 10);
//            playedChordsLabel.ForeColor = Color.LightGray;
//            playedChordsLabel.AutoSize = false;
//            playedChordsLabel.Size = new Size(280, 50);
//            playedChordsLabel.Location = new Point(395, 510);
//            playedChordsLabel.TextAlign = ContentAlignment.TopLeft;
//            mainPanel.Controls.Add(playedChordsLabel);
//        }

//        private void InitializeChords()
//        {
//            chords = new List<Chord>
//            {
//                new Chord("Dó (C)", new string[] { "x", "3", "2", "0", "1", "0" }, "C"),
//                new Chord("Ré (D)", new string[] { "x", "x", "0", "2", "3", "2" }, "D"),
//                new Chord("Mi (E)", new string[] { "0", "2", "2", "1", "0", "0" }, "E"),
//                new Chord("Fá (F)", new string[] { "1", "3", "3", "2", "1", "1" }, "F"),
//                new Chord("Sol (G)", new string[] { "3", "2", "0", "0", "0", "3" }, "G"),
//                new Chord("Lá (A)", new string[] { "x", "0", "2", "2", "2", "0" }, "A"),
//                new Chord("Si (Bm)", new string[] { "x", "2", "4", "4", "3", "2" }, "Bm"),
//                new Chord("Dó menor (Cm)", new string[] { "x", "3", "5", "5", "4", "3" }, "Cm"),
//                new Chord("Ré menor (Dm)", new string[] { "x", "x", "0", "2", "3", "1" }, "Dm"),
//                new Chord("Mi menor (Em)", new string[] { "0", "2", "2", "0", "0", "0" }, "Em"),
//                new Chord("Fá maior (F)", new string[] { "1", "3", "3", "2", "1", "1" }, "F"),
//                new Chord("Sol menor (Gm)", new string[] { "3", "5", "5", "3", "3", "3" }, "Gm"),
//                new Chord("Lá menor (Am)", new string[] { "x", "0", "2", "2", "1", "0" }, "Am"),
//                new Chord("Si (B)", new string[] { "x", "2", "4", "4", "4", "2" }, "B"),
//                new Chord("Dó# (C#)", new string[] { "x", "4", "6", "6", "5", "4" }, "C#"),
//                new Chord("Ré# (D#)", new string[] { "x", "x", "1", "3", "4", "3" }, "D#")
//            };
//        }

//        private void ResetRandomSequence()
//        {
//            // Cria uma cópia da lista de acordes disponíveis
//            availableChords = new List<Chord>(chords);
//            playedChords = new List<Chord>();

//            // Embaralha a lista de acordes disponíveis
//            availableChords = availableChords.OrderBy(x => random.Next()).ToList();

//            // Seleciona o primeiro acorde
//            if (availableChords.Count > 0)
//            {
//                currentChordIndex = 0;
//                playedChords.Add(availableChords[0]);
//            }

//            UpdatePlayedChordsLabel();
//        }

//        private void GetNextRandomChord()
//        {
//            if (availableChords.Count == 0)
//            {
//                // Se todos os acordes foram tocados, reinicia a sequência
//                ResetRandomSequence();
//                return;
//            }

//            // Move para o próximo acorde na sequência embaralhada
//            currentChordIndex = (currentChordIndex + 1) % availableChords.Count;

//            // Adiciona ao histórico
//            playedChords.Add(availableChords[currentChordIndex]);

//            // Se já tocou todos os acordes, reinicia
//            if (playedChords.Count >= chords.Count)
//            {
//                ResetRandomSequence();
//            }

//            UpdatePlayedChordsLabel();
//        }

//        private void GetRandomSingleChord()
//        {
//            // Seleciona um acorde completamente aleatório (pode repetir)
//            int randomIndex = random.Next(0, chords.Count);
//            currentChordIndex = randomIndex;

//            // Adiciona ao histórico
//            playedChords.Add(chords[randomIndex]);

//            // Mantém apenas os últimos 5 acordes no histórico
//            if (playedChords.Count > 5)
//            {
//                playedChords.RemoveAt(0);
//            }

//            UpdatePlayedChordsLabel();
//        }

//        private void UpdatePlayedChordsLabel()
//        {
//            if (playedChordsLabel != null && playedChords != null && playedChords.Count > 0)
//            {
//                string historyText = "";
//                int startIndex = Math.Max(0, playedChords.Count - 5); // Mostra os últimos 5

//                for (int i = startIndex; i < playedChords.Count; i++)
//                {
//                    historyText += playedChords[i].Symbol;
//                    if (i < playedChords.Count - 1) historyText += " → ";
//                }

//                playedChordsLabel.Text = historyText;
//            }
//        }

//        private void SetupTimer()
//        {
//            timer = new System.Timers.Timer(1000); // 1 segundo para o contador
//            timer.Elapsed += TimerElapsed;
//            timer.AutoReset = true;
//            timer.Enabled = true;
//        }

//        private void TimerElapsed(object sender, ElapsedEventArgs e)
//        {
//            if (!isPaused)
//            {
//                this.Invoke((MethodInvoker)delegate
//                {
//                    countdownValue--;
//                    countdownLabel.Text = countdownValue.ToString();

//                    // Mudar cor quando estiver perto de trocar
//                    if (countdownValue <= 3)
//                        countdownLabel.ForeColor = Color.Orange;
//                    if (countdownValue <= 1)
//                        countdownLabel.ForeColor = Color.Red;

//                    if (countdownValue <= 0)
//                    {
//                        GetNextRandomChord();
//                        DisplayCurrentChord();
//                        countdownValue = 5;
//                        countdownLabel.ForeColor = Color.LightGreen;
//                    }
//                });
//            }
//        }

//        private void DisplayCurrentChord()
//        {
//            Chord currentChord;

//            if (isRandomMode)
//            {
//                // Modo aleatório único
//                currentChord = chords[currentChordIndex];
//            }
//            else
//            {
//                // Modo sequência sem repetição
//                currentChord = availableChords[currentChordIndex];
//            }

//            chordNameLabel.Text = currentChord.Name;
//            chordInfoLabel.Text = $"Posição dos dedos:\n\n";

//            for (int i = 0; i < currentChord.Fingers.Length; i++)
//            {
//                if (currentChord.Fingers[i] != "x")
//                {
//                    string cordaNome = i == 0 ? "6ª (E grave)" :
//                                      i == 1 ? "5ª (A)" :
//                                      i == 2 ? "4ª (D)" :
//                                      i == 3 ? "3ª (G)" :
//                                      i == 4 ? "2ª (B)" : "1ª (E agudo)";
//                    chordInfoLabel.Text += $"{cordaNome}: {currentChord.Fingers[i]}\n";
//                }
//            }

//            if (isRandomMode)
//            {
//                chordCounterLabel.Text = $"Acorde Aleatório";
//            }
//            else
//            {
//                chordCounterLabel.Text = $"Acorde {playedChords.Count} de {chords.Count}";
//            }

//            // Forçar redesenho do diagrama
//            chordDiagramPanel.Invalidate();
//        }

//        private void ChordDiagramPanel_Paint(object sender, PaintEventArgs e)
//        {
//            Graphics g = e.Graphics;
//            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

//            Chord currentChord;

//            if (isRandomMode)
//            {
//                currentChord = chords[currentChordIndex];
//            }
//            else
//            {
//                currentChord = availableChords[currentChordIndex];
//            }

//            // Desenhar o diagrama do violão
//            DrawChordDiagram(g, currentChord);
//        }

//        private void DrawChordDiagram(Graphics g, Chord chord)
//        {
//            int width = chordDiagramPanel.Width;
//            int height = chordDiagramPanel.Height;

//            // Limpar fundo
//            g.Clear(panelColor);

//            // Título do diagrama
//            Font titleFont = new Font("Segoe UI", 16, FontStyle.Bold);
//            Brush titleBrush = new SolidBrush(textColor);
//            g.DrawString("Diagrama do Acorde", titleFont, titleBrush, width / 2 - 100, 10);

//            // Parâmetros para o desenho do violão
//            int startX = 50;
//            int startY = 60;
//            int fretHeight = 50;
//            int stringSpacing = 40;
//            int fretboardWidth = stringSpacing * 5;
//            int fretboardHeight = fretHeight * 4;

//            // Desenhar braço do violão
//            Pen fretboardPen = new Pen(Color.SaddleBrown, 8);
//            g.DrawRectangle(fretboardPen, startX, startY, fretboardWidth, fretboardHeight);

//            // Preencher braço do violão
//            Brush fretboardBrush = new SolidBrush(Color.SandyBrown);
//            g.FillRectangle(fretboardBrush, startX, startY, fretboardWidth, fretboardHeight);

//            // Desenhar trastes
//            Pen fretPen = new Pen(Color.Black, 2);
//            for (int i = 1; i <= 4; i++)
//            {
//                int y = startY + i * fretHeight;
//                g.DrawLine(fretPen, startX, y, startX + fretboardWidth, y);
//            }

//            // Desenhar cordas
//            Pen stringPen = new Pen(Color.Gray, 2);
//            for (int i = 0; i < 6; i++)
//            {
//                int x = startX + i * stringSpacing;
//                g.DrawLine(stringPen, x, startY, x, startY + fretboardHeight);
//            }

//            // Desenhar marcações dos dedos
//            for (int i = 0; i < chord.Fingers.Length; i++)
//            {
//                int stringIndex = i;
//                string finger = chord.Fingers[i];

//                if (finger == "x")
//                {
//                    // Corda não tocada - desenhar X acima
//                    Font xFont = new Font("Arial", 16, FontStyle.Bold);
//                    Brush xBrush = new SolidBrush(Color.Red);
//                    g.DrawString("X", xFont, xBrush, startX + stringIndex * stringSpacing - 8, startY - 30);
//                }
//                else if (finger != "0")
//                {
//                    // Desenhar círculo para a posição do dedo
//                    int fret = int.Parse(finger);
//                    int centerX = startX + stringIndex * stringSpacing;
//                    int centerY = startY + (fret - 1) * fretHeight + fretHeight / 2;

//                    // Círculo
//                    g.FillEllipse(Brushes.DarkBlue, centerX - 12, centerY - 12, 24, 24);

//                    // Número do dedo
//                    Font fingerFont = new Font("Arial", 10, FontStyle.Bold);
//                    g.DrawString(finger, fingerFont, Brushes.White, centerX - 6, centerY - 10);
//                }
//                else
//                {
//                    // Corda solta - desenhar círculo abaixo
//                    Font oFont = new Font("Arial", 16, FontStyle.Bold);
//                    Brush oBrush = new SolidBrush(Color.Green);
//                    g.DrawString("O", oFont, oBrush, startX + stringIndex * stringSpacing - 8, startY + fretboardHeight + 10);
//                }
//            }

//            // Desenhar legenda das cordas
//            Font legendFont = new Font("Segoe UI", 9);
//            string[] cordaNomes = { "6ª", "5ª", "4ª", "3ª", "2ª", "1ª" };

//            for (int i = 0; i < 6; i++)
//            {
//                int x = startX + i * stringSpacing - 10;
//                g.DrawString(cordaNomes[i], legendFont, Brushes.White, x, startY + fretboardHeight + 30);
//            }

//            // Desenhar nome do acorde abaixo
//            Font chordFont = new Font("Segoe UI", 20, FontStyle.Bold);
//            Brush chordBrush = new SolidBrush(accentColor);
//            g.DrawString(chord.Symbol, chordFont, chordBrush, width / 2 - 20, startY + fretboardHeight + 60);
//        }

//        private void StartCountdown()
//        {
//            countdownValue = 5;
//            countdownLabel.Text = countdownValue.ToString();
//            countdownLabel.ForeColor = Color.LightGreen;
//        }

//        private void PrevButton_Click(object sender, EventArgs e)
//        {
//            // No modo aleatório, pega um acorde anterior do histórico
//            if (playedChords.Count > 1)
//            {
//                // Remove o atual e pega o anterior
//                playedChords.RemoveAt(playedChords.Count - 1);
//                Chord previousChord = playedChords[playedChords.Count - 1];
//                currentChordIndex = chords.IndexOf(previousChord);
//                DisplayCurrentChord();
//                StartCountdown();
//                UpdatePlayedChordsLabel();
//            }
//        }

//        private void NextButton_Click(object sender, EventArgs e)
//        {
//            GetNextRandomChord();
//            DisplayCurrentChord();
//            StartCountdown();
//        }

//        private void PauseButton_Click(object sender, EventArgs e)
//        {
//            isPaused = !isPaused;

//            if (isPaused)
//            {
//                pauseButton.Text = "▶ Continuar";
//                pauseButton.BackColor = Color.FromArgb(76, 175, 80);
//                countdownLabel.Text = "Pausado";
//                countdownLabel.ForeColor = Color.Yellow;
//            }
//            else
//            {
//                pauseButton.Text = "⏸ Pausar";
//                pauseButton.BackColor = Color.FromArgb(180, 180, 180);
//                StartCountdown();
//            }
//        }

//        private void ResetButton_Click(object sender, EventArgs e)
//        {
//            ResetRandomSequence();
//            DisplayCurrentChord();
//            StartCountdown();

//            // Se estiver pausado, continuar
//            if (isPaused)
//            {
//                isPaused = false;
//                pauseButton.Text = "⏸ Pausar";
//                pauseButton.BackColor = Color.FromArgb(180, 180, 180);
//            }
//        }

//        private void RandomButton_Click(object sender, EventArgs e)
//        {
//            // Gera um acorde aleatório único
//            GetRandomSingleChord();
//            DisplayCurrentChord();
//            StartCountdown();
//        }

//        private void SequenceButton_Click(object sender, EventArgs e)
//        {
//            // Cria uma nova sequência aleatória
//            ResetRandomSequence();
//            DisplayCurrentChord();
//            StartCountdown();
//        }

//        private bool isRandomMode = false; // false = sequência sem repetição, true = aleatório puro

//        private void ToggleModeButton_Click(object sender, EventArgs e)
//        {
//            isRandomMode = !isRandomMode;

//            if (isRandomMode)
//            {
//                modeLabel.Text = "Modo: Aleatório Puro";
//                modeLabel.ForeColor = Color.Cyan;
//            }
//            else
//            {
//                modeLabel.Text = "Modo: Sequência Sem Repetição";
//                modeLabel.ForeColor = Color.Gold;
//                ResetRandomSequence();
//            }

//            DisplayCurrentChord();
//            StartCountdown();
//        }

//        private Label playedChordsLabel;

//        [STAThread]
//        static void Main()
//        {
//            Application.EnableVisualStyles();
//            Application.SetCompatibleTextRenderingDefault(false);
//            Application.Run(new MainForm());
//        }
//    }

//    public class Chord
//    {
//        public string Name { get; set; }
//        public string[] Fingers { get; set; }
//        public string Symbol { get; set; }

//        public Chord(string name, string[] fingers, string symbol)
//        {
//            Name = name;
//            Fingers = fingers;
//            Symbol = symbol;
//        }
//    }
//}