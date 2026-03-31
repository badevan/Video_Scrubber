# QA Video Auto Label Software

QA Video Auto Label Software is a Windows Forms application built in C# that scans a video file, samples every X frame, sends those sampled frames to a Python-based detection helper, and logs the results to a CSV file.

Instead of saving extracted images, the program records what was found, when it was found, and the frame location details returned by the detector.

---

## Features

* Load a video file from disk
* Process every X frame instead of every frame
* Run prompt-based detection using a Python helper
* Use multiple worker threads to process frames faster
* Preview frames while processing
* Write detection results to a CSV file
* Name the CSV file the same as the source video
* Show progress, status, and a running log
* Stop processing at any time

---

## How It Works

The program uses a producer/consumer pipeline:

1. The video is opened with OpenCvSharp.
2. The application scrubs through the video and pulls out every X frame.
3. Sampled frames are added to a processing queue.
4. Multiple workers process frames in parallel.
5. Each worker sends a frame to `yolo_helper.py`.
6. Detection results are returned as JSON.
7. Results are written to:

   * the on-screen log
   * a CSV file saved next to the video

---

## Requirements

### .NET / Visual Studio

* Visual Studio 2022 or newer recommended
* .NET Windows Forms project

### NuGet Packages

Install the following packages:

* `OpenCvSharp4`
* `OpenCvSharp4.runtime.win`
* `OpenCvSharp4.Extensions`

---

### Python

Python must be installed and available on your system path as:

```bash
python
```

If Python is not available from the command line, either:

* add Python to PATH, or
* change the Python path in `Form1.cs`

---

## Python Helper

The application requires:

```
scripts/yolo_helper.py
```

### Startup Test

```bash
python yolo_helper.py --test
```

### Detection Call

```bash
python yolo_helper.py "<tempImagePath>" "<prompts>" <confidence> <iou>
```

### Expected JSON Output

```json
{
  "prompts": ["phone", "laptop"],
  "count": 2,
  "detections": [
    {
      "label": "phone",
      "confidence": 0.91,
      "x": 100,
      "y": 200,
      "width": 80,
      "height": 120
    }
  ],
  "error": null
}
```

---

## CSV Output

The program creates a CSV file in the same folder as the video.

Example:

```
Video: inspection_run_01.mp4
CSV:   inspection_run_01.csv
```

### Columns

```
Frame,TimeSeconds,Label,Confidence,X,Y,Width,Height
```

### Example

```csv
120,4.000,phone,0.9132,100,220,80,140
120,4.000,laptop,0.8811,300,180,220,160
240,8.000,keyboard,0.9450,250,260,180,60
```

---

## Using the Program

1. Launch the application
2. Click **Browse** and select a video
3. Set **Process Every X Frame**
4. Set **Confidence**
5. Set **IoU**
6. Set **Parallel Workers**
7. Enter prompts (comma-separated)
8. Click **Process Video**
9. Wait for completion
10. Open the CSV file

---

## Settings Explained

### Frame Step

* `1` = every frame
* `10` = every 10th frame

Higher = faster, but less detailed.

---

### Confidence

Lower = more detections (more noise)
Higher = fewer detections (more strict)

---

### IoU

Controls overlap filtering for detections.

---

### Workers

Number of parallel threads.

Start with:

```
CPU core count
```

---

### Prompts

Example:

```
phone, laptop, keyboard, bottle
```

---

## Performance Notes

Current pipeline:

1. Save frame → JPG
2. Call Python
3. Read result

This works well, but is the main bottleneck.

### Tips

* Use frame step ≥ 5–10
* Don’t max out workers too high
* Use shorter test videos first
* Keep prompts focused

---

## Limitations

* Python runs once per frame
* Temporary images are written to disk
* Large videos take time
* Low frame step = large CSV

---

## Troubleshooting

### Python not found

```
python --version
```

### Helper fails

```
python scripts/yolo_helper.py --test
```

---

### No detections

* Check prompts
* Lower confidence
* Verify helper output

---

### Too slow

* Increase frame step
* Reduce workers
* Optimize Python model

---

## Future Improvements

* Persistent Python process (huge speed boost)
* No temp image writes
* Batch processing
* Annotated video export
* Detection timeline UI

---

## Project Structure

```
QA_Camera_Auto_Label/
├─ Form1.cs
├─ Form1.Designer.cs
├─ Program.cs
├─ README.md
├─ scripts/
│  └─ yolo_helper.py
```

---

## Summary

This tool scans video efficiently using frame sampling and parallel processing, then logs structured detection data to CSV—making it ideal for inspection, QA, and post-analysis workflows.
