const int POT_PIN = A0;
const int LED_PINS[3] = {3, 5, 6}; // 必須為 PWM 腳位 (~3, ~5, ~6)

unsigned long lastSendTime = 0;
const unsigned long SEND_INTERVAL = 30; // 每 30ms 回傳一次可變電阻數值 (約 33Hz)

void setup() {
  Serial.begin(115200);
  Serial.setTimeout(10); // 縮短 readStringUntil 逾時時間，避免卡住迴圈

  for (int i = 0; i < 3; i++) {
    pinMode(LED_PINS[i], OUTPUT);
    analogWrite(LED_PINS[i], 0);
  }
}

void loop() {
  // 1. 讀取可變電阻並傳送給 Unity VR
  if (millis() - lastSendTime >= SEND_INTERVAL) {
    lastSendTime = millis();
    int potVal = analogRead(POT_PIN);
    Serial.print("POT:");
    Serial.println(potVal);
  }

  // 2. 接收 Unity VR 傳來的三盞燈亮度指令，格式: "LED:255,128,0\n"
  if (Serial.available() > 0) {
    String cmd = Serial.readStringUntil('\n');
    cmd.trim();

    if (cmd.startsWith("LED:")) {
      String values = cmd.substring(4); // 取得 "255,128,0"
      int firstComma = values.indexOf(',');
      int secondComma = values.indexOf(',', firstComma + 1);

      if (firstComma != -1 && secondComma != -1) {
        int b1 = constrain(values.substring(0, firstComma).toInt(), 0, 255);
        int b2 = constrain(values.substring(firstComma + 1, secondComma).toInt(), 0, 255);
        int b3 = constrain(values.substring(secondComma + 1).toInt(), 0, 255);

        analogWrite(LED_PINS[0], b1);
        analogWrite(LED_PINS[1], b2);
        analogWrite(LED_PINS[2], b3);
      }
    }
  }
}
