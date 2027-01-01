# MyLib リファレンスマニュアル

このドキュメントは、MyLib ライブラリのクラスとメソッドのリファレンスです。

## クラス: `CommonClass.LibCsv`

CSVファイル読み書き用クラス

### メソッド: `LibCsv.Read`

**概要:** CSVを読み込みDataTableとして返す

**パラメータ:**

- `csvFilePath` (`String`): CSVファイルのパス
- `isHeader` (`Boolean`): true:ヘッダあり   false:なし
- `limit` (`Int64`): 行数の限界値（デフォルト：long.MaxValue）
- `encodeName` (`String`): エンコード（デフォルト："shift-jis"）
- `delimiter` (`String`): 区切り文字（デフォルト：自動判定）

**戻り値:** DataTable | CSVの内容を読み込んだDataTable   失敗：null

---

### メソッド: `LibCsv.Write`

**概要:** DataTableの内容をCSV形式でファイルに出力する

**パラメータ:**

- `dt` (`DataTable`): DataTable
- `csvFilePath` (`String`): CSVファイルのパス
- `writeHeader` (`Boolean`): true:ヘッダあり   false:なし
- `delimiter` (`String`): 区切り文字（デフォルト：","）
- `encodeName` (`String`): エンコード（デフォルト："shift-jis"）
- `isAppend` (`Boolean`): true:追記する   false:上書きする（デフォルト）

---

### メソッド: `LibCsv.EncloseIfNeed`

**概要:** 指定された文字列が " で括る必要があれば、括って返します。
            括る必要がなければ、そのまま返します。

**パラメータ:**

- `strField` (`String`): 文字列

**戻り値:** string | " で括った文字列（括る必要がなければ、そのまま）

---

### メソッド: `LibCsv.GetDelimiter`

**概要:** 区切り文字の自動判定

**パラメータ:**

- `filePath` (`String`): 判定するファイルのパス
- `encodeName` (`Encoding`): エンコード

**戻り値:** string | 区切り文字（"," or "\t"）

---

## クラス: `CommonClass.LibData`

DataGridView, DataSet, DataTable関連のクラス

### メソッド: `LibData.DataSetSave`

**概要:** DataSetをファイル(XML形式)に保存する。

**パラメータ:**

- `ds` (`DataSet`): DataSet
- `filePath` (`String`): 保存先のパス

**戻り値:** bool | true:成功   false:失敗

---

### メソッド: `LibData.DataSetLoad`

**概要:** DataSetをXMLファイルから読み込む。

**パラメータ:**

- `filePath` (`String`): 読み込むXMLファイルのパス

**戻り値:** DataSet | XMLファイルから読み込んだDataSet   null;失敗

---

### メソッド: `LibData.DataSetInsertAt`

**概要:** 指定されたDataSetに 指定されたDataTableを挿入したDataSetを返します。
            挿入する位置はidxで指定します。

**パラメータ:**

- `ds` (`DataSet`): DataSet [in]
- `dt` (`DataTable`): DataTable [in]
- `idx` (`Int32`): 挿入する位置 [in]

**戻り値:** DataSet | DataTable挿入後のDataSet   失敗：null

---

### メソッド: `LibData.DataSetTableUp`

**概要:** 指定されたDataSetの 指定されたインデックスのテーブル(複数行指定可能)を １つ上のインデックスに移動する。

**パラメータ:**

- `ds` (`DataSet`): DataSet
- `idx` (`Int32`): 移動するテーブルのインデックス
- `tableNum` (`Int32`): 移動するテーブル数（デフォルト：1）

---

### メソッド: `LibData.DataSetTableDown`

**概要:** 指定されたDataSetの 指定されたインデックスのテーブルを １つ下のインデックスに移動する。

**パラメータ:**

- `ds` (`DataSet`): DataSet
- `idx` (`Int32`): 移動するテーブルのインデックス
- `tableNum` (`Int32`): 移動するテーブル数（デフォルト：1）

