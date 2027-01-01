# funyaStageReader

ゲーム「ふにゃ」シリーズのステージファイルを読み込み、C# から扱いやすいデータにして返すライブラリです。

## 対応状況

作品ごとにプロジェクトが分かれています。使い方とファイル形式は、各プロジェクトの README を見てください。

| 作品 | プロジェクト | 状態 |
|---|---|---|
| ふにゃ1 | [funya1](funya1/README.md) | 対応済み |
| ふにゃ2 | [funya2](funya2/README.md) | 対応済み (スクリプトはテキストとして取り出すのみ) |
| ふにゃ3 | [funya3](funya3/README.md) | 対応済み |

## 動作環境

ライブラリは .NET Standard 2.0 向けです。画面表示の機能は含まず、WPF などの特定の UI には依存しません。

## ビルドとテスト

.NET 10 以降の SDK が必要です。テストの実行には .NET 10 のランタイムも必要です。

```powershell
dotnet build funyaStageReader.slnx
```

```powershell
dotnet test funyaStageReader.slnx
```
