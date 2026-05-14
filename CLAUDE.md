# Quest 3 心理学実験アプリ

Meta Quest 3向けの心理学実験アプリ。Unity 6 + Meta XR SDK 構成。

## 環境要件

| ツール | バージョン |
|---|---|
| Unity | 6000.x (Unity Hub 経由) |
| Unity モジュール | Android Build Support (必須) |
| ターゲット | Meta Quest 3 |

## 初回セットアップ（clone後）

1. Unity Hub でプロジェクトを開く → パッケージが自動インストールされる（数分）
2. **Edit > Project Settings > XR Plugin Management**
   - Android タブ → **Oculus** にチェック
3. **Edit > Project Settings > Oculus**
   - Target Devices → **Quest 3** にチェック
4. **File > Build Settings** → Platform を Android に切り替え

## プロジェクト構造

```
Assets/Scripts/
  Experiment/
    ExperimentManager.cs       # ブロック/トライアル制御（基底クラス）
    GoNoGoExperimentManager.cs # Go/No-Go課題用サブクラス
    ResponseHandler.cs         # コントローラー入力・RT計測（基底）
    GoNoGoResponseHandler.cs   # Go/No-Go正誤判定
  Data/
    TrialData.cs               # トライアルデータ構造体（基底）
    GoNoGoTrialData.cs         # Hit/Miss/FA/CR を追加したサブクラス
    DataRecorder.cs            # CSV書き出し（persistentDataPath）
  Stimuli/
    StimulusPresenter.cs       # 刺激提示制御（基底クラス）
    GoNoGoStimulusPresenter.cs # 緑/赤の円を出すサブクラス
```

## 設計方針

- 反応時間計測には `Time.realtimeSinceStartup` を使う（フレームタイム非依存）
- 新しい実験課題は各基底クラスをサブクラス化して追加する
- データは CSV で `persistentDataPath/ExperimentData/` に書き出す

## データ取得

```bash
# Quest 3 からデータを pull（adb のパス）
~/Unity/Hub/Editor/6000.4.5f1/Editor/Data/PlaybackEngines/AndroidPlayer/SDK/platform-tools/adb \
  pull /storage/emulated/0/Android/data/<AppID>/files/ExperimentData/ ./data/
```

## ProjectSettings の変更点（デフォルトから変更済み）

| 設定 | 値 | 理由 |
|---|---|---|
| Color Space | Linear | 正確な照度制御 |
| Stereo Rendering | Single Pass Instanced | VRパフォーマンス |
| Scripting Backend | IL2CPP | ARM64 必須 |
| Min Android SDK | 29 | Quest 3 要件 |
| Target Android SDK | 32 | Meta 推奨 |