---

### メソッド: `LibData.DataTablePlus`

**概要:** 2つのDataTableの内容を足したものを返す。
            ※dt1とdt2の列は同じものとする。
            ※dt1の最後の行にdt2の全行を足したものを生成して返す。

**パラメータ:**

- `dt1` (`DataTable`): DataTable1
- `dt2` (`DataTable`): DataTable2

**戻り値:** DataTable | 足した後のDataTable

---

### メソッド: `LibData.DataTableToString`

**概要:** DataTableの内容を文字列に変換する。

**パラメータ:**

- `dt` (`DataTable`): 文字列に変換するDataTable
- `delimiter` (`String`): 区切り文字（デフォルト："\t"）

**戻り値:** string | 変換後の文字列

---

### メソッド: `LibData.DataTableFromString`

**概要:** 文字列の内容をDataTableに変換する。デリミタは\tとする。
            文字列の１行目は列名とする。

**パラメータ:**

- `str` (`String`): DataTableに変換する文字列

**戻り値:** DataTable | 変換後のDataTable

---

### メソッド: `LibData.DataTableFromStringConvertEscapeSequence`

**概要:** 文字列の内容をDataTableに変換する。デリミタは\tとする。
            文字列の１行目は列名とする。
            各種エスケープシーケンスが文字列内にあれば、変換します。

**パラメータ:**

- `str` (`String`): DataTableに変換する文字列

**戻り値:** DataTable | 変換後のDataTable

---

### メソッド: `LibData.DataTableGetRowIndex`

**概要:** 指定されたDataTableの 指定された列から searchWordを検索して 最初に見つかったrowIndexを返す。

**パラメータ:**

- `dt` (`DataTable`): 検索するDataTable
- `colName` (`String`): 検索する列名
- `searchWord` (`String`): 検索ワード

**戻り値:** int | 最初に見つかったrowIndex   -1:見つからなかった

---

### メソッド: `LibData.DataTableInsertAtNewRow`

**概要:** 指定されたDataTableの 指定された位置に 新しい行を挿入する。

**パラメータ:**

- `dt` (`DataTable`): DataTable
- `idx` (`Int32`): 行を挿入する位置（0の場合は、先頭に追加）
- `num` (`Int32`): 挿入する行数（デフォルト：1）

---

### メソッド: `LibData.DataTableRowUp`

**概要:** 指定されたDataTableの 指定された行(複数行指定可能)を １つ上に移動する。

**パラメータ:**

- `dt` (`DataTable`): DataTable
- `rowIdx` (`Int32`): 行のインデックス
- `rowNum` (`Int32`): 移動する行数（デフォルト：1）

---

### メソッド: `LibData.DataTableRowDown`

**概要:** 指定されたDataTableの 指定された行(複数行指定可能)を １つ下に移動する。

**パラメータ:**

- `dt` (`DataTable`): DataTable
- `rowIdx` (`Int32`): 行のインデックス
- `rowNum` (`Int32`): 移動する行数（デフォルト：1）

---

### メソッド: `LibData.DataGridViewNotSortable`

**概要:** 指定されたDataGridViewの全列をソート不可にする。

**パラメータ:**

- `dataGridView` (`DataGridView`): DataGridView

---

### メソッド: `LibData.DataGridViewSetDataTable`

**概要:** 指定されたDataGridViewに DataTableをセットします。
            DataGridViewは全列ソート不可にします。
            セルの大きさはAutoResizeします。

**パラメータ:**

- `dataGridView` (`DataGridView`): DataGridView
- `dt` (`DataTable`): DataTable

---

## クラス: `CommonClass.LibDiag`

ストップウォッチ等、ダイアグ関連のクラス

### メソッド: `LibDiag.StopwatchStart`

**概要:** ストップウォッチをスタートさせる。

---

