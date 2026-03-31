namespace Video_Scrubber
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
            splitMain = new SplitContainer();
            tableLeft = new TableLayoutPanel();
            lblVideo = new Label();
            panelVideoPath = new Panel();
            txtVideoPath = new TextBox();
            btnBrowseVideo = new Button();
            lblCsv = new Label();
            txtCsvPath = new TextBox();
            panelSettings = new TableLayoutPanel();
            lblFrameStep = new Label();
            nudFrameStep = new NumericUpDown();
            lblConfidence = new Label();
            nudConfidence = new NumericUpDown();
            lblIou = new Label();
            nudIou = new NumericUpDown();
            lblWorkers = new Label();
            nudWorkers = new NumericUpDown();
            lblPrompts = new Label();
            txtPrompts = new TextBox();
            panelButtons = new FlowLayoutPanel();
            btnProcessVideo = new Button();
            btnStop = new Button();
            lblStatusCaption = new Label();
            lblStatus = new Label();
            progressBar = new ProgressBar();
            panelProgress = new Panel();
            lblProgress = new Label();
            lblCounters = new Label();
            lblLog = new Label();
            rtbLog = new RichTextBox();
            pictureBoxPreview = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            tableLeft.SuspendLayout();
            panelVideoPath.SuspendLayout();
            panelSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudFrameStep).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudConfidence).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudIou).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudWorkers).BeginInit();
            panelButtons.SuspendLayout();
            panelProgress.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxPreview).BeginInit();
            SuspendLayout();
            // 
            // splitMain
            // 
            splitMain.Dock = DockStyle.Fill;
            splitMain.FixedPanel = FixedPanel.Panel1;
            splitMain.Location = new Point(0, 0);
            splitMain.Name = "splitMain";
            // 
            // splitMain.Panel1
            // 
            splitMain.Panel1.Controls.Add(tableLeft);
            // 
            // splitMain.Panel2
            // 
            splitMain.Panel2.Controls.Add(pictureBoxPreview);
            splitMain.Size = new Size(1400, 820);
            splitMain.SplitterDistance = 480;
            splitMain.TabIndex = 0;
            // 
            // tableLeft
            // 
            tableLeft.ColumnCount = 1;
            tableLeft.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLeft.Controls.Add(lblVideo, 0, 0);
            tableLeft.Controls.Add(panelVideoPath, 0, 1);
            tableLeft.Controls.Add(lblCsv, 0, 2);
            tableLeft.Controls.Add(txtCsvPath, 0, 3);
            tableLeft.Controls.Add(panelSettings, 0, 4);
            tableLeft.Controls.Add(lblPrompts, 0, 5);
            tableLeft.Controls.Add(txtPrompts, 0, 6);
            tableLeft.Controls.Add(panelButtons, 0, 7);
            tableLeft.Controls.Add(lblStatusCaption, 0, 8);
            tableLeft.Controls.Add(lblStatus, 0, 9);
            tableLeft.Controls.Add(progressBar, 0, 10);
            tableLeft.Controls.Add(panelProgress, 0, 11);
            tableLeft.Controls.Add(lblLog, 0, 12);
            tableLeft.Controls.Add(rtbLog, 0, 13);
            tableLeft.Dock = DockStyle.Fill;
            tableLeft.Location = new Point(0, 0);
            tableLeft.Name = "tableLeft";
            tableLeft.Padding = new Padding(12);
            tableLeft.RowCount = 14;
            tableLeft.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tableLeft.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tableLeft.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tableLeft.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tableLeft.RowStyles.Add(new RowStyle(SizeType.Absolute, 130F));
            tableLeft.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tableLeft.RowStyles.Add(new RowStyle(SizeType.Absolute, 150F));
            tableLeft.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tableLeft.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tableLeft.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLeft.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tableLeft.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tableLeft.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tableLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLeft.Size = new Size(480, 820);
            tableLeft.TabIndex = 0;
            // 
            // lblVideo
            // 
            lblVideo.AutoSize = true;
            lblVideo.Dock = DockStyle.Fill;
            lblVideo.Location = new Point(15, 12);
            lblVideo.Name = "lblVideo";
            lblVideo.Size = new Size(450, 24);
            lblVideo.TabIndex = 0;
            lblVideo.Text = "Video File";
            lblVideo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelVideoPath
            // 
            panelVideoPath.Controls.Add(txtVideoPath);
            panelVideoPath.Controls.Add(btnBrowseVideo);
            panelVideoPath.Dock = DockStyle.Fill;
            panelVideoPath.Location = new Point(15, 39);
            panelVideoPath.Name = "panelVideoPath";
            panelVideoPath.Size = new Size(450, 32);
            panelVideoPath.TabIndex = 1;
            // 
            // txtVideoPath
            // 
            txtVideoPath.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtVideoPath.Location = new Point(0, 4);
            txtVideoPath.Name = "txtVideoPath";
            txtVideoPath.Size = new Size(352, 23);
            txtVideoPath.TabIndex = 0;
            // 
            // btnBrowseVideo
            // 
            btnBrowseVideo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBrowseVideo.Location = new Point(358, 3);
            btnBrowseVideo.Name = "btnBrowseVideo";
            btnBrowseVideo.Size = new Size(92, 25);
            btnBrowseVideo.TabIndex = 1;
            btnBrowseVideo.Text = "Browse...";
            btnBrowseVideo.UseVisualStyleBackColor = true;
            btnBrowseVideo.Click += btnBrowseVideo_Click;
            // 
            // lblCsv
            // 
            lblCsv.AutoSize = true;
            lblCsv.Dock = DockStyle.Fill;
            lblCsv.Location = new Point(15, 74);
            lblCsv.Name = "lblCsv";
            lblCsv.Size = new Size(450, 24);
            lblCsv.TabIndex = 2;
            lblCsv.Text = "CSV Output";
            lblCsv.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtCsvPath
            // 
            txtCsvPath.Dock = DockStyle.Fill;
            txtCsvPath.Location = new Point(15, 101);
            txtCsvPath.Name = "txtCsvPath";
            txtCsvPath.ReadOnly = true;
            txtCsvPath.Size = new Size(450, 23);
            txtCsvPath.TabIndex = 3;
            // 
            // panelSettings
            // 
            panelSettings.ColumnCount = 4;
            panelSettings.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            panelSettings.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            panelSettings.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            panelSettings.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            panelSettings.Controls.Add(lblFrameStep, 0, 0);
            panelSettings.Controls.Add(nudFrameStep, 1, 0);
            panelSettings.Controls.Add(lblConfidence, 2, 0);
            panelSettings.Controls.Add(nudConfidence, 3, 0);
            panelSettings.Controls.Add(lblIou, 0, 1);
            panelSettings.Controls.Add(nudIou, 1, 1);
            panelSettings.Controls.Add(lblWorkers, 2, 1);
            panelSettings.Controls.Add(nudWorkers, 3, 1);
            panelSettings.Dock = DockStyle.Fill;
            panelSettings.Location = new Point(15, 133);
            panelSettings.Name = "panelSettings";
            panelSettings.RowCount = 2;
            panelSettings.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            panelSettings.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            panelSettings.Size = new Size(450, 124);
            panelSettings.TabIndex = 4;
            // 
            // lblFrameStep
            // 
            lblFrameStep.AutoSize = true;
            lblFrameStep.Dock = DockStyle.Fill;
            lblFrameStep.Location = new Point(3, 0);
            lblFrameStep.Name = "lblFrameStep";
            lblFrameStep.Size = new Size(151, 62);
            lblFrameStep.TabIndex = 0;
            lblFrameStep.Text = "Process Every X Frame";
            lblFrameStep.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // nudFrameStep
            // 
            nudFrameStep.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            nudFrameStep.Location = new Point(160, 19);
            nudFrameStep.Name = "nudFrameStep";
            nudFrameStep.Size = new Size(61, 23);
            nudFrameStep.TabIndex = 1;
            // 
            // lblConfidence
            // 
            lblConfidence.AutoSize = true;
            lblConfidence.Dock = DockStyle.Fill;
            lblConfidence.Location = new Point(227, 0);
            lblConfidence.Name = "lblConfidence";
            lblConfidence.Size = new Size(151, 62);
            lblConfidence.TabIndex = 2;
            lblConfidence.Text = "Confidence";
            lblConfidence.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // nudConfidence
            // 
            nudConfidence.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            nudConfidence.Location = new Point(384, 19);
            nudConfidence.Name = "nudConfidence";
            nudConfidence.Size = new Size(63, 23);
            nudConfidence.TabIndex = 3;
            // 
            // lblIou
            // 
            lblIou.AutoSize = true;
            lblIou.Dock = DockStyle.Fill;
            lblIou.Location = new Point(3, 62);
            lblIou.Name = "lblIou";
            lblIou.Size = new Size(151, 62);
            lblIou.TabIndex = 4;
            lblIou.Text = "IoU";
            lblIou.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // nudIou
            // 
            nudIou.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            nudIou.Location = new Point(160, 81);
            nudIou.Name = "nudIou";
            nudIou.Size = new Size(61, 23);
            nudIou.TabIndex = 5;
            // 
            // lblWorkers
            // 
            lblWorkers.AutoSize = true;
            lblWorkers.Dock = DockStyle.Fill;
            lblWorkers.Location = new Point(227, 62);
            lblWorkers.Name = "lblWorkers";
            lblWorkers.Size = new Size(151, 62);
            lblWorkers.TabIndex = 6;
            lblWorkers.Text = "Parallel Workers";
            lblWorkers.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // nudWorkers
            // 
            nudWorkers.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            nudWorkers.Location = new Point(384, 81);
            nudWorkers.Name = "nudWorkers";
            nudWorkers.Size = new Size(63, 23);
            nudWorkers.TabIndex = 7;
            // 
            // lblPrompts
            // 
            lblPrompts.AutoSize = true;
            lblPrompts.Dock = DockStyle.Fill;
            lblPrompts.Location = new Point(15, 260);
            lblPrompts.Name = "lblPrompts";
            lblPrompts.Size = new Size(450, 24);
            lblPrompts.TabIndex = 5;
            lblPrompts.Text = "Prompts";
            lblPrompts.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtPrompts
            // 
            txtPrompts.Dock = DockStyle.Fill;
            txtPrompts.Location = new Point(15, 287);
            txtPrompts.Multiline = true;
            txtPrompts.Name = "txtPrompts";
            txtPrompts.ScrollBars = ScrollBars.Vertical;
            txtPrompts.Size = new Size(450, 144);
            txtPrompts.TabIndex = 6;
            // 
            // panelButtons
            // 
            panelButtons.Controls.Add(btnProcessVideo);
            panelButtons.Controls.Add(btnStop);
            panelButtons.Dock = DockStyle.Fill;
            panelButtons.Location = new Point(15, 437);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(450, 36);
            panelButtons.TabIndex = 7;
            // 
            // btnProcessVideo
            // 
            btnProcessVideo.Location = new Point(3, 3);
            btnProcessVideo.Name = "btnProcessVideo";
            btnProcessVideo.Size = new Size(120, 30);
            btnProcessVideo.TabIndex = 0;
            btnProcessVideo.Text = "Process Video";
            btnProcessVideo.UseVisualStyleBackColor = true;
            btnProcessVideo.Click += btnProcessVideo_Click;
            // 
            // btnStop
            // 
            btnStop.Location = new Point(129, 3);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(120, 30);
            btnStop.TabIndex = 1;
            btnStop.Text = "Stop";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += btnStop_Click;
            // 
            // lblStatusCaption
            // 
            lblStatusCaption.AutoSize = true;
            lblStatusCaption.Dock = DockStyle.Fill;
            lblStatusCaption.Location = new Point(15, 476);
            lblStatusCaption.Name = "lblStatusCaption";
            lblStatusCaption.Size = new Size(450, 24);
            lblStatusCaption.TabIndex = 8;
            lblStatusCaption.Text = "Status";
            lblStatusCaption.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Dock = DockStyle.Fill;
            lblStatus.Location = new Point(15, 500);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(450, 30);
            lblStatus.TabIndex = 9;
            lblStatus.Text = "Ready.";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // progressBar
            // 
            progressBar.Dock = DockStyle.Fill;
            progressBar.Location = new Point(15, 533);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(450, 22);
            progressBar.TabIndex = 10;
            // 
            // panelProgress
            // 
            panelProgress.Controls.Add(lblProgress);
            panelProgress.Controls.Add(lblCounters);
            panelProgress.Dock = DockStyle.Fill;
            panelProgress.Location = new Point(15, 561);
            panelProgress.Name = "panelProgress";
            panelProgress.Size = new Size(450, 28);
            panelProgress.TabIndex = 11;
            // 
            // lblProgress
            // 
            lblProgress.AutoSize = true;
            lblProgress.Location = new Point(0, 6);
            lblProgress.Name = "lblProgress";
            lblProgress.Size = new Size(23, 15);
            lblProgress.TabIndex = 0;
            lblProgress.Text = "0%";
            // 
            // lblCounters
            // 
            lblCounters.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblCounters.Location = new Point(48, 6);
            lblCounters.Name = "lblCounters";
            lblCounters.Size = new Size(402, 15);
            lblCounters.TabIndex = 1;
            lblCounters.Text = "0 sampled frames | Rows: 0 | Elapsed: 00:00:00";
            // 
            // lblLog
            // 
            lblLog.AutoSize = true;
            lblLog.Dock = DockStyle.Fill;
            lblLog.Location = new Point(15, 592);
            lblLog.Name = "lblLog";
            lblLog.Size = new Size(450, 24);
            lblLog.TabIndex = 12;
            lblLog.Text = "Log";
            lblLog.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // rtbLog
            // 
            rtbLog.Dock = DockStyle.Fill;
            rtbLog.Location = new Point(15, 619);
            rtbLog.Name = "rtbLog";
            rtbLog.ReadOnly = true;
            rtbLog.Size = new Size(450, 186);
            rtbLog.TabIndex = 13;
            rtbLog.Text = "";
            // 
            // pictureBoxPreview
            // 
            pictureBoxPreview.Dock = DockStyle.Fill;
            pictureBoxPreview.Location = new Point(0, 0);
            pictureBoxPreview.Name = "pictureBoxPreview";
            pictureBoxPreview.Size = new Size(916, 820);
            pictureBoxPreview.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxPreview.TabIndex = 0;
            pictureBoxPreview.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1400, 820);
            Controls.Add(splitMain);
            MinimumSize = new Size(1200, 700);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QA Video Auto Label Software";
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            tableLeft.ResumeLayout(false);
            tableLeft.PerformLayout();
            panelVideoPath.ResumeLayout(false);
            panelVideoPath.PerformLayout();
            panelSettings.ResumeLayout(false);
            panelSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudFrameStep).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudConfidence).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudIou).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudWorkers).EndInit();
            panelButtons.ResumeLayout(false);
            panelProgress.ResumeLayout(false);
            panelProgress.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxPreview).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitMain;
        private TableLayoutPanel tableLeft;
        private Label lblVideo;
        private Panel panelVideoPath;
        private TextBox txtVideoPath;
        private Button btnBrowseVideo;
        private Label lblCsv;
        private TextBox txtCsvPath;
        private TableLayoutPanel panelSettings;
        private Label lblFrameStep;
        private NumericUpDown nudFrameStep;
        private Label lblConfidence;
        private NumericUpDown nudConfidence;
        private Label lblIou;
        private NumericUpDown nudIou;
        private Label lblWorkers;
        private NumericUpDown nudWorkers;
        private Label lblPrompts;
        private TextBox txtPrompts;
        private FlowLayoutPanel panelButtons;
        private Button btnProcessVideo;
        private Button btnStop;
        private Label lblStatusCaption;
        private Label lblStatus;
        private ProgressBar progressBar;
        private Panel panelProgress;
        private Label lblProgress;
        private Label lblCounters;
        private Label lblLog;
        private RichTextBox rtbLog;
        private PictureBox pictureBoxPreview;
    }
}