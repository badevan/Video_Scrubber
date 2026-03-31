using OpenCvSharp;
using OpenCvSharp.Extensions;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Video_Scrubber
{
    public partial class Form1 : Form
    {
        private const string PythonExe = "python";
        private const string PythonHelperFileName = "yolo_helper.py";
        private const string ScriptsFolder = "scripts";

        private readonly object _csvLock = new object();
        private readonly object _previewLock = new object();

        private string? _loadedVideoPath;
        private bool _pythonHelperAvailable;
        private CancellationTokenSource? _cts;
        private volatile bool _isProcessing;
        private DateTime _processingStartUtc;
        private long _processedSampleFrames;
        private long _loggedDetectionRows;
        private int _lastPreviewFrameIndex = -1;

        public Form1()
        {
            InitializeComponent();

            txtVideoPath.ReadOnly = true;
            txtVideoPath.PlaceholderText = "Select a video file...";
            nudFrameStep.Minimum = 1;
            nudFrameStep.Maximum = 100000;
            nudFrameStep.Value = 10;

            nudConfidence.DecimalPlaces = 2;
            nudConfidence.Increment = 0.01M;
            nudConfidence.Minimum = 0.01M;
            nudConfidence.Maximum = 1.00M;
            nudConfidence.Value = 0.20M;

            nudIou.DecimalPlaces = 2;
            nudIou.Increment = 0.01M;
            nudIou.Minimum = 0.01M;
            nudIou.Maximum = 1.00M;
            nudIou.Value = 0.80M;

            nudWorkers.Minimum = 1;
            nudWorkers.Maximum = Math.Max(1, Environment.ProcessorCount * 2);
            nudWorkers.Value = Math.Max(1, Environment.ProcessorCount);

            txtPrompts.Text =
                "phone, laptop, keyboard, mouse, book, notebook, pen, glasses, keys, wallet, bottle, jar, cup, coffee cup, ball, baseball, football";

            UpdateUiState(false);
            CheckPythonHelperAtStartup();
        }

        private void CheckPythonHelperAtStartup()
        {
            try
            {
                string helperPath = GetPythonHelperPath();

                if (!File.Exists(helperPath))
                {
                    _pythonHelperAvailable = false;
                    SetStatus("Python helper not found.", Color.Red);
                    AppendLog($"Missing Python helper: {helperPath}");
                    return;
                }

                var psi = new ProcessStartInfo
                {
                    FileName = PythonExe,
                    Arguments = $"\"{helperPath}\" --test",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    WorkingDirectory = AppDomain.CurrentDomain.BaseDirectory
                };

                using var process = Process.Start(psi) ?? throw new Exception("Failed to start Python.");
                string stdout = process.StandardOutput.ReadToEnd();
                string stderr = process.StandardError.ReadToEnd();
                process.WaitForExit();

                if (process.ExitCode == 0)
                {
                    _pythonHelperAvailable = true;
                    SetStatus("✅ Python helper ready.", Color.Green);
                    AppendLog("Python helper ready.");
                }
                else
                {
                    throw new Exception($"Exit code {process.ExitCode}\r\n{stderr}\r\n{stdout}");
                }
            }
            catch (Exception ex)
            {
                _pythonHelperAvailable = false;
                SetStatus("Python helper unavailable.", Color.Red);
                AppendLog("Python helper startup failed:");
                AppendLog(ex.Message);
            }
        }

        private string GetPythonHelperPath()
        {
            return Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                ScriptsFolder,
                PythonHelperFileName);
        }

        private async void btnBrowseVideo_Click(object sender, EventArgs e)
        {
            if (_isProcessing)
                return;

            using var ofd = new OpenFileDialog
            {
                Title = "Select Video File",
                Filter = "Video Files|*.mp4;*.avi;*.mov;*.mkv;*.wmv;*.mpeg;*.mpg;*.m4v|All Files|*.*",
                CheckFileExists = true,
                Multiselect = false
            };

            if (ofd.ShowDialog(this) != DialogResult.OK)
                return;

            _loadedVideoPath = ofd.FileName;
            txtVideoPath.Text = _loadedVideoPath;
            txtCsvPath.Text = GetCsvPathForVideo(_loadedVideoPath);

            AppendLog($"Loaded video: {_loadedVideoPath}");
            SetStatus($"Loaded: {Path.GetFileName(_loadedVideoPath)}", Color.Green);

            await Task.Run(() => ShowFirstFramePreviewSafe(_loadedVideoPath));
        }

        private async void btnProcessVideo_Click(object sender, EventArgs e)
        {
            if (_isProcessing)
                return;

            if (!_pythonHelperAvailable)
            {
                MessageBox.Show(this, "Python helper is not available.", "Cannot Process", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(_loadedVideoPath) || !File.Exists(_loadedVideoPath))
            {
                MessageBox.Show(this, "Please select a valid video file first.", "No Video Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string prompts = txtPrompts.Text.Trim();
            if (string.IsNullOrWhiteSpace(prompts))
            {
                MessageBox.Show(this, "Please enter one or more prompts.", "Missing Prompts", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int frameStep = (int)nudFrameStep.Value;
            float confidence = (float)nudConfidence.Value;
            float iou = (float)nudIou.Value;
            int workerCount = (int)nudWorkers.Value;

            _cts = new CancellationTokenSource();
            _isProcessing = true;
            _processingStartUtc = DateTime.UtcNow;
            _processedSampleFrames = 0;
            _loggedDetectionRows = 0;
            _lastPreviewFrameIndex = -1;
            progressBar.Value = 0;
            lblProgress.Text = "0%";
            rtbLog.Clear();

            UpdateUiState(true);

            try
            {
                AppendLog("Starting video processing...");
                AppendLog($"Video: {_loadedVideoPath}");
                AppendLog($"CSV: {GetCsvPathForVideo(_loadedVideoPath)}");
                AppendLog($"Frame step: {frameStep}");
                AppendLog($"Confidence: {confidence:0.00}");
                AppendLog($"IoU: {iou:0.00}");
                AppendLog($"Workers: {workerCount}");
                AppendLog($"Prompts: {prompts}");
                AppendLog("");

                await Task.Run(() =>
                    ProcessVideoParallel(
                        _loadedVideoPath,
                        frameStep,
                        prompts,
                        confidence,
                        iou,
                        workerCount,
                        _cts.Token));

                if (_cts.IsCancellationRequested)
                {
                    SetStatus("Stopped by user.", Color.DarkOrange);
                    AppendLog("Processing stopped.");
                }
                else
                {
                    string csvPath = GetCsvPathForVideo(_loadedVideoPath);
                    SetStatus($"Done. CSV saved: {Path.GetFileName(csvPath)}", Color.Green);
                    AppendLog("");
                    AppendLog($"Done. CSV saved: {csvPath}");
                }
            }
            catch (OperationCanceledException)
            {
                SetStatus("Stopped by user.", Color.DarkOrange);
                AppendLog("Processing stopped.");
            }
            catch (Exception ex)
            {
                SetStatus("Processing failed.", Color.Red);
                AppendLog("Processing failed:");
                AppendLog(ex.ToString());
                MessageBox.Show(this, ex.Message, "Processing Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _cts?.Dispose();
                _cts = null;
                _isProcessing = false;
                UpdateUiState(false);
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            _cts?.Cancel();
        }

        private void ProcessVideoParallel(
            string videoPath,
            int frameStep,
            string prompts,
            float confidence,
            float iou,
            int workerCount,
            CancellationToken cancellationToken)
        {
            string csvPath = GetCsvPathForVideo(videoPath);
            InitializeCsv(csvPath);

            using var capture = new VideoCapture(videoPath);
            if (!capture.IsOpened())
                throw new InvalidOperationException("Could not open the selected video.");

            double fps = capture.Fps;
            if (fps <= 0)
                fps = 30.0;

            int totalFrames = (int)capture.Get(VideoCaptureProperties.FrameCount);
            if (totalFrames < 0)
                totalFrames = 0;

            int totalSampleFrames = totalFrames > 0
                ? ((totalFrames - 1) / frameStep) + 1
                : 0;

            UpdateProgress(0, totalSampleFrames);

            using var queue = new BlockingCollection<VideoFrameWorkItem>(boundedCapacity: Math.Max(20, workerCount * 4));

            Task producer = Task.Run(() =>
            {
                using var frame = new Mat();
                int frameIndex = 0;

                while (true)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    if (!capture.Read(frame) || frame.Empty())
                        break;

                    if (frameIndex % frameStep == 0)
                    {
                        queue.Add(new VideoFrameWorkItem
                        {
                            FrameIndex = frameIndex,
                            TimestampSeconds = frameIndex / fps,
                            Frame = frame.Clone()
                        }, cancellationToken);
                    }

                    if (frameIndex % 300 == 0)
                    {
                        string readText = totalFrames > 0
                            ? $"Reading video... {frameIndex:N0}/{totalFrames:N0} frames"
                            : $"Reading video... {frameIndex:N0} frames";
                        SetStatus(readText, Color.DarkBlue);
                    }

                    frameIndex++;
                }

                queue.CompleteAdding();
            }, cancellationToken);

            Task[] workers = Enumerable.Range(0, workerCount)
                .Select(workerId => Task.Run(() =>
                {
                    foreach (VideoFrameWorkItem item in queue.GetConsumingEnumerable(cancellationToken))
                    {
                        cancellationToken.ThrowIfCancellationRequested();

                        try
                        {
                            List<DetectionResult> detections =
                                RunPythonHelperInternal(item.Frame, prompts, confidence, iou);

                            Interlocked.Increment(ref _processedSampleFrames);
                            UpdateProgress((int)_processedSampleFrames, totalSampleFrames);

                            if (ShouldUpdatePreview(item.FrameIndex))
                            {
                                ShowPreviewSafe(item.Frame);
                            }

                            if (detections.Count > 0)
                            {
                                AppendDetectionsToCsv(csvPath, item.FrameIndex, item.TimestampSeconds, detections);
                                LogDetectionToUi(item.FrameIndex, item.TimestampSeconds, detections);
                            }
                        }
                        catch (OperationCanceledException)
                        {
                            throw;
                        }
                        catch (Exception ex)
                        {
                            AppendLog($"Worker {workerId} failed on frame {item.FrameIndex}: {ex.Message}");
                        }
                        finally
                        {
                            item.Frame.Dispose();
                        }
                    }
                }, cancellationToken))
                .ToArray();

            try
            {
                Task.WaitAll(workers.Concat(new[] { producer }).ToArray());
            }
            catch (AggregateException ex)
            {
                Exception? inner = ex.Flatten().InnerExceptions.FirstOrDefault();
                if (inner is OperationCanceledException)
                    throw inner;
                throw inner ?? ex;
            }
        }

        private bool ShouldUpdatePreview(int frameIndex)
        {
            lock (_previewLock)
            {
                if (_lastPreviewFrameIndex < 0 || frameIndex - _lastPreviewFrameIndex >= 10)
                {
                    _lastPreviewFrameIndex = frameIndex;
                    return true;
                }
                return false;
            }
        }

        private List<DetectionResult> RunPythonHelperInternal(Mat frame, string prompts, float conf, float iou)
        {
            if (string.IsNullOrWhiteSpace(prompts))
                return new List<DetectionResult>();

            string helperPath = GetPythonHelperPath();
            string tempImagePath = Path.Combine(Path.GetTempPath(), $"qa_video_frame_{Guid.NewGuid():N}.jpg");

            try
            {
                Cv2.ImWrite(tempImagePath, frame);

                var psi = new ProcessStartInfo
                {
                    FileName = PythonExe,
                    Arguments =
                        $"\"{helperPath}\" " +
                        $"\"{tempImagePath}\" " +
                        $"\"{prompts}\" " +
                        $"{conf.ToString(CultureInfo.InvariantCulture)} " +
                        $"{iou.ToString(CultureInfo.InvariantCulture)}",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    WorkingDirectory = AppDomain.CurrentDomain.BaseDirectory
                };

                using var process = Process.Start(psi)
                    ?? throw new InvalidOperationException("Failed to start Python process.");

                string stdout = process.StandardOutput.ReadToEnd();
                string stderr = process.StandardError.ReadToEnd();

                process.WaitForExit();

                if (process.ExitCode != 0)
                {
                    throw new InvalidOperationException(
                        $"Python helper failed (exit code {process.ExitCode}). {stderr}".Trim());
                }

                string cleanJson = CleanPythonOutput(stdout);

                var envelope = JsonSerializer.Deserialize<PythonDetectionEnvelope>(
                    cleanJson,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                if (!string.IsNullOrWhiteSpace(envelope?.Error))
                    throw new InvalidOperationException(envelope.Error);

                return envelope?.Detections ?? new List<DetectionResult>();
            }
            finally
            {
                try
                {
                    if (File.Exists(tempImagePath))
                        File.Delete(tempImagePath);
                }
                catch
                {
                    // ignored
                }
            }
        }

        private static string CleanPythonOutput(string output)
        {
            if (string.IsNullOrWhiteSpace(output))
                return "{}";

            string clean = Regex.Replace(output, @"\x1B\[[0-?]*[ -/]*[@-~]", "");
            clean = clean.Trim();

            int start = clean.IndexOf('{');
            int end = clean.LastIndexOf('}');

            if (start >= 0 && end >= start)
                clean = clean.Substring(start, end - start + 1);

            return clean.Trim();
        }

        private void ShowFirstFramePreviewSafe(string videoPath)
        {
            try
            {
                using var capture = new VideoCapture(videoPath);
                using var frame = new Mat();

                if (capture.Read(frame) && !frame.Empty())
                {
                    ShowPreviewSafe(frame);
                }
            }
            catch (Exception ex)
            {
                AppendLog($"Preview failed: {ex.Message}");
            }
        }

        private void ShowPreviewSafe(Mat frame)
        {
            try
            {
                using var clone = frame.Clone();
                Bitmap bitmap = BitmapConverter.ToBitmap(clone);

                if (pictureBoxPreview.InvokeRequired)
                {
                    pictureBoxPreview.Invoke((MethodInvoker)(() =>
                    {
                        var old = pictureBoxPreview.Image;
                        pictureBoxPreview.Image = bitmap;
                        old?.Dispose();
                    }));
                }
                else
                {
                    var old = pictureBoxPreview.Image;
                    pictureBoxPreview.Image = bitmap;
                    old?.Dispose();
                }
            }
            catch
            {
                // ignored
            }
        }

        private void LogDetectionToUi(int frameIndex, double timestampSeconds, List<DetectionResult> detections)
        {
            var grouped = detections
                .GroupBy(d => d.Label, StringComparer.OrdinalIgnoreCase)
                .Select(g => $"{g.Key} x{g.Count()} (max {g.Max(x => x.Confidence):0.00})")
                .OrderBy(s => s)
                .ToList();

            string line = $"Frame {frameIndex} | {timestampSeconds:0.00}s | {string.Join(", ", grouped)}";
            AppendLog(line);
        }

        private string GetCsvPathForVideo(string videoPath)
        {
            string directory = Path.GetDirectoryName(videoPath) ?? AppDomain.CurrentDomain.BaseDirectory;
            string baseName = Path.GetFileNameWithoutExtension(videoPath);
            return Path.Combine(directory, baseName + ".csv");
        }

        private void InitializeCsv(string csvPath)
        {
            lock (_csvLock)
            {
                using var writer = new StreamWriter(csvPath, false, new UTF8Encoding(true));
                writer.WriteLine("Frame,TimeSeconds,Label,Confidence,X,Y,Width,Height");
            }
        }

        private void AppendDetectionsToCsv(string csvPath, int frameIndex, double timestampSeconds, List<DetectionResult> detections)
        {
            lock (_csvLock)
            {
                using var writer = new StreamWriter(csvPath, true, new UTF8Encoding(false));

                foreach (var detection in detections)
                {
                    writer.WriteLine(string.Join(",",
                        CsvEscape(frameIndex.ToString(CultureInfo.InvariantCulture)),
                        CsvEscape(timestampSeconds.ToString("0.000", CultureInfo.InvariantCulture)),
                        CsvEscape(detection.Label),
                        CsvEscape(detection.Confidence.ToString("0.0000", CultureInfo.InvariantCulture)),
                        CsvEscape(detection.X.ToString(CultureInfo.InvariantCulture)),
                        CsvEscape(detection.Y.ToString(CultureInfo.InvariantCulture)),
                        CsvEscape(detection.Width.ToString(CultureInfo.InvariantCulture)),
                        CsvEscape(detection.Height.ToString(CultureInfo.InvariantCulture))
                    ));

                    Interlocked.Increment(ref _loggedDetectionRows);
                }
            }
        }

        private static string CsvEscape(string value)
        {
            if (value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
            {
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            }

            return value;
        }

        private void UpdateProgress(int processedSamples, int totalSamples)
        {
            int percent = 0;
            if (totalSamples > 0)
            {
                percent = Math.Max(0, Math.Min(100, (int)Math.Round(processedSamples * 100.0 / totalSamples)));
            }

            string elapsed = (DateTime.UtcNow - _processingStartUtc).ToString(@"hh\:mm\:ss");
            string text = totalSamples > 0
                ? $"{processedSamples:N0} / {totalSamples:N0} sampled frames | Rows: {_loggedDetectionRows:N0} | Elapsed: {elapsed}"
                : $"{processedSamples:N0} sampled frames | Rows: {_loggedDetectionRows:N0} | Elapsed: {elapsed}";

            if (progressBar.InvokeRequired)
            {
                progressBar.Invoke((MethodInvoker)(() =>
                {
                    progressBar.Value = percent;
                    lblProgress.Text = $"{percent}%";
                    lblCounters.Text = text;
                }));
            }
            else
            {
                progressBar.Value = percent;
                lblProgress.Text = $"{percent}%";
                lblCounters.Text = text;
            }
        }

        private void AppendLog(string text)
        {
            if (rtbLog.InvokeRequired)
            {
                rtbLog.Invoke((MethodInvoker)(() =>
                {
                    rtbLog.AppendText(text + Environment.NewLine);
                    rtbLog.ScrollToCaret();
                }));
            }
            else
            {
                rtbLog.AppendText(text + Environment.NewLine);
                rtbLog.ScrollToCaret();
            }
        }

        private void SetStatus(string text, Color color)
        {
            if (lblStatus.InvokeRequired)
            {
                lblStatus.Invoke((MethodInvoker)(() =>
                {
                    lblStatus.Text = text;
                    lblStatus.ForeColor = color;
                }));
            }
            else
            {
                lblStatus.Text = text;
                lblStatus.ForeColor = color;
            }
        }

        private void UpdateUiState(bool processing)
        {
            btnBrowseVideo.Enabled = !processing;
            btnProcessVideo.Enabled = !processing;
            btnStop.Enabled = processing;

            nudFrameStep.Enabled = !processing;
            nudConfidence.Enabled = !processing;
            nudIou.Enabled = !processing;
            nudWorkers.Enabled = !processing;
            txtPrompts.Enabled = !processing;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            try
            {
                _cts?.Cancel();
            }
            catch
            {
            }

            pictureBoxPreview.Image?.Dispose();
            base.OnFormClosing(e);
        }
    }

    public sealed class VideoFrameWorkItem
    {
        public int FrameIndex { get; set; }
        public double TimestampSeconds { get; set; }
        public Mat Frame { get; set; } = null!;
    }

    public sealed class DetectionResult
    {
        public string Label { get; set; } = "";
        public float Confidence { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
    }

    public sealed class PythonDetectionEnvelope
    {
        public List<string>? Prompts { get; set; }
        public int Count { get; set; }
        public List<DetectionResult>? Detections { get; set; }
        public string? Error { get; set; }
    }
}