### メソッド: `LibDiag.StopwatchStop`

**概要:** ストップウォッチをストップさせる。

**戻り値:** long | 計測時間（ms）

---

## クラス: `CommonClass.LibFile`

ファイルやディレクトリ（フォルダ）関連のクラス

### メソッド: `LibFile.CopyDirectory`

**概要:** フォルダを再帰的にコピーするための関数

**パラメータ:**

- `sourceDirName` (`String`): コピー元のフォルダのパス
- `destDirName` (`String`): コピー先のフォルダのパス
- `libLog` (`LibLog`): LibLogクラスのインスタンス。指定するとファイルコピーごとにログを出す。（デフォルト：null）
- `copySubDirs` (`Boolean`): true:再帰的にサブフォルダもコピーする（デフォルト）   false:しない

**戻り値:** bool | true:成功   false:失敗

---

### メソッド: `LibFile.CreateDirectory`

**概要:** 指定されたパラメータのディレクトリを作成します。

**パラメータ:**

- `dirPath` (`String`): ディレクトリのパス

**戻り値:** DirectoryInfo | 作成したディレクトリのDirectoryInfo

---

### メソッド: `LibFile.MoveDirectory`

**概要:** Directoryを移動/名前変更します。

**パラメータ:**

- `oldPath` (`String`): 変更前のパス
- `newPath` (`String`): 変更後のパス

**戻り値:** bool | true:成功   false:失敗

---

### メソッド: `LibFile.FileCopyNewer`

**概要:** ファイルをコピーします。
            ※ただし、コピー元が新しい場合のみコピーします。

**パラメータ:**

- `srcFilePath` (`String`): コピー元ファイルのパス
- `dstFilePath` (`String`): コピー先ファイルのパス
- `libLog` (`LibLog`): LibLogクラスのインスタンス。指定するとファイルコピーごとにログを出す。（デフォルト：null）

**戻り値:** true:成功   false:失敗

---

### メソッド: `LibFile.FileCopy`

**概要:** ファイルコピーを行います。

**パラメータ:**

- `srcFilePath` (`String`): コピー元のファイルのパス
- `dstFilePath` (`String`): コピー先のファイルのパス
- `libLog` (`LibLog`): LibLogクラスのインスタンス。指定するとファイルコピーごとにログを出す。（デフォルト：null）

**戻り値:** bool | true:成功   false:失敗

---

### メソッド: `LibFile.FileCopyFlush`

**概要:** ファイルコピーを行います。
            ※遅延書き込みはしないようにします。
            ※タイムスタンプ（更新日時）もコピーします。

**パラメータ:**

- `srcFilePath` (`String`): コピー元のファイルのパス
- `dstFilePath` (`String`): コピー先のファイルのパス
- `libLog` (`LibLog`): LibLogクラスのインスタンス。指定するとファイルコピーごとにログを出す。（デフォルト：null）
- `copyTimeStamp` (`Boolean`): true:タイムスタンプ（更新日時）もコピーする（デフォルト）   false:しない

**戻り値:** bool | true:成功 false:失敗

---

### メソッド: `LibFile.GetFilePaths`

**概要:** 指定されたパス（ワイルドカード含む）に該当するファイルのパスをリストにして返します。

**パラメータ:**

- `path` (`String`): パス（ワイルドカード含む）

**戻り値:** List＜string＞ | 該当するファイルのパスのリスト

---

### メソッド: `LibFile.GetFileCount`

**概要:** 指定されたフォルダ内に存在するファイルの数を返します。

**パラメータ:**

- `folderPath` (`String`): フォルダのパス

**戻り値:** int | ファイルの数

---

## クラス: `CommonClass.LibLog`

ログ出力用のクラス

### メソッド: `LibLog.Init`

**概要:** LibLogを初期化します。

**パラメータ:**

- `textBox` (`TextBox`): ログを表示するテキストボックス
- `dateTimeFlag` (`Boolean`): true:ログに日時を含める   false:含めない（デフォルト）

