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
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace CommonClass
{
    /// <summary>
    /// テキストファイル関連のクラス
    /// </summary>
    public class LibText
    {
        static LibMsgBox libMsgBox = new LibMsgBox();

        /// <summary>
        /// 指定されたパスのテキストファイルの内容を読み込んで、文字列として返します。
        /// </summary>
        /// <param name="filePath">テキストファイルのパス</param>
        /// <returns>string | 読み込んだテキストファイルの内容   null:失敗</returns>
        public string ReadText(string filePath)
        {
            try
            {
                // ファイルの内容を読み込んで返す
                return File.ReadAllText(filePath);
            }
            catch (Exception ex)
            {
                // エラーが発生した場合はnullを返す
                libMsgBox.ShowError("テキストファイル（" + filePath + "）読み込み処理が失敗しました。ex.Message = " + ex.Message);
                
                return null;
            }
        }

        /// <summary>
        /// 指定されたパスのテキストファイルに指定された文字列を書き込みます。
        /// ただし、遅延書き込みはしないようにします。（デフォルトでクローズ前にFlushします）
        /// また既にテキストファイルが存在する場合は、作り直します。
        /// </summary>
        /// <param name="filePath">テキストファイルのパス</param>
        /// <param name="str">書き込む文字列</param>
        /// <param name="flushFlag">true:クローズ前にFlushする（デフォルト）   false:しない</param>
        /// <returns>bool | true:成功   false:失敗</returns>
        public bool WriteText(string filePath, string str, bool flushFlag = true)
        {
            try
            {
                //File.WriteAllText(filePath, str);
                //using (FileStream fs = new FileStream(filePath, FileMode.OpenOrCreate, FileAccess.Write, FileShare.None))
                {
                    //using (StreamWriter writer = new StreamWriter(fs))
                    using (StreamWriter writer = new StreamWriter(filePath, false))
                    {
                        writer.Write(str);

                        if (flushFlag)
                        {
                            writer.Flush(); // 遅延書き込みを防ぐためにFlushを呼び出します
                        }
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                libMsgBox.ShowError("テキストファイル（" + filePath + "）書き込み処理が失敗しました。ex.Message = " + ex.Message);

                return false;
            }
        }
    }
}
