namespace TAME_Scan
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            button1 = new Button();
            ResponsesText = new TextBox();
            Result = new TextBox();
            ApiURL = new TextBox();
            apiKey = new TextBox();
            processingIndicator = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(290, 447);
            button1.Name = "button1";
            button1.Size = new Size(201, 74);
            button1.TabIndex = 0;
            button1.Text = "&Evaluate";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // ResponsesText
            // 
            ResponsesText.Location = new Point(12, 70);
            ResponsesText.Multiline = true;
            ResponsesText.Name = "ResponsesText";
            ResponsesText.PlaceholderText = "Responses JSON to evaluate.";
            ResponsesText.ScrollBars = ScrollBars.Both;
            ResponsesText.Size = new Size(318, 352);
            ResponsesText.TabIndex = 1;
            // 
            // Result
            // 
            Result.Location = new Point(358, 70);
            Result.Multiline = true;
            Result.Name = "Result";
            Result.PlaceholderText = "Analysis results";
            Result.ReadOnly = true;
            Result.ScrollBars = ScrollBars.Both;
            Result.Size = new Size(318, 352);
            Result.TabIndex = 2;
            Result.TextChanged += Result_TextChanged;
            // 
            // ApiURL
            // 
            ApiURL.Location = new Point(12, 12);
            ApiURL.Name = "ApiURL";
            ApiURL.PlaceholderText = "Responses Endpoint";
            ApiURL.Size = new Size(661, 23);
            ApiURL.TabIndex = 3;
            // 
            // apiKey
            // 
            apiKey.Location = new Point(12, 41);
            apiKey.Name = "apiKey";
            apiKey.PasswordChar = '*';
            apiKey.PlaceholderText = "API Key";
            apiKey.Size = new Size(661, 23);
            apiKey.TabIndex = 4;
            // 
            // processingIndicator
            // 
            processingIndicator.AutoSize = true;
            processingIndicator.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            processingIndicator.ForeColor = Color.DarkOrange;
            processingIndicator.Location = new Point(12, 481);
            processingIndicator.Name = "processingIndicator";
            processingIndicator.Size = new Size(104, 21);
            processingIndicator.TabIndex = 5;
            processingIndicator.Text = "Evaluating...";
            processingIndicator.Visible = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 533);
            Controls.Add(processingIndicator);
            Controls.Add(apiKey);
            Controls.Add(ApiURL);
            Controls.Add(Result);
            Controls.Add(ResponsesText);
            Controls.Add(button1);
            MinimumSize = new Size(520, 360);
            Name = "Form1";
            Text = "TAME (Tool Authority and Metadata Enforcement) Scan";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private TextBox ResponsesText;
        private TextBox Result;
        private TextBox ApiURL;
        private TextBox apiKey;
        private Label processingIndicator;
    }
}
