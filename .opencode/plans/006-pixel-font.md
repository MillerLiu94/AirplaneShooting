# Plan: 像素風格字體

## 目標
將遊戲中所有 Arial 字體（共 21 處）替換為嵌入的 Press Start 2P 像素字體。

## 更動範圍

| 檔案 | 修改處 |
|------|--------|
| **FontLoader.cs (NEW)** | 新增靜態類別，用 PrivateFontCollection 載入 Press Start 2P |
| **Resources/PressStart2P-Regular.ttf (NEW)** | 字體檔案（從 Google Fonts 下載） |
| **GameEngine.cs** | 4 處 `new Font("Arial", ...)` |
| **MainForm.cs** | 1 處 `lblError.Font` |
| **MainForm.Designer.cs** | 16 處控制項 `Font` |

## 字體大小對照

| 用途 | 原 Arial | Press Start 2P |
|------|----------|----------------|
| 主標題 | 36pt Bold | 24pt Bold |
| HUD (P1/Score/WAVE/FPS) | 12pt Bold | 9pt Bold |
| 按鈕/標籤 (14處) | 14pt / 14pt Bold | 10pt / 10pt Bold |
| 錯誤提示 | 12pt Bold | 9pt Bold |
| Connection Lost | 24pt Bold | 16pt Bold |
| GAME OVER | 48pt Bold | 32pt Bold |
| 分數/ESC 提示 | 20pt | 14pt |

## 實作步驟

1. **T001** 下載 Press Start 2P，放入 `AirplaneShooting/Resources/PressStart2P-Regular.ttf`
2. **T002** 在專案中設為 `Content` + `Copy if newer`
3. **T003** 新增 `FontLoader.cs`：
   ```csharp
   public static class FontLoader
   {
       private static PrivateFontCollection _pfc = new PrivateFontCollection();
       private static bool _loaded = false;
       
       public static FontFamily PixelFontFamily
       {
           get
           {
               if (!_loaded) LoadFont();
               return _pfc.Families[0];
           }
       }
       
       private static void LoadFont()
       {
           string fontPath = Path.Combine(
               AppDomain.CurrentDomain.BaseDirectory,
               "Resources", "PressStart2P-Regular.ttf");
           if (File.Exists(fontPath))
           {
               _pfc.AddFontFile(fontPath);
               _loaded = true;
           }
           else
           {
               _loaded = true; // fallback: _pfc remains empty
           }
       }
       
       public static Font CreatePixelFont(float emSize, FontStyle style = FontStyle.Regular)
       {
           if (_pfc != null && _pfc.Families.Length > 0)
               return new Font(_pfc.Families[0], emSize, style);
           return new Font("Arial", emSize, style);
       }
   }
   ```
4. **T004-T007** GameEngine.cs 4 處：`Arial` → `FontLoader.CreatePixelFont(...)`
5. **T008** MainForm.cs 1 處：同上
6. **T009** MainForm.Designer.cs 16 處：同上
7. **T010-T014** 手動驗證所有畫面

## 風險

- 字體遺失 → fallback 至 Arial，不崩潰
- 大小不對 → 實作後需手動微調點數
