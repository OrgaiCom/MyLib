# MyLib - 汎用ユーティリティライブラリ

このリポジトリは、様々な用途に利用できる汎用的なユーティリティクラス群を提供する C# ライブラリです（.NET Framework 4.7.2）。診断、数学、CSV処理、データ操作、ファイル操作、テキスト処理、ロギング、MessageBox、OS情報取得、乱数生成、並列処理、文字列操作、日時関連機能など、多岐にわたる機能を含んでいます。

僕が普段使っているC#のライブラリです。

まだ色々足りないものも多いと思いますが、何かの役に立てばと思いソースを公開します。

## 主な機能

- **LibDiag.cs**: 診断関連のユーティリティ（ストップウォッチ等）
- **LibMath.cs**: 数学的な計算ユーティリティ
- **LibCsv.cs**: CSVファイルの読み書き処理
- **LibData.cs**: DataGridView, DataSet, DataTable関連のデータ操作ユーティリティ
- **LibFile.cs**: ファイルやディレクトリ（フォルダ）操作のユーティリティ
- **LibText.cs**: テキストファイル関連のユーティリティ
- **LibLog.cs**: ロギング機能
- **LibMsgBox.cs**: MessageBox関連のユーティリティ
- **LibOs.cs**: OS関連の情報取得や操作（シャットダウン、Wifi等）
- **LibRandom.cs**: 乱数生成機能
- **LibSp.cs**: 並列処理（CUDA使用。SimpleParallel.dllが必要。）
- **LibSsss.cs**: SSSSファイル関連のユーティリティ
- **LibStr.cs**: 文字列操作ユーティリティ
- **LibTime.cs**: 日付と時刻関連のユーティリティ

## リファレンスマニュアル

Release ビルドして生成される XML ドキュメントコメント（`bin\Release\MyLib.xml`）から、`generate_reference_manual.bat` を実行するとリファレンスマニュアル（`MyLib_Reference_Manual.md`）を生成できます。

## 開発環境

以下の環境で開発しました。
- Windows 11
- Visual Studio 2022
- CUDA Toolkit 12.2

## ライセンス

本ライブラリのソースプログラムのライセンスは The MIT License とします。

## 連絡先

X(旧Twitter): @OrgaiCom

以上