---

### メソッド: `LibLog.Clear`

**概要:** ログを表示するテキストボックスの内容をクリアします。

---

### メソッド: `LibLog.WriteLine`

**概要:** メッセージをログに出力します。改行も出力します。

**パラメータ:**

- `message` (`String`): メッセージ

---

### メソッド: `LibLog.WriteLineError`

**概要:** エラーメッセージをログに出力します。改行も出力します。

**パラメータ:**

- `message` (`String`): エラーメッセージ

---

### メソッド: `LibLog.WriteLineWarning`

**概要:** 警告メッセージをログに出力します。改行も出力します。

**パラメータ:**

- `message` (`String`): 警告メッセージ

---

### メソッド: `LibLog.Write`

**概要:** メッセージをログに出力します。

**パラメータ:**

- `message` (`String`): メッセージ

---

## クラス: `CommonClass.LibMath`

数学関連のクラス

### メソッド: `LibMath.GetRmse`

**概要:** 誤差RMSE(Root Mean Square Error)を求める

**パラメータ:**

- `predictValues` (`Single}`): 予測した値のリスト
- `correctValues` (`Single}`): 正解の値のリスト

**戻り値:** float | 誤差

---

### メソッド: `LibMath.GetRmsle`

**概要:** 誤差RMSLE(Root Mean Square Log Error)を求める
            ※本当は predictValues は >= 0 でないと駄目

**パラメータ:**

- `predictValues` (`Single}`): 予測した値のリスト
- `correctValues` (`Single}`): 正解の値のリスト

**戻り値:** float | 誤差

---

## クラス: `CommonClass.LibMsgBox`

MessageBox関連のクラス

### メソッド: `LibMsgBox.ShowOk`

**概要:** 指定した text を表示するメッセージBOXを表示します。
            ※「OK」ボタン付き。

**パラメータ:**

- `text` (`String`): 表示するメッセージ
- `caption` (`String`): メッセージBOXのタイトル（デフォルト："メッセージ"）

**戻り値:** DialogResult | 結果

---

### メソッド: `LibMsgBox.ShowInfo`

**概要:** 指定した text を表示するメッセージBOXを表示します。
            ※「OK」ボタン付き。Informationアイコン付き。

**パラメータ:**

- `text` (`String`): 表示するメッセージ
- `caption` (`String`): メッセージBOXのタイトル（デフォルト："メッセージ"）

**戻り値:** DialogResult | 結果

---

### メソッド: `LibMsgBox.ShowError`

**概要:** 指定した text を表示するメッセージBOXを表示します。
            ※「OK」ボタン付き。Errorアイコン付き。

**パラメータ:**

- `text` (`String`): 表示するメッセージ
- `caption` (`String`): メッセージBOXのタイトル（デフォルト："エラー"）

**戻り値:** DialogResult | 結果

---

### メソッド: `LibMsgBox.ShowWarning`

**概要:** 指定した text を表示するメッセージBOXを表示します。
            ※「OK」ボタン付き。Warningアイコン付き。

**パラメータ:**

- `text` (`String`): 表示するメッセージ
- `caption` (`String`): メッセージBOXのタイトル（デフォルト："警告"）

**戻り値:** DialogResult | 結果

---

### メソッド: `LibMsgBox.ShowOkCancel`

**概要:** 指定した text を表示するメッセージBOXを表示します。
            ※「OK」,「Cancel」ボタン付き。Exclamationアイコン付き。

**パラメータ:**

- `text` (`String`): 表示するメッセージ
- `caption` (`String`): メッセージBOXのタイトル（デフォルト："確認"）

**戻り値:** DialogResult | 結果

---

### メソッド: `LibMsgBox.ShowYesNo`

**概要:** 指定した text を表示するメッセージBOXを表示します。
            ※「Yes」,「No」ボタン付き。Exclamationアイコン付き。

