# GomokuVision user guide / 使用指南

## Choose an edition / 選擇版本

| Edition | Intended use |
|---|---|
| [v0.4.0 Portable](https://github.com/hom-line/GomokuVision/releases/tag/v0.4.0) | Windows x64 standalone C# recognition / 免安裝 C# 辨識 |
| [Source](https://github.com/hom-line/GomokuVision) | MATLAB, Python, C# research and development / 三引擎研究 |
| [Web Replay](https://hom-line.github.io/GomokuVision/) | Deterministic synthetic reference replay / 合成棋譜展示 |

## First run / 第一次執行
Download the executable and SHA256.txt from the same release. Compare the computed hash with the listed value before running. The executable is not code-signed; a hash is not publisher authentication. Do not bypass security warnings. If your security policy blocks the executable, consider reviewing or building the source instead.

從同一正式版下載 EXE 與 SHA256.txt，核對 SHA-256 後依安全政策決定是否執行。程式未經數位簽章，不建議略過警告。

On startup use the bundled demo, select Analyze & Predict, then explore the video and move timeline. The known reference contains 961 frames and 41 moves; the final winner is Black. All recognition claims are limited to that synthetic test, not universal real-world accuracy.

## Questions / 常見問題
- **Python or MATLAB disabled?** Portable contains only C#; use the source edition for other engines. / 免安裝版不含另外兩種引擎。
- **Web replay differs from desktop?** The browser does not perform recognition; it replays known data. / 網頁不執行辨識。
- **Playback speed and timing?** Playback speed changes presentation, not computation speed. See [timing methods](benchmarks/TIMING_METHODS.md).
- **Recognition fails on a different video?** Record engine, ROI, settings and expected moves; provide only material you have permission to share. / 記錄模式、參數與預期結果，請勿上傳無權公開的影片。

## Feedback / 回饋
Use [Discussions](https://github.com/hom-line/GomokuVision/discussions) for questions or experience, and [Issues](https://github.com/hom-line/GomokuVision/issues/new/choose) for reproducible faults. See [contribution guide](../CONTRIBUTING.md).
