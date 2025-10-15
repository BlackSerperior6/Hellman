namespace Hellman
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private GroupBox keyGroup;
        private Button generateKeysBtn;
        private Label primeLabel;
        private TextBox primeTextBox;
        private Label generatorLabel;
        private TextBox generatorTextBox;
        private Label sharedSecretLabel;
        private TextBox sharedSecretTextBox;
        private GroupBox fileGroup;
        private Label inputFileLabel;
        private TextBox inputFileTextBox;
        private Button browseInputBtn;
        private Label outputFileLabel;
        private TextBox outputFileTextBox;
        private Button browseOutputBtn;
        private Button encryptBtn;
        private Button decryptBtn;
        private TextBox logTextBox;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.keyGroup = new GroupBox();
            this.generateKeysBtn = new Button();
            this.primeLabel = new Label();
            this.primeTextBox = new TextBox();
            this.generatorLabel = new Label();
            this.generatorTextBox = new TextBox();
            this.sharedSecretLabel = new Label();
            this.sharedSecretTextBox = new TextBox();
            this.fileGroup = new GroupBox();
            this.inputFileLabel = new Label();
            this.inputFileTextBox = new TextBox();
            this.browseInputBtn = new Button();
            this.outputFileLabel = new Label();
            this.outputFileTextBox = new TextBox();
            this.browseOutputBtn = new Button();
            this.encryptBtn = new Button();
            this.decryptBtn = new Button();
            this.logTextBox = new TextBox();

            // MainForm
            this.SuspendLayout();
            this.AutoScaleDimensions = new SizeF(8F, 16F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(600, 500);
            this.Text = "Шифрование файлов - Диффи-Хеллман";
            this.StartPosition = FormStartPosition.CenterScreen;

            // keyGroup
            this.keyGroup.Location = new Point(10, 10);
            this.keyGroup.Size = new Size(560, 150);
            this.keyGroup.Text = "Генерация ключей Диффи-Хеллмана";
            this.keyGroup.Controls.Add(this.generateKeysBtn);
            this.keyGroup.Controls.Add(this.primeLabel);
            this.keyGroup.Controls.Add(this.primeTextBox);
            this.keyGroup.Controls.Add(this.generatorLabel);
            this.keyGroup.Controls.Add(this.generatorTextBox);
            this.keyGroup.Controls.Add(this.sharedSecretLabel);
            this.keyGroup.Controls.Add(this.sharedSecretTextBox);

            // generateKeysBtn
            this.generateKeysBtn.Location = new Point(10, 20);
            this.generateKeysBtn.Size = new Size(200, 30);
            this.generateKeysBtn.Text = "Сгенерировать новые ключи";
            this.generateKeysBtn.UseVisualStyleBackColor = true;

            // primeLabel
            this.primeLabel.Location = new Point(10, 60);
            this.primeLabel.Size = new Size(120, 20);
            this.primeLabel.Text = "Простое число (p):";
            this.primeLabel.TextAlign = ContentAlignment.MiddleLeft;

            // primeTextBox
            this.primeTextBox.Location = new Point(130, 60);
            this.primeTextBox.Size = new Size(400, 22);
            this.primeTextBox.ReadOnly = true;

            // generatorLabel
            this.generatorLabel.Location = new Point(10, 85);
            this.generatorLabel.Size = new Size(120, 20);
            this.generatorLabel.Text = "Генератор (g):";
            this.generatorLabel.TextAlign = ContentAlignment.MiddleLeft;

            // generatorTextBox
            this.generatorTextBox.Location = new Point(130, 85);
            this.generatorTextBox.Size = new Size(400, 22);
            this.generatorTextBox.ReadOnly = true;

            // sharedSecretLabel
            this.sharedSecretLabel.Location = new Point(10, 110);
            this.sharedSecretLabel.Size = new Size(120, 20);
            this.sharedSecretLabel.Text = "Общий секрет:";
            this.sharedSecretLabel.TextAlign = ContentAlignment.MiddleLeft;

            // sharedSecretTextBox
            this.sharedSecretTextBox.Location = new Point(130, 110);
            this.sharedSecretTextBox.Size = new Size(400, 22);
            this.sharedSecretTextBox.ReadOnly = true;

            // fileGroup
            this.fileGroup.Location = new Point(10, 170);
            this.fileGroup.Size = new Size(560, 280);
            this.fileGroup.Text = "Шифрование/Дешифрование файлов";
            this.fileGroup.Controls.Add(this.inputFileLabel);
            this.fileGroup.Controls.Add(this.inputFileTextBox);
            this.fileGroup.Controls.Add(this.browseInputBtn);
            this.fileGroup.Controls.Add(this.outputFileLabel);
            this.fileGroup.Controls.Add(this.outputFileTextBox);
            this.fileGroup.Controls.Add(this.browseOutputBtn);
            this.fileGroup.Controls.Add(this.encryptBtn);
            this.fileGroup.Controls.Add(this.decryptBtn);
            this.fileGroup.Controls.Add(this.logTextBox);

            // inputFileLabel
            this.inputFileLabel.Location = new Point(10, 25);
            this.inputFileLabel.Size = new Size(100, 20);
            this.inputFileLabel.Text = "Исходный файл:";
            this.inputFileLabel.TextAlign = ContentAlignment.MiddleLeft;

            // inputFileTextBox
            this.inputFileTextBox.Location = new Point(120, 25);
            this.inputFileTextBox.Size = new Size(350, 22);

            // browseInputBtn
            this.browseInputBtn.Location = new Point(480, 25);
            this.browseInputBtn.Size = new Size(60, 23);
            this.browseInputBtn.Text = "Обзор";
            this.browseInputBtn.UseVisualStyleBackColor = true;

            // outputFileLabel
            this.outputFileLabel.Location = new Point(10, 50);
            this.outputFileLabel.Size = new Size(100, 20);
            this.outputFileLabel.Text = "Выходной файл:";
            this.outputFileLabel.TextAlign = ContentAlignment.MiddleLeft;

            // outputFileTextBox
            this.outputFileTextBox.Location = new Point(120, 50);
            this.outputFileTextBox.Size = new Size(350, 22);

            // browseOutputBtn
            this.browseOutputBtn.Location = new Point(480, 50);
            this.browseOutputBtn.Size = new Size(60, 23);
            this.browseOutputBtn.Text = "Обзор";
            this.browseOutputBtn.UseVisualStyleBackColor = true;

            // encryptBtn
            this.encryptBtn.Location = new Point(120, 80);
            this.encryptBtn.Size = new Size(150, 30);
            this.encryptBtn.Text = "Зашифровать файл";
            this.encryptBtn.UseVisualStyleBackColor = true;

            // decryptBtn
            this.decryptBtn.Location = new Point(280, 80);
            this.decryptBtn.Size = new Size(150, 30);
            this.decryptBtn.Text = "Расшифровать файл";
            this.decryptBtn.UseVisualStyleBackColor = true;

            // logTextBox
            this.logTextBox.Location = new Point(10, 120);
            this.logTextBox.Multiline = true;
            this.logTextBox.Size = new Size(530, 140);
            this.logTextBox.ScrollBars = ScrollBars.Vertical;
            this.logTextBox.ReadOnly = true;

            this.Controls.Add(this.keyGroup);
            this.Controls.Add(this.fileGroup);
            this.ResumeLayout(false);
        }
    }
}
