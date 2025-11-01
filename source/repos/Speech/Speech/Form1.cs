using System;
using System.Windows.Forms;
using System.Speech.Recognition;

namespace SpeechToTextApp
{
    public partial class Form1 : Form
    {
        private SpeechRecognitionEngine recognizer;
        private bool isListening = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            InitializeSpeechRecognition();
        }

        private void InitializeSpeechRecognition()
        {
            try
            {
                // EN BASİT YOL - Culture belirtmeden
                recognizer = new SpeechRecognitionEngine();

                // SADECE 3 komutla başla - İNGİLİZCE
                Choices choices = new Choices();
                choices.Add(new string[] { "hello", "test", "hi" });

                GrammarBuilder grammarBuilder = new GrammarBuilder();
                grammarBuilder.Append(choices);

                // BU SATIRI EKLE - İngilizce Culture belirt
                grammarBuilder.Culture = new System.Globalization.CultureInfo("en-US");

                Grammar grammar = new Grammar(grammarBuilder);
                recognizer.LoadGrammar(grammar);

                // Sadece 1 event
                recognizer.SpeechRecognized += Recognizer_SpeechRecognized;

                AddToOutput("✅ System ready! Click 'Start' button.");
            }
            catch (Exception ex)
            {
                AddToOutput($"❌ Error: {ex.Message}");
            }
        }

        private void Recognizer_SpeechRecognized(object sender, SpeechRecognizedEventArgs e)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action<string>(AddToOutput), $"✅ {e.Result.Text}");
                return;
            }

            AddToOutput($"✅ {e.Result.Text}");
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                recognizer.SetInputToDefaultAudioDevice();
                recognizer.RecognizeAsync(RecognizeMode.Multiple);
                isListening = true;
                UpdateUI();
                AddToOutput("🎤 Listening started... Say 'hello', 'test', or 'hi'!");
            }
            catch (Exception ex)
            {
                AddToOutput($"❌ Error: {ex.Message}");
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            try
            {
                recognizer.RecognizeAsyncStop();
                isListening = false;
                UpdateUI();
                AddToOutput("⏹️ Listening stopped.");
            }
            catch (Exception ex)
            {
                AddToOutput($"❌ Error: {ex.Message}");
            }
        }

        private void AddToOutput(string text)
        {
            txtOutput.AppendText(text + Environment.NewLine);
            txtOutput.ScrollToCaret();
        }

        private void UpdateUI()
        {
            btnStart.Enabled = !isListening;
            btnStop.Enabled = isListening;
            lblStatus.Text = isListening ? "Status: Listening... 🔴" : "Status: Ready 🟢";
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (recognizer != null)
            {
                recognizer.RecognizeAsyncStop();
                recognizer.Dispose();
            }
        }
    }
}