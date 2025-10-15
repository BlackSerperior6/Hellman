using System.Numerics;

namespace Hellman
{
    public partial class MainForm : Form
    {
        private DiffieHellman alice;
        private DiffieHellman bob;
        private BigInteger alicePublicKey;
        private BigInteger bobPublicKey;

        public MainForm()
        {
            InitializeComponent();
            InitializeEventHandlers();
            GenerateKeys();
        }

        private void InitializeEventHandlers()
        {
            this.generateKeysBtn.Click += GenerateKeys_Click;
            this.browseInputBtn.Click += BrowseInputFile_Click;
            this.browseOutputBtn.Click += BrowseOutputFile_Click;
            this.encryptBtn.Click += EncryptFile_Click;
            this.decryptBtn.Click += DecryptFile_Click;
        }

        private void GenerateKeys()
        {
            try
            {
                alice = new DiffieHellman(256);
                bob = new DiffieHellman(256);

                alicePublicKey = alice.PublicKey;
                bobPublicKey = bob.PublicKey;

                alice.CalculateSharedSecret(bobPublicKey);
                bob.CalculateSharedSecret(alicePublicKey);

                UpdateKeyDisplay();
                Log("Ключи успешно сгенерированы и общий секрет вычислен");
            }
            catch (Exception ex)
            {
                Log($"Ошибка при генерации ключей: {ex.Message}");
                MessageBox.Show($"Ошибка при генерации ключей: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateKeyDisplay()
        {
            if (alice != null)
            {
                primeTextBox.Text = alice.Prime.ToString();
                generatorTextBox.Text = alice.Generator.ToString();

                try
                {
                    byte[] secretBytes = alice.GetSharedSecretBytes();
                    sharedSecretTextBox.Text = BitConverter.ToString(secretBytes).Replace("-", "");
                }
                catch (Exception ex)
                {
                    sharedSecretTextBox.Text = "Ошибка вычисления общего секрета";
                    Log($"Ошибка при вычислении общего секрета: {ex.Message}");
                }
            }
        }

        private void Log(string message)
        {
            logTextBox.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}\r\n");
            logTextBox.ScrollToCaret();
        }

        private void GenerateKeys_Click(object sender, EventArgs e) => GenerateKeys();

        private void BrowseInputFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Все файлы (*.*)|*.*";
                openFileDialog.Title = "Выберите файл для шифрования/дешифрования";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    inputFileTextBox.Text = openFileDialog.FileName;

                    // Автоматически предлагаем имя для выходного файла
                    if (string.IsNullOrEmpty(outputFileTextBox.Text))
                    {
                        string inputFile = openFileDialog.FileName;
                        string extension = Path.GetExtension(inputFile);
                        string directory = Path.GetDirectoryName(inputFile);
                        string fileName = Path.GetFileNameWithoutExtension(inputFile);

                        outputFileTextBox.Text = Path.Combine(directory,
                            $"{fileName}_processed{extension}");
                    }
                }
            }
        }

        private void BrowseOutputFile_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Все файлы (*.*)|*.*";
                saveFileDialog.Title = "Укажите выходной файл";

                // Предлагаем начальное имя файла на основе входного
                if (!string.IsNullOrEmpty(inputFileTextBox.Text))
                {
                    string inputFile = inputFileTextBox.Text;
                    string extension = Path.GetExtension(inputFile);
                    string fileName = Path.GetFileNameWithoutExtension(inputFile);
                    saveFileDialog.FileName = $"{fileName}_processed{extension}";
                }

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    outputFileTextBox.Text = saveFileDialog.FileName;
                }
            }
        }

        private void EncryptFile_Click(object sender, EventArgs e) => ProcessFile(true);

        private void DecryptFile_Click(object sender, EventArgs e) => ProcessFile(false);

        private void ProcessFile(bool encrypt)
        {
            try
            {
                string inputFile = inputFileTextBox.Text;
                string outputFile = outputFileTextBox.Text;

                if (string.IsNullOrEmpty(inputFile) || !File.Exists(inputFile))
                {
                    MessageBox.Show("Выберите существующий файл для обработки", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (string.IsNullOrEmpty(outputFile))
                {
                    MessageBox.Show("Укажите выходной файл", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (alice == null || alice.SharedSecret == 0)
                {
                    MessageBox.Show("Сначала сгенерируйте ключи", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (Path.GetFullPath(inputFile).Equals(Path.GetFullPath(outputFile),
                    StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Входной и выходной файл не могут быть одинаковыми", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                byte[] key = alice.GetSharedSecretBytes();

                if (encrypt)
                {
                    FileEncryptor.EncryptFile(inputFile, outputFile, key);
                    Log($"Файл успешно зашифрован: {inputFile} -> {outputFile}");
                    MessageBox.Show("Файл успешно зашифрован", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    FileEncryptor.DecryptFile(inputFile, outputFile, key);
                    Log($"Файл успешно расшифрован: {inputFile} -> {outputFile}");
                    MessageBox.Show("Файл успешно расшифрован", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                string operation = encrypt ? "шифровании" : "дешифровании";
                Log($"Ошибка при {operation}: {ex.Message}");
                MessageBox.Show($"Ошибка при {operation}: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
