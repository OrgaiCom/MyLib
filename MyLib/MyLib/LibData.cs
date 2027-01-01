/*
    The MIT License

    Copyright(c) 2026 OrgaiCom

    以下に定める条件に従い、本ソフトウェアおよび関連文書のファイル（以下「ソフトウェア」）
    の複製を取得するすべての人に対し、ソフトウェアを無制限に扱うことを無償で許可します。
    これには、ソフトウェアの複製を使用、複写、変更、結合、掲載、頒布、サブライセンス、
    および/または販売する権利、およびソフトウェアを提供する相手に同じことを許可する権利も
    無制限に含まれます。

    上記の著作権表示および本許諾表示を、ソフトウェアのすべての複製または重要な部分に
    記載するものとします。

    ソフトウェアは「現状のまま」で、明示であるか暗黙であるかを問わず、何らの保証もなく
    提供されます。ここでいう保証とは、商品性、特定の目的への適合性、および権利非侵害に
    ついての保証も含みますが、それに限定されるものではありません。 作者または著作権者は、
    契約行為、不法行為、またはそれ以外であろうと、ソフトウェアに起因または関連し、
    あるいはソフトウェアの使用またはその他の扱いによって生じる一切の請求、損害、
    その他の義務について何らの責任も負わないものとします。
*/

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace CommonClass
{
    /// <summary>
    /// DataGridView, DataSet, DataTable関連のクラス
    /// </summary>
    public class LibData
    {
        static LibStr libStr = new LibStr();
        static LibMsgBox libMsgBox = new LibMsgBox();

        //static string newLine = System.Environment.NewLine;
        static string newLineLF = "\n";

        /// <summary>
        /// DataSetをファイル(XML形式)に保存する。
        /// </summary>
        /// <param name="ds">DataSet</param>
        /// <param name="filePath">保存先のパス</param>
        /// <returns>bool | true:成功   false:失敗</returns>
        public bool DataSetSave(DataSet ds, string filePath)
        {
            try
            {
                // DataSetをXML形式で保存します。
                ds.WriteXml(filePath);
                return true;
            }
            catch (Exception)
            {
                // 何らかのエラーが発生した場合は、falseを返します。
                return false;
            }
        }

        /// <summary>
        /// DataSetをXMLファイルから読み込む。
        /// </summary>
        /// <param name="filePath">読み込むXMLファイルのパス</param>
        /// <returns>DataSet | XMLファイルから読み込んだDataSet   null;失敗</returns>
        public DataSet DataSetLoad(string filePath)
        {
            DataSet ds = new DataSet();

            try
            {
                ds.ReadXml(filePath);
            }
            catch (System.IO.FileNotFoundException)
            {
                ds = null;

                libMsgBox.ShowError("指定されたファイルが見つかりません。");
            }
            catch (System.Xml.XmlException)
            {
                ds = null;

                libMsgBox.ShowError("XMLの形式が正しくありません。");
            }
            catch (Exception ex)
            {
                ds = null;

                libMsgBox.ShowError("予期しないエラーが発生しました: " + ex.Message);
            }

            return ds;
        }

        /// <summary>
        /// DataSetを文字列に変換します。
        /// DataTableを文字列にしたものを空行を挟んで連結したものとします。
        /// </summary>
        /// <param name="ds">DataSet</param>
        /// <param name="omitTrailingDelimiters">true:行末の省略可能なデリミタを省略する。（デフォルト）   false:省略しない</param>
        /// <returns>string | 変換後の文字列   失敗：null</returns>
        public string DataSetToString(DataSet ds, bool omitTrailingDelimiters = true)
        {
            if (ds == null)
            {
                return null;
            }

            List<string> tableBlocks = new List<string>();

            foreach (DataTable dt in ds.Tables)
            {
                string tableContent = DataTableToString(dt, ",", omitTrailingDelimiters);

                tableBlocks.Add("@" + dt.TableName + newLineLF + tableContent);
            }

            string result = string.Join(newLineLF, tableBlocks);

            result += newLineLF + "EOD" + newLineLF;
            
            return result;
        }

        /// <summary>
        /// 文字列をDataSetに変換します。
        /// ※文字列はTrim後に処理されます。
        /// </summary>
        /// <param name="str">文字列</param>
        /// <param name="allowSyoryakuDeli">true:右の方のデリミタの省略を許可する。（デフォルト）   false:許可しない</param>
        /// <returns>DataSet | 変換後のDataSet   失敗：null</returns>
        public DataSet DataSetFromString(string str, bool allowSyoryakuDeli = true)
        {
            if (str == null)
            {
                return null;
            }

            // Remove trailing EOD
            str = str.Trim();

            str = str.Replace("\r\n", newLineLF);

            while (str.Contains("\n\n\n")) str = str.Replace("\n\n\n", "\n\n");

            // EOD は行ベースで探す。EOD 以降の
            // 内容は黙って無視する（C/Rust 版と統一。従来は行ベースでなく、
            // EOD 以降があると null を返していた）。
            int eodIndex = FindEodMarker(str);
            if (eodIndex >= 0)
            {
                str = str.Substring(0, eodIndex);
            }
            else if(str == "EOD")  // テーブル０個の場合
            {
                return new DataSet();
            }
            else
            {
                return null;
            }

            //str = str.TrimEnd();

            DataSet ds = new DataSet();
            string separator = newLineLF + newLineLF;
            string[] tableBlocks = str.Split(new[] { separator }, StringSplitOptions.None);

            foreach (string block in tableBlocks)
            {
                string trimmedBlock = block.Trim();

                if (string.IsNullOrEmpty(trimmedBlock))
                {
                    continue;
                }

                // First char must be '@'
                if (trimmedBlock[0] == '@')
                {
                    string blockContent = trimmedBlock.Substring(1);

                    int firstNewLine = blockContent.IndexOf(newLineLF);
                    
                    if (firstNewLine > 0)
                    {
                        string tableName = blockContent.Substring(0, firstNewLine);

                        // 空名・空白のみ・改行/CR を含む
                        // 名前は拒否（C/Rust 版と統一）。従来は黙ってスキップだった。
                        if (string.IsNullOrEmpty(tableName.Trim())
                            || tableName.IndexOf('\n') >= 0 || tableName.IndexOf('\r') >= 0)
                        {
                            return null;
                        }

                        string tableData = blockContent.Substring(firstNewLine + newLineLF.Length);

                        DataTable dt = DataTableFromString(tableData, allowSyoryakuDeli);
                        
                        if (dt != null)
                        {
                            dt.TableName = tableName;
                            ds.Tables.Add(dt);
                        }
                    }
                }
            }

            return ds;
        }

        /// <summary>
        /// テキスト内の EOD マーカー（行全体が "EOD" の行）の
        /// 開始位置を返す。見つからなければ -1。
        /// C 版 ssss_find_eod_marker / Rust 版 find_eod_marker と同一の
        /// 検出規則（先頭 "EOD" / "\n\nEOD" で行末が改行または末尾）。
        /// </summary>
        private static int FindEodMarker(string str)
        {
            if (string.IsNullOrEmpty(str))
            {
                return -1;
            }

            // str は既に Trim 済み・CRLF→LF 正規化・3連以上改行の圧縮済み。
            // 先頭が "EOD" の場合は全体が EOD のみの文書（位置0を返す）。
            if (str.StartsWith("EOD", StringComparison.Ordinal))
            {
                return 0;
            }

            // "\n\nEOD" で始まるマーカー行を探す。末尾の "EOD" は
            // TrailingEOL が改行を含まない場合があるため先頭側で判定する。
            int idx = str.IndexOf("\n\nEOD", StringComparison.Ordinal);
            if (idx >= 0 && (idx + 5 == str.Length || str[idx + 5] == '\n'))
            {
                return idx;
            }
            return -1;
        }

        /// <summary>
        /// 指定されたDataSetに 指定されたDataTableを挿入したDataSetを返します。
        /// 挿入する位置はidxで指定します。
        /// </summary>
        /// <param name="ds">DataSet [in]</param>
        /// <param name="dt">DataTable [in]</param>
        /// <param name="idx">挿入する位置 [in]</param>
        /// <returns>DataSet | DataTable挿入後のDataSet   失敗：null</returns>
        public DataSet DataSetInsertAt(DataSet ds, DataTable dt, int idx)
        {
            try
            {
                // 新しいDataSetを作成します。
                DataSet newDs = new DataSet();

                // 指定された位置までのテーブルを新しいDataSetに追加します。
                for (int i = 0; i < idx; i++)
                {
                    newDs.Tables.Add(ds.Tables[i].Copy());
                }

                // 指定されたDataTableを新しいDataSetに追加します。
                newDs.Tables.Add(dt.Copy());

                // 残りのテーブルを新しいDataSetに追加します。
                for (int i = idx; i < ds.Tables.Count; i++)
                {
                    newDs.Tables.Add(ds.Tables[i].Copy());
                }

                // 新しいDataSetを返します。
                return newDs;
            }
            catch(Exception)
            {
                return null;
            }
        }

        /// <summary>
        /// 指定されたDataSetの 指定されたインデックスのテーブル(複数行指定可能)を １つ上のインデックスに移動する。
        /// </summary>
        /// <param name="ds">DataSet</param>
        /// <param name="idx">移動するテーブルのインデックス</param>
        /// <param name="tableNum">移動するテーブル数（デフォルト：1）</param>
        public void DataSetTableUp(DataSet ds, int idx, int tableNum = 1)
        {
            if (ds != null 
                && ds.Tables.Count > idx + tableNum - 1
                && idx > 0)
            {
                // テーブルを一時的なリストにコピーします。
                List<DataTable> tables = new List<DataTable>();

                foreach (DataTable dt in ds.Tables)
                {
                    tables.Add(dt);
                }

                // リスト内でテーブルの位置を変更します。
                DataTable temp = tables[idx - 1];
                tables.RemoveAt(idx - 1);
                tables.Insert(idx + tableNum - 1, temp);

                // DataSetのテーブルをクリアします。
                ds.Tables.Clear();

                // リストのテーブルをDataSetに戻します。
                foreach (DataTable dt in tables)
                {
                    ds.Tables.Add(dt);
                }
            }
        }

        /// <summary>
        /// 指定されたDataSetの 指定されたインデックスのテーブルを １つ下のインデックスに移動する。
        /// </summary>
        /// <param name="ds">DataSet</param>
        /// <param name="idx">移動するテーブルのインデックス</param>
        /// <param name="tableNum">移動するテーブル数（デフォルト：1）</param>
        public void DataSetTableDown(DataSet ds, int idx, int tableNum = 1)
        {
            if (ds != null
                && 0 <= idx
                && idx + tableNum - 1 < ds.Tables.Count - 1)
            {
                // テーブルを一時的なリストにコピーします。
                List<DataTable> tables = new List<DataTable>();

                foreach (DataTable dt in ds.Tables)
                {
                    tables.Add(dt);
                }

                // リスト内でテーブルの位置を変更します。
                DataTable temp = tables[idx + tableNum - 1 + 1];
                tables.RemoveAt(idx + tableNum - 1 + 1);
                tables.Insert(idx, temp);

                // DataSetのテーブルをクリアします。
                ds.Tables.Clear();

                // リストのテーブルをDataSetに戻します。
                foreach (DataTable dt in tables)
                {
                    ds.Tables.Add(dt);
                }
            }
        }

        /// <summary>
        /// 2つのDataTableの内容を足したものを返す。
        /// ※dt1とdt2の列は同じものとする。
        /// ※dt1の最後の行にdt2の全行を足したものを生成して返す。
        /// </summary>
        /// <param name="dt1">DataTable1</param>
        /// <param name="dt2">DataTable2</param>
        /// <returns>DataTable | 足した後のDataTable</returns>
        public DataTable DataTablePlus(DataTable dt1, DataTable dt2)
        {
            // dt1のクローンを作成します。これにより、スキーマがコピーされますが、行はコピーされません。
            DataTable result = dt1.Clone();

            // dt1の全ての行を新しいDataTableに追加します。
            foreach (DataRow row in dt1.Rows)
            {
                result.ImportRow(row);
            }

            // dt2の全ての行を新しいDataTableに追加します。
            foreach (DataRow row in dt2.Rows)
            {
                result.ImportRow(row);
            }

            // 結果のDataTableを返します。
            return result;
        }

        /// <summary>
        /// DataTableの内容を文字列に変換する。
        /// </summary>
        /// <param name="dt">文字列に変換するDataTable</param>
        /// <param name="delimiter">区切り文字（デフォルト：","）</param>
        /// <param name="omitTrailingDelimiters">true:行末の省略可能なデリミタを省略する。（デフォルト）   false:省略しない</param>
        /// <returns>string | 変換後の文字列</returns>
        public string DataTableToString(DataTable dt, string delimiter = ",", bool omitTrailingDelimiters = true)
        {
            string ret = "";

            string cols = "";  // 列名の文字列

            // 列名の文字列作成
            for (int c = 0; c < dt.Columns.Count; c++)
            {
                string colName = dt.Columns[c].ColumnName;
                colName = colName.Replace("\r\n", "\n").Replace("\r", "\n");
                cols += libStr.ToEscapeSequence(colName);

                if (c < dt.Columns.Count - 1)
                {
                    cols += delimiter;
                }
            }

            // 列名表示
            ret += cols + newLineLF;

            // 全行の内容表示
            for (int r = 0; r < dt.Rows.Count; r++)
            {
                string row = "";  // 1行の文字列

                // 1行の文字列作成
                for (int c = 0; c < dt.Columns.Count; c++)
                {
                    string strCell;

                    strCell = "" + dt.Rows[r][c];
                    strCell = strCell.Replace("\r\n", "\n").Replace("\r", "\n");
                    row += libStr.ToEscapeSequence(strCell);

                    if (c < dt.Columns.Count - 1)
                    {
                        row += delimiter;
                    }
                }

                if (omitTrailingDelimiters)
                {
                    row = TrimTrailingDelimiters(row, delimiter);
                }

                if (row == "")
                {
                    row = "\\0";
                }

                // 1行の内容表示
                ret += row + newLineLF;
            }

            return ret;
        }

        /// <summary>
        /// 文字列の末尾にある連続したデリミタを省略する。
        /// </summary>
        /// <param name="line">対象の文字列</param>
        /// <param name="delimiter">デリミタ文字列</param>
        /// <returns>string | 末尾デリミタを省略した文字列</returns>
        private string TrimTrailingDelimiters(string line, string delimiter)
        {
            while (line.EndsWith(delimiter))
            {
                line = line.Substring(0, line.Length - delimiter.Length);
            }
            return line;
        }

        /// <summary>
        /// 文字列の内容をDataTableに変換する。デリミタは\tとする。
        /// 文字列の１行目は列名とする。
        /// </summary>
        /// <param name="str">DataTableに変換する文字列</param>
        /// <param name="allowSyoryakuDeli">true:右の方のデリミタの省略を許可する。（デフォルト）   false:許可しない</param>
        /// <returns>DataTable | 変換後のDataTable   null:失敗</returns>
        public DataTable DataTableFromStringTab(string str, bool allowSyoryakuDeli = true)
        {
            DataTable dt = new DataTable();
            string tmp;
            string[] lines;

            tmp = str.Replace("\r\n", "\n");

            lines = tmp.Split('\n');

            if (lines.Length > 0)
            {
                // 1行目を列名として使用
                string[] headers = lines[0].Split(',');

                foreach (string header in headers)
                {
                    dt.Columns.Add(header);
                }

                // 2行目以降をデータとして追加
                for (int i = 1; i < lines.Length; i++)
                {
                    if (lines[i] != "")
                    {
                        string[] fields = lines[i].Split(',');
                        DataRow row = dt.NewRow();

                        int maxLoopCount = allowSyoryakuDeli ? dt.Columns.Count : fields.Length;

                        for (int j = 0; j < maxLoopCount; j++)
                        {
                            string field = "";

                            if (j < fields.Length)
                            {
                                field = fields[j];
                            }

                            if (j < dt.Columns.Count)
                            {
                                row[j] = field;
                            }
                        }

                        dt.Rows.Add(row);
                    }
                }
            }

            return dt;
        }

        /// <summary>
        /// 文字列の内容をDataTableに変換する。デリミタは , とする。
        /// 文字列の１行目は列名とする。
        /// 各種エスケープシーケンスが文字列内にあれば、変換します。
        /// </summary>
        /// <param name="str">DataTableに変換する文字列</param>
        /// <param name="allowSyoryakuDeli">true:右の方のデリミタの省略を許可する。（デフォルト）   false:許可しない</param>
        /// <returns>DataTable | 変換後のDataTable</returns>
        public DataTable DataTableFromString(string str, bool allowSyoryakuDeli = true)
        {
            DataTable dt = new DataTable();
            string tmp;
            string[] lines;

            tmp = str.Replace("\r\n", "\n");

            lines = tmp.Split('\n');

            if (lines.Length > 0)
            {
                // 1行目を列名として使用
                string[] headers = lines[0].Split(',');

                foreach (string header in headers)
                {
                    string conv;

                    conv = libStr.ConvertEscapeSequence(header);

                    // 重複列名はエラー（C/Rust 版と統一）。
                    // DataTable は重複列名で例外を出すため、ここで null を返す。
                    if (dt.Columns.Contains(conv))
                    {
                        return null;
                    }

                    dt.Columns.Add(conv);
                }

                // 2行目以降をデータとして追加
                for (int i = 1; i < lines.Length; i++)
                {
                    if (lines[i] != "")
                    {
                        string[] fields = lines[i].Split(',');
                        DataRow row = dt.NewRow();

                        int maxLoopCount = allowSyoryakuDeli ? dt.Columns.Count : fields.Length;

                        for (int j = 0; j < maxLoopCount; j++)
                        {
                            string field = "";

                            if (j < fields.Length)
                            {
                                field = fields[j];
                            }

                            string conv;

                            conv = libStr.ConvertEscapeSequence(field);

                            if (j < dt.Columns.Count)
                            {
                                row[j] = conv;
                            }
                        }

                        dt.Rows.Add(row);
                    }
                }
            }

            return dt;
        }

        /// <summary>
        /// 指定されたDataTableの 指定された列から searchWordを検索して 最初に見つかったrowIndexを返す。
        /// </summary>
        /// <param name="dt">検索するDataTable</param>
        /// <param name="colName">検索する列名</param>
        /// <param name="searchWord">検索ワード</param>
        /// <returns>int | 最初に見つかったrowIndex   -1:見つからなかった</returns>
        public int DataTableGetRowIndex(DataTable dt, string colName, string searchWord)
        {
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (dt.Rows[i][colName].ToString() == searchWord)
                {
                    return i;
                }
            }

            return -1; // 見つからなかった場合
        }

        /// <summary>
        /// 指定されたDataTableの 指定された位置に 新しい行を挿入する。
        /// </summary>
        /// <param name="dt">DataTable</param>
        /// <param name="idx">行を挿入する位置（0の場合は、先頭に追加）</param>
        /// <param name="num">挿入する行数（デフォルト：1）</param>
        public void DataTableInsertAtNewRow(DataTable dt, int idx, int num = 1)
        {
            for (int i = 0; i < num; i++)
            {
                // 新しい行を作成
                DataRow newRow = dt.NewRow();

                if (idx >= dt.Rows.Count)
                {
                    dt.Rows.Add(newRow);
                }
                else
                {
                    // 指定された位置に新しい行を挿入
                    dt.Rows.InsertAt(newRow, idx);
                }
            }
        }

        /// <summary>
        /// 指定されたDataTableの 指定された行(複数行指定可能)を １つ上に移動する。
        /// </summary>
        /// <param name="dt">DataTable</param>
        /// <param name="rowIdx">行のインデックス</param>
        /// <param name="rowNum">移動する行数（デフォルト：1）</param>
        public void DataTableRowUp(DataTable dt, int rowIdx, int rowNum = 1)
        {
            if (rowIdx <= 0) // If it's already the first row, return
            {
                return;
            }

            DataRow row = dt.Rows[rowIdx - 1];
            DataRow newRow = dt.NewRow();
            newRow.ItemArray = row.ItemArray; // Copy data

            dt.Rows.Remove(row);
            dt.Rows.InsertAt(newRow, rowIdx + rowNum - 1);
        }

        /// <summary>
        /// 指定されたDataTableの 指定された行(複数行指定可能)を １つ下に移動する。
        /// </summary>
        /// <param name="dt">DataTable</param>
        /// <param name="rowIdx">行のインデックス</param>
        /// <param name="rowNum">移動する行数（デフォルト：1）</param>
        public void DataTableRowDown(DataTable dt, int rowIdx, int rowNum = 1)
        {
            if (rowIdx + rowNum - 1 >= dt.Rows.Count - 1)
            {
                return;
            }

            DataRow row = dt.Rows[rowIdx + rowNum];
            DataRow newRow = dt.NewRow();
            newRow.ItemArray = row.ItemArray; // Copy data

            dt.Rows.Remove(row);
            dt.Rows.InsertAt(newRow, rowIdx);
        }

        /// <summary>
        /// 指定されたDataGridViewの全列をソート不可にする。
        /// </summary>
        /// <param name="dataGridView">DataGridView</param>
        public void DataGridViewNotSortable(DataGridView dataGridView)
        {
            foreach (DataGridViewColumn column in dataGridView.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        /// <summary>
        /// 指定されたDataGridViewに DataTableをセットします。
        /// DataGridViewは全列ソート不可にします。
        /// セルの大きさはAutoResizeします。
        /// </summary>
        /// <param name="dataGridView">DataGridView</param>
        /// <param name="dt">DataTable</param>
        public void DataGridViewSetDataTable(DataGridView dataGridView, DataTable dt)
        {
            dataGridView.DataSource = null; // 強制的に列定義をリセット
            dataGridView.DefaultCellStyle.WrapMode = DataGridViewTriState.False;

            dataGridView.DataSource = dt;

            DataGridViewNotSortable(dataGridView);

            dataGridView.AutoResizeColumns();

            dataGridView.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            dataGridView.AutoResizeRows();
        }
        /// <summary>
        /// 指定されたDataTableの 指定された列(複数列指定可能)を １つ左に移動する。
        /// ※実際には、左隣の列を、指定された列の右側に移動させる。
        /// </summary>
        /// <param name="dt">DataTable</param>
        /// <param name="colIdx">列のインデックス（Ordinal）</param>
        /// <param name="colNum">移動する列数（デフォルト：1）</param>
        public void DataTableColumnLeft(DataTable dt, int colIdx, int colNum = 1)
        {
            if (colIdx <= 0) // Already leftmost
            {
                return;
            }

            // 左隣の列を取得
            DataColumn targetCol = dt.Columns[colIdx - 1];

            // 左隣の列を、選択範囲の右側（colIdx + colNum - 1）に移動
            targetCol.SetOrdinal(colIdx + colNum - 1);
        }

        /// <summary>
        /// 指定されたDataTableの 指定された列(複数列指定可能)を １つ右に移動する。
        /// ※実際には、右隣の列を、指定された列の左側に移動させる。
        /// </summary>
        /// <param name="dt">DataTable</param>
        /// <param name="colIdx">列のインデックス（Ordinal）</param>
        /// <param name="colNum">移動する列数（デフォルト：1）</param>
        public void DataTableColumnRight(DataTable dt, int colIdx, int colNum = 1)
        {
            if (colIdx + colNum >= dt.Columns.Count) // Already rightmost
            {
                return;
            }

            // 右隣の列を取得
            DataColumn targetCol = dt.Columns[colIdx + colNum];

            // 右隣の列を、選択範囲の左側（colIdx）に移動
            targetCol.SetOrdinal(colIdx);
        }

        /// <summary>
        /// 指定されたDataTableに新しい列を挿入します。
        /// </summary>
        /// <param name="dt">DataTable</param>
        /// <param name="colIdx">列を挿入する位置（0の場合は、先頭に追加）</param>
        /// <param name="colName">追加する列の名前</param>
        public void DataTableInsertAtNewColumn(DataTable dt, int colIdx, string colName)
        {
            if (dt == null)
            {
                return;
            }

            // 列名の重複チェックと調整
            string uniqueColName = colName;
            int i = 1;
            while (dt.Columns.Contains(uniqueColName))
            {
                uniqueColName = colName + i++;
            }

            DataColumn newColumn = new DataColumn(uniqueColName);

            // まず列を追加
            dt.Columns.Add(newColumn);

            // 挿入位置を調整
            // colIdxが有効な範囲内 (0以上、かつ現在の列数以下) であればその位置に移動
            // colIdxが現在の列数より大きい場合は、既に最後に追加されているので何もしない
            // colIdxが0未満の場合は、0番目 (先頭) に移動
            if (colIdx >= 0 && colIdx < dt.Columns.Count)
            {
                newColumn.SetOrdinal(colIdx);
            }
            else if (colIdx < 0)
            {
                newColumn.SetOrdinal(0);
            }
        }
    }
}
