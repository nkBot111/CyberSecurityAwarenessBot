using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using CyberSecurityAwarenessBotGUI.Services;
using CyberSecurityAwarenessBotGUI.Models;
using System.Collections.Generic;

namespace CyberSecurityAwarenessBotGUI
{
    public partial class MainForm : Form
    {

        private readonly ChatBotService _chatBotService;
        private readonly AudioService _audioService;
        private readonly TaskService _taskService;
        private readonly QuizService _quizService;
        private readonly ActivityLogger _logger;
        private readonly NLPProcessor _nlpProcessor;
        private readonly SentimentAnalyzer _sentimentAnalyzer;

        private ListBox lstTasks;

        private UserProfile _user;
        private Button btnAddTask;
        private Button btnComplete;
        private Button btnDelete;
        private Button btnQuiz;
        private Button btnActivity;

        private List<QuizQuestion> quizQuestions;
        private int quizIndex;
        private int quizScore;
        private Label lblTitle;
        private TextBox txtAsciiArt;
        private RichTextBox rtbChat;
        private TextBox txtUserInput;
        private Button btnSend;

        public MainForm()
        {
            InitializeComponent();

            _chatBotService = new ChatBotService();
            _audioService = new AudioService();

            _taskService = new TaskService();
            _quizService = new QuizService();
            _logger = new ActivityLogger();
            _nlpProcessor = new NLPProcessor();
            _sentimentAnalyzer = new SentimentAnalyzer();

            _user = new UserProfile();

            BuildInterface();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadAsciiArt();
            _audioService.PlayGreeting();

            AddBotMessage("Hello! Welcome to the Cybersecurity Awareness Bot. I am here to help you stay safe online.");
            AddBotMessage("You can ask me about passwords, phishing, scams, privacy, malware, or safe browsing.");
        }

        private void BuildInterface()
        {
            this.Text = "Cybersecurity Awareness Bot";
            this.Size = new Size(950, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(18, 24, 38);

            lblTitle = new Label();
            lblTitle.Text = "Cybersecurity Awareness Assistant";
            lblTitle.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.AutoSize = false;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Location = new Point(20, 15);
            lblTitle.Size = new Size(890, 50);
            this.Controls.Add(lblTitle);

            txtAsciiArt = new TextBox();
            txtAsciiArt.Multiline = true;
            txtAsciiArt.ReadOnly = true;
            txtAsciiArt.ScrollBars = ScrollBars.None;
            txtAsciiArt.Font = new Font("Consolas", 9, FontStyle.Regular);
            txtAsciiArt.BackColor = Color.FromArgb(28, 37, 58);
            txtAsciiArt.ForeColor = Color.FromArgb(0, 230, 180);
            txtAsciiArt.BorderStyle = BorderStyle.FixedSingle;
            txtAsciiArt.Location = new Point(20, 75);
            txtAsciiArt.Size = new Size(890, 120);
            this.Controls.Add(txtAsciiArt);

            rtbChat = new RichTextBox();
            rtbChat.ReadOnly = true;
            rtbChat.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            rtbChat.BackColor = Color.FromArgb(245, 247, 250);
            rtbChat.ForeColor = Color.Black;
            rtbChat.BorderStyle = BorderStyle.None;
            rtbChat.Location = new Point(20, 210);
            rtbChat.Size = new Size(660, 320);
            this.Controls.Add(rtbChat);
            lstTasks = new ListBox();
            lstTasks.Location = new Point(700, 210);
            lstTasks.Size = new Size(210, 250);
            lstTasks.Font = new Font("Segoe UI", 10);
            this.Controls.Add(lstTasks);
            txtUserInput = new TextBox();
            txtUserInput.Font = new Font("Segoe UI", 12, FontStyle.Regular);
            txtUserInput.Location = new Point(20, 550);
            txtUserInput.Size = new Size(730, 35);
            txtUserInput.KeyDown += txtUserInput_KeyDown;
            this.Controls.Add(txtUserInput);

            btnSend = new Button();
            btnSend.Text = "Send";
            btnSend.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnSend.BackColor = Color.FromArgb(0, 120, 215);
            btnSend.ForeColor = Color.White;
            btnSend.FlatStyle = FlatStyle.Flat;
            btnSend.Location = new Point(770, 548);
            btnSend.Size = new Size(140, 38);
            btnSend.Click += btnSend_Click;
            this.Controls.Add(btnSend);

            this.Load += MainForm_Load;
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            SendUserMessage();
        }

        private void txtUserInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SendUserMessage();
                e.SuppressKeyPress = true;
            }
        }

        private void SendUserMessage()
        {
            string userInput = txtUserInput.Text.Trim();

            if (string.IsNullOrWhiteSpace(userInput))
            {
                AddBotMessage("Please type something before sending.");
                return;
            }

            AddUserMessage(userInput);

            string botResponse = _chatBotService.GetBotResponse(userInput);
            AddBotMessage(botResponse);

            txtUserInput.Clear();
            txtUserInput.Focus();
        }

        private void AddUserMessage(string message)
        {
            rtbChat.SelectionColor = Color.FromArgb(0, 90, 180);
            rtbChat.AppendText("You: " + message + Environment.NewLine + Environment.NewLine);
            rtbChat.ScrollToCaret();
        }

        private void AddBotMessage(string message)
        {
            rtbChat.SelectionColor = Color.FromArgb(0, 120, 80);
            rtbChat.AppendText("Bot: " + message + Environment.NewLine + Environment.NewLine);
            rtbChat.ScrollToCaret();
        }

        private void LoadAsciiArt()
        {
            string path = Path.Combine(Application.StartupPath, "Assets", "ascii.txt");

            if (File.Exists(path))
            {
                txtAsciiArt.Text = File.ReadAllText(path);
            }
            else
            {
                txtAsciiArt.Text = "Cybersecurity Awareness Assistant\nStay Safe. Think Before You Click.";
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }
    }
}