**パラメータ:**

- `text` (`String`): 表示するメッセージ
- `caption` (`String`): メッセージBOXのタイトル（デフォルト："確認"）

**戻り値:** DialogResult | 結果

---

### メソッド: `LibMsgBox.ShowYesNoCancel`

**概要:** 指定した text を表示するメッセージBOXを表示します。
            ※「Yes」,「No」,「Cancel」ボタン付き。Exclamationアイコン付き。

**パラメータ:**

- `text` (`String`): 表示するメッセージ
- `caption` (`String`): メッセージBOXのタイトル（デフォルト："確認"）

**戻り値:** DialogResult | 結果

---

### メソッド: `LibMsgBox.ShowRetryCancel`

**概要:** 指定した text を表示するメッセージBOXを表示します。
            ※「Retry」,「Cancel」ボタン付き。Exclamationアイコン付き。

**パラメータ:**

- `text` (`String`): 表示するメッセージ
- `caption` (`String`): メッセージBOXのタイトル（デフォルト："失敗"）

**戻り値:** DialogResult | 結果

---

### メソッド: `LibMsgBox.ShowAbortRetryIgnore`

**概要:** 指定した text を表示するメッセージBOXを表示します。
            ※「Abort」,「Retry」,「Ignore」ボタン付き。Exclamationアイコン付き。

**パラメータ:**

- `text` (`String`): 表示するメッセージ
- `caption` (`String`): メッセージBOXのタイトル（デフォルト："失敗"）

**戻り値:** DialogResult | 結果

---

## クラス: `CommonClass.LibOs`

OS関連のクラス（シャットダウンやWifi等）

### メソッド: `LibOs.ExecCmd`

**概要:** コマンドプロンプトで指定されたコマンドを実行します。

**パラメータ:**

- `command` (`String`): コマンド

---

### メソッド: `LibOs.DllLoadExec`

**概要:** 指定されたDLLの 指定されたMethodを呼び出します。

**パラメータ:**

- `dllPath` (`String`): DLLのパス
- `className` (`String`): クラス名（名前空間も含む）
- `methodName` (`String`): Method名
- `parameters` (`Object[]`): 引数

**戻り値:** object | 戻り値

---

### メソッド: `LibOs.ConnectWifi`

**概要:** 指定されたSSIDの Wi-Fiを接続します。

**パラメータ:**

- `ssid` (`String`): SSID

---

### メソッド: `LibOs.DisconnectWifi`

**概要:** 現在接続中のWi-Fiを切断します。

---

### メソッド: `LibOs.Shutdown`

**概要:** 確認のメッセージボックスを出した後、Windowsをシャットダウンします。

**戻り値:** bool | true:成功   false:失敗

---

### メソッド: `LibOs.Restart`

**概要:** 確認のメッセージボックスを出した後、Windowsを再起動します。

**戻り値:** bool | true:成功   false:失敗

---

### メソッド: `LibOs.SignOut`

**概要:** 確認のメッセージボックスを出した後、Windowsをサインアウトします。

**戻り値:** bool | true:成功   false:失敗

---

## クラス: `CommonClass.LibRandom`

ランダム関連のクラス

### メソッド: `LibRandom.NextDouble`

**概要:** 0.0 以上 1.0 未満のランダムな浮動小数点数を返します。

**戻り値:** 乱数

---

### メソッド: `LibRandom.Next`

**概要:** 指定した最大値より小さい 0 以上のランダムな整数を返します。

**パラメータ:**

- `maxValue` (`Int32`): 最大値（含まない）

**戻り値:** ランダムな整数

---

## クラス: `CommonClass.LibSp`

並列処理用のクラス（CUDA使用。SimpleParallel.dllが必要。）
            Simpleと書いているけど、現状 あまりSimpleではないです。

### メソッド: `LibSp.SimpleParallelDeviceSet`

