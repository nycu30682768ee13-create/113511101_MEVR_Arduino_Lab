# 課題報告：VR_HW3 Unity VR 與 Arduino Uno 全雙工雙向序列通訊

* **學生姓名**：耿同德
* **學生學號**：113511101
* **完成日期**：2026-12-03

---

## 1. 實驗目標

* 建立個人電腦（Unity VR 應用程式，搭配 Meta Quest 3S）與 Arduino Uno 之間的 USB UART 全雙工雙向序列通訊（鮑率 `115200`）。
* 掌握 Unity XR Interaction Toolkit 與 Input System 處理 VR 控制器輸入（右手 Primary Button / A 鍵），並實現 World Space UI 狀態顯示與 3D 燈光／發光材質同步控制。
* 完成全雙工控制邏輯：由 Arduino 讀取可變電阻數值（`A0`）並以 `POT:<0~1023>\n` 回傳 Unity；由 Unity 依目前選取目標（`None -> R -> G -> B -> None`）計算無段 PWM 亮度，以 `LED:<r_pwm>,<g_pwm>,<b_pwm>\n` 傳回 Arduino 驅動三顆 PWM LED 與 VR 場景燈光。

---

## 2. 設備與元件

* Arduino Uno 開發板 x 1
* Meta Quest 3S VR 頭戴式顯示器與控制器 x 1 套
* 個人電腦（已安裝 Unity Editor 與 Arduino IDE）x 1
* 可變電阻（Potentiometer）x 1
* 紅、綠、藍 LED x 各 1 顆（共 3 顆）
* 麵包版 x 1
* USB 傳輸線 x 若干
* 杜邦線 x 若干
* 限流電阻 x 若干

---

## 3. 通訊協定與專案架構

* **通訊協定（Baud Rate: `115200`）**：
  * Arduino ➔ Unity：`POT:<0~1023>\n`
  * Unity ➔ Arduino：`LED:<r_pwm>,<g_pwm>,<b_pwm>\n`
* **Unity 專案設定與腳本分工**：
  * 將 `Api Compatibility Level` 設為 `.NET Framework`，以支援 `System.IO.Ports.SerialPort`。
  * `LampUIController.cs`：掛載於 Canvas，負責監聽右手控制器 Primary Button（Quest 3S 右手 A 鍵）切換目標（`None -> R -> G -> B -> None`）並更新狀態文字。
  * `VRLampSerialController.cs`：掛載於 `LampController`，負責背景執行緒讀取序列埠、依目前選中目標計算亮度、同步調整 VR 場景燈光與發光材質，並傳回三通道 PWM 值給 Arduino。
* **目錄結構**：
  * `Arduino/`：存放 Arduino 控制程式（`.ino`）
  * `Assets/`：存放 VR 場景、C# 腳本、發光材質與 XR 相關資源
  * `Packages/`：存放套件依賴設定（`manifest.json`、`packages-lock.json`）
  * `ProjectSettings/`：存放專案與 XR 設定檔

---

## 4. 操作說明與成果

硬體接線與燒錄：將可變電阻接至 `5V`、`A0` 與 `GND`，並將紅、綠、藍三顆 LED 搭配限流電阻分別接至 Arduino 數位 PWM 腳位 `D3`、`D5`、`D6`。撰寫 Arduino 程式並設定 `Serial.begin(115200)`，定時或依變化讀取 `A0` 數值以 `POT:<0~1023>\n` 送出，同時解析 Unity 傳來的 `LED:<r_pwm>,<g_pwm>,<b_pwm>\n` 指令並以 `analogWrite()` 輸出至 `D3`、`D5`、`D6`。
接著於 Unity 建立 VR 專案並設定 `.NET Framework` 與右手 Primary Button 切換邏輯，確認對應之 COM 埠號（例如 `COM3`）並啟動 Play 模式進行全雙工測試。

實驗成果：

* **目標切換與狀態回饋**：於 VR 中按下右手控制器 Primary Button（A 鍵）時，畫面狀態依序在 `Current: None`、`Current: R`、`Current: G`、`Current: B` 之間循環切換；當處於 `None` 時，轉動可變電阻不會更動任一燈光亮度。
* **硬體輸入與雙向調光**：當切換至 `R`、`G` 或 `B` 並轉動麵包板上的可變電阻時，Arduino 回傳 `POT:<0~1023>\n`，Unity 計算對應 PWM 值後回傳 `LED:<r_pwm>,<g_pwm>,<b_pwm>\n`，使 VR 場景中對應燈光與發光材質亮度，以及實體麵包板上 `D3`、`D5`、`D6` 對應 LED 亮度同步平滑變化。

操作影片：請參閱同目錄下 `DemoVideo/VR_HW3.mp4` 之實際操作畫面。

---

## AI Usage | AI 使用說明

本專案使用 Gemini 輔助系統架構設計、程式撰寫及除錯，並由開發者完成硬體接線、系統整合與實際功能測試。