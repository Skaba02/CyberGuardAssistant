using System;
using System.Drawing;
using System.Media;
using System.Windows.Forms;
using CyberGuardAssistant.Models;
using CyberGuardAssistant.Services;

namespace CyberGuardAssistant
{
    // MainForm is the graphical window the user sees.
    // It replaces the Part 1 console loop but uses the same ResponseEngine brain.
    public partial class MainForm : Form
    {
        private ResponseEngine _engine;
        private UserProfile    _user;

        public MainForm(string userName)
        {
            InitializeComponent();

            // Create the same objects Part 1 used — just displayed in a GUI now
            _user   = new UserProfile(userName);
            _engine = new ResponseEngine();
            _engine.SetUser(_user);

            // Play the voice greeting WAV on startup (Part 1 requirement)
            PlayVoiceGreeting();

            // Show the ASCII banner and welcome text in the chat box
            ShowWelcome();
        }

        // ----------------------------------------------------------------
        // Voice greeting — plays the WAV file that came with the project
        // ----------------------------------------------------------------
        private void PlayVoiceGreeting()
        {
            try
            {
                // Look for the WAV file next to the executable
                string wavPath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "VoiceGreeting.wav");

                if (File.Exists(wavPath))
                {
                    var player = new SoundPlayer(wavPath);
                    player.Play(); // async — does not freeze the UI
                }
            }
            catch
            {
                // If the file is missing, silently continue — no crash
            }
        }

        // ----------------------------------------------------------------
        // Show the ASCII banner and opening message
        // ----------------------------------------------------------------
        private void ShowWelcome()
        {
            // ASCII art banner (from Part 1 VisualEffects.RenderBanner)
            AppendRaw(
                "╔══════════════════════════════════════════════════════════╗\r\n" +
                "║        CYBERGUARD SECURITY AWARENESS ASSISTANT           ║\r\n" +
                "║              Your Digital Safety Partner                 ║\r\n" +
                "╚══════════════════════════════════════════════════════════╝",
                Color.Cyan);

            AppendRaw("", Color.White); // blank line

            AppendMessage("Bot",
                $"Welcome, {_user.Username}! I am your CyberGuard Assistant.\n\n" +
                "I can help you stay safe online. Ask me about:\n" +
                "  password • phishing • scam • privacy • malware • 2fa • firewall\n\n" +
                "You can also:\n" +
                "  • Tell me your name  →  'My name is Alex'\n" +
                "  • Share an interest  →  'I am interested in privacy'\n" +
                "  • Ask for more tips  →  'Give me another tip'\n\n" +
                "Type 'help' to see all commands.");
        }

        // ----------------------------------------------------------------
        // Send button click
        // ----------------------------------------------------------------
        private void btnSend_Click(object sender, EventArgs e)
        {
            SendMessage();
        }

        // ----------------------------------------------------------------
        // Enter key in the text box
        // ----------------------------------------------------------------
        private void txtInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SendMessage();
            }
        }

        // ----------------------------------------------------------------
        // Core: take user text → get bot reply → display both
        // ----------------------------------------------------------------
        private void SendMessage()
        {
            string userText = txtInput.Text.Trim();
            if (string.IsNullOrEmpty(userText)) return;

            AppendMessage("You", userText);

            // Pass to the same ResponseEngine from Part 1
            string reply = _engine.ProcessUserQuery(userText);
            AppendMessage("Bot", reply);

            txtInput.Clear();
            txtInput.Focus();
        }

        // ----------------------------------------------------------------
        // Clear chat button
        // ----------------------------------------------------------------
        private void btnClear_Click(object sender, EventArgs e)
        {
            rtbChat.Clear();
            ShowWelcome();
        }

        // ----------------------------------------------------------------
        // Append a labelled message with colour coding
        // ----------------------------------------------------------------
        private void AppendMessage(string sender, string message)
        {
            if (rtbChat.TextLength > 0)
                rtbChat.AppendText(Environment.NewLine);

            // Sender label
            rtbChat.SelectionColor = sender == "You" ? Color.DeepSkyBlue : Color.LimeGreen;
            rtbChat.SelectionFont  = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            rtbChat.AppendText(sender + ":  ");

            // Message body
            rtbChat.SelectionColor = Color.WhiteSmoke;
            rtbChat.SelectionFont  = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            rtbChat.AppendText(message + Environment.NewLine);

            rtbChat.ScrollToCaret();
        }

        // Append raw text (used for the ASCII banner)
        private void AppendRaw(string text, Color color)
        {
            rtbChat.SelectionColor = color;
            rtbChat.SelectionFont  = new Font("Consolas", 8f, FontStyle.Bold);
            rtbChat.AppendText(text + Environment.NewLine);
        }
    }
}