**概要:** SimpleParallel.dllのSimpleParallelDeviceSet関数

**戻り値:** int | 0:成功   0以外:失敗

---

### メソッド: `LibSp.SimpleParallelSetShare`

**概要:** SimpleParallel.dllのSimpleParallelSetShare関数

**戻り値:** int | 0:成功   0以外:失敗

---

### メソッド: `LibSp.SimpleParallelMain`

**概要:** SimpleParallel.dllのSimpleParallelMain関数

**戻り値:** int | 0:成功   0以外:失敗

---

### メソッド: `LibSp.SimpleParallelGetOutput`

**概要:** SimpleParallel.dllのSimpleParallelGetOutput関数

**戻り値:** int | 0:成功   0以外:失敗

---

### メソッド: `LibSp.SimpleParallelDeviceReset`

**概要:** SimpleParallel.dllのSimpleParallelDeviceReset関数

**戻り値:** int | 0:成功   0以外:失敗

---

### メソッド: `LibSp.SimpleParallelGetShareArray`

**概要:** SimpleParallel.dllのSimpleParallelGetShareArray関数

**戻り値:** IntPtr | ホストPCのShareメモリのポインタ

---

### メソッド: `LibSp.SimpleParallelGetInput0Array`

**概要:** SimpleParallel.dllのSimpleParallelGetInput0Array関数

**戻り値:** IntPtr | ホストPCのInput0メモリのポインタ

---

### メソッド: `LibSp.SimpleParallelGetInputArray`

**概要:** SimpleParallel.dllのSimpleParallelGetInputArray関数

**戻り値:** IntPtr | ホストPCのInputメモリのポインタ

---

### メソッド: `LibSp.SimpleParallelGetOutputArray`

**概要:** SimpleParallel.dllのSimpleParallelGetOutputArray関数

**戻り値:** IntPtr | ホストPCのOutputメモリのポインタ

---

### メソッド: `LibSp.SimpleParallelGetThreadNum`

**概要:** SimpleParallel.dllのSimpleParallelGetThreadNum関数

**戻り値:** int | スレッド数

---

### メソッド: `LibSp.SimpleParallelGetShareNum`

**概要:** SimpleParallel.dllのSimpleParallelGetShareNum関数

**戻り値:** int | Shareパラメータの数

---

### メソッド: `LibSp.SimpleParallelGetInput0Num`

**概要:** SimpleParallel.dllのSimpleParallelGetInput0Num関数

**戻り値:** int | Input0パラメータの数

---

### メソッド: `LibSp.SimpleParallelGetInputNum`

**概要:** SimpleParallel.dllのSimpleParallelGetInputNum関数

**戻り値:** int | Inputパラメータの数

---

### メソッド: `LibSp.SimpleParallelGetOutputNum`

**概要:** SimpleParallel.dllのSimpleParallelGetOutputNum関数

**戻り値:** int | Outputパラメータの数

---

### メソッド: `LibSp.DeviceSet`

**概要:** GPUデバイスの使用を開始します。

**戻り値:** int | 0:成功   0以外:失敗

---

### メソッド: `LibSp.SetShare`

**概要:** ホストPCのShareメモリをGPUデバイスのShareメモリにコピーします。

**戻り値:** int | 0:成功   0以外:失敗

---

### メソッド: `LibSp.Main`

**概要:** GPUデバイス上でメイン処理（並列処理）を行います。

**戻り値:** int | 0:成功   0以外:失敗

---

### メソッド: `LibSp.GetOutput`

**概要:** GPUデバイスのOutputメモリをホストPCのOutputメモリにコピーします。

**戻り値:** int | 0:成功   0以外:失敗

---

### メソッド: `LibSp.DeviceReset`

**概要:** GPUデバイスの使用を終了します。

**戻り値:** int | 0:成功   0以外:失敗

---

### メソッド: `LibSp.GetShareArray`

**概要:** ホストPCのShareメモリのポインタを返します。

**戻り値:** IntPtr | ホストPCのShareメモリのポインタ

---

### メソッド: `LibSp.GetInput0Array`

**概要:** ホストPCのInput0メモリのポインタを返します。

**戻り値:** IntPtr | ホストPCのInput0メモリのポインタ

---

### メソッド: `LibSp.GetInputArray`

**概要:** ホストPCのInputメモリのポインタを返します。

**戻り値:** IntPtr | ホストPCのInputメモリのポインタ

---

### メソッド: `LibSp.GetOutputArray`

**概要:** ホストPCのOutputメモリのポインタを返します。

**戻り値:** IntPtr | ホストPCのOutputメモリのポインタ

---

### メソッド: `LibSp.GetThreadNum`

**概要:** スレッド数を取得します。

**戻り値:** int | スレッド数

---

### メソッド: `LibSp.GetShareNum`

**概要:** Shareパラメータの数を返します。

**戻り値:** int | Shareパラメータの数

---

### メソッド: `LibSp.GetInput0Num`

**概要:** Input0パラメータの数を返します。

**戻り値:** int | Input0パラメータの数

---

### メソッド: `LibSp.GetInputNum`

**概要:** Inputパラメータの数を返します。

**戻り値:** int | Inputパラメータの数

---

### メソッド: `LibSp.GetOutputNum`

**概要:** Outputパラメータの数を返します。

**戻り値:** int | Outputパラメータの数

---

### メソッド: `LibSp.GetParams`

**概要:** 各種パラメータを取得します。

---

### メソッド: `LibSp.SetFS`

**概要:** floatのShareメモリ（配列）に値をセットします。

**パラメータ:**

- `idx` (`Int32`): 配列内のインデックス
- `value` (`Single`): セットする値

---

### メソッド: `LibSp.GetFS`

**概要:** floatのShareメモリ（配列）の値をゲットします。

**パラメータ:**

- `idx` (`Int32`): 配列内のインデックス

**戻り値:** float | ゲットした値

---

### メソッド: `LibSp.GetFS`

**概要:** floatのShareメモリ（配列）の値をゲットします。

**パラメータ:**

- `blockIdx` (`Int32`): threadのインデックス
- `idx` (`Int32`): 配列内のインデックス

**戻り値:** float | ゲットした値

---

### メソッド: `LibSp.SetFI0`

**概要:** floatのInput0メモリ（配列）に値をセットします。

**パラメータ:**

- `idx` (`Int32`): 配列内のインデックス
- `value` (`Single`): セットする値

---

### メソッド: `LibSp.GetFI0`

**概要:** floatのInput0メモリ（配列）の値をゲットします。

**パラメータ:**

- `idx` (`Int32`): 配列内のインデックス

**戻り値:** float | ゲットした値

---

### メソッド: `LibSp.SetFI`

**概要:** floatのInputメモリ（配列）に値をセットします。

**パラメータ:**

- `idx` (`Int32`): 配列内のインデックス
- `value` (`Single`): セットする値

---

### メソッド: `LibSp.GetFI`

**概要:** floatのInputメモリ（配列）の値をゲットします。

**パラメータ:**

- `idx` (`Int32`): 配列内のインデックス

**戻り値:** float | ゲットした値

---

### メソッド: `LibSp.GetFI`

**概要:** floatのInputメモリ（配列）の値をゲットします。

**パラメータ:**

- `blockIdx` (`Int32`): threadのインデックス
- `idx` (`Int32`): 配列内のインデックス

**戻り値:** float | ゲットした値

---

### メソッド: `LibSp.GetFO`

**概要:** floatのOutputメモリ（配列）の値をゲットします。

**パラメータ:**

- `idx` (`Int32`): 配列内のインデックス

**戻り値:** float | ゲットした値

---

### メソッド: `LibSp.GetFO`

**概要:** floatのOutputメモリ（配列）の値をゲットします。

**パラメータ:**

- `blockIdx` (`Int32`): threadのインデックス
- `idx` (`Int32`): 配列内のインデックス

**戻り値:** float | ゲットした値

---

### メソッド: `LibSp.SetFSAry`

**概要:** floatのShareメモリ（配列）に値をセットします。

**パラメータ:**

- `aryOffset` (`Int32`): 配列のオフセット
- `idx` (`Int32`): 配列内のインデックス
- `value` (`Single`): セットする値

---

### メソッド: `LibSp.GetFSAry`

**概要:** floatのShareメモリ（配列）の値をゲットします。

**パラメータ:**

- `aryOffset` (`Int32`): 配列のオフセット
- `idx` (`Int32`): 配列内のインデックス

**戻り値:** float | ゲットした値

---

### メソッド: `LibSp.SetFI0Ary`

**概要:** floatのInput0メモリ（配列）に値をセットします。

**パラメータ:**

- `aryOffset` (`Int32`): 配列のオフセット
- `idx` (`Int32`): 配列内のインデックス
- `value` (`Single`): セットする値

---

### メソッド: `LibSp.GetFI0Ary`

**概要:** floatのInput0メモリ（配列）の値をゲットします。

**パラメータ:**

- `aryOffset` (`Int32`): 配列のオフセット
- `idx` (`Int32`): 配列内のインデックス

**戻り値:** float | ゲットした値

---

### メソッド: `LibSp.SetFIAry`

**概要:** floatのInputメモリ（配列）に値をセットします。

**パラメータ:**

- `aryOffset` (`Int32`): 配列のオフセット
- `idx` (`Int32`): 配列内のインデックス
- `value` (`Single`): セットする値

---

### メソッド: `LibSp.GetFIAry`

**概要:** floatのInputメモリ（配列）の値をゲットします。

**パラメータ:**

- `aryOffset` (`Int32`): 配列のオフセット
- `idx` (`Int32`): 配列内のインデックス

**戻り値:** float | ゲットした値

---

## クラス: `CommonClass.LibStr`

文字列関連のクラス

### メソッド: `LibStr.ConvertEscapeSequence`

**概要:** 指定された文字列内のエスケープシーケンスを変換した文字列を返します。
            文字列内の"\\"を'\'に変換します。
            文字列内の"\n"をLFに変換します。
            文字列内の"\r"をCRに変換します。
            文字列内の"\t"をタブに変換します。
            文字列内の"\0"を空文字に変換します。

**パラメータ:**

- `str` (`String`): 変換する文字列

**戻り値:** string | 変換後の文字列

---

## クラス: `CommonClass.LibText`

テキストファイル関連のクラス

### メソッド: `LibText.ReadText`

**概要:** 指定されたパスのテキストファイルの内容を読み込んで、文字列として返します。

**パラメータ:**

- `filePath` (`String`): テキストファイルのパス

**戻り値:** string | 読み込んだテキストファイルの内容   null:失敗

---

### メソッド: `LibText.WriteText`

**概要:** 指定されたパスのテキストファイルに指定された文字列を書き込みます。
            ただし、遅延書き込みはしないようにします。（デフォルトでクローズ前にFlushします）
            また既にテキストファイルが存在する場合は、作り直します。

**パラメータ:**

- `filePath` (`String`): テキストファイルのパス
- `str` (`String`): 書き込む文字列
- `flushFlag` (`Boolean`): true:クローズ前にFlushする（デフォルト）   false:しない

**戻り値:** bool | true:成功   false:失敗

---

## クラス: `CommonClass.LibTime`

日時関連のクラス

### メソッド: `LibTime.Get_YYYYMMDD_HHMMSS_`

**概要:** 現在日時（_YYYYMMDD_HHMMSS_）を文字列として返す。

**戻り値:** string | 現在日時の文字列

---

