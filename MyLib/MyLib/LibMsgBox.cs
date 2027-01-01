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
using System.Windows.Forms;

namespace CommonClass
{
    /// <summary>
    /// MessageBox関連のクラス
    /// </summary>
    public class LibMsgBox
    {
        /// <summary>
        /// 指定した text を表示するメッセージBOXを表示します。
        /// ※「OK」ボタン付き。
        /// </summary>
        /// <param name="text">表示するメッセージ</param>
        /// <param name="caption">メッセージBOXのタイトル（デフォルト："メッセージ"）</param>
        /// <returns>DialogResult | 結果</returns>
        public DialogResult ShowOk(string text, string caption = "メッセージ")
        {
            return MessageBox.Show(text, caption, MessageBoxButtons.OK);
        }

        /// <summary>
        /// 指定した text を表示するメッセージBOXを表示します。
        /// ※「OK」ボタン付き。Informationアイコン付き。
        /// </summary>
        /// <param name="text">表示するメッセージ</param>
        /// <param name="caption">メッセージBOXのタイトル（デフォルト："メッセージ"）</param>
        /// <returns>DialogResult | 結果</returns>
        public DialogResult ShowInfo(string text, string caption = "メッセージ")
        {
            return MessageBox.Show(text, caption, MessageBoxButtons.OK, 
                MessageBoxIcon.Information);
        }

        /// <summary>
        /// 指定した text を表示するメッセージBOXを表示します。
        /// ※「OK」ボタン付き。Errorアイコン付き。
        /// </summary>
        /// <param name="text">表示するメッセージ</param>
        /// <param name="caption">メッセージBOXのタイトル（デフォルト："エラー"）</param>
        /// <returns>DialogResult | 結果</returns>
        public DialogResult ShowError(string text, string caption = "エラー")
        {
            return MessageBox.Show(text, caption, MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        ///// <summary>
        ///// 指定した text を表示するメッセージBOXを表示します。
        ///// ※「OK」ボタン付き。Stopアイコン付き。
        ///// </summary>
        ///// <param name="text">表示するメッセージ</param>
        ///// <param name="caption">メッセージBOXのタイトル（デフォルト："エラー"）</param>
        ///// <returns>DialogResult | 結果</returns>
        //public DialogResult ShowStop(string text, string caption = "エラー")
        //{
        //    return MessageBox.Show(text, caption, MessageBoxButtons.OK,
        //        MessageBoxIcon.Stop);
        //}

        /// <summary>
        /// 指定した text を表示するメッセージBOXを表示します。
        /// ※「OK」ボタン付き。Warningアイコン付き。
        /// </summary>
        /// <param name="text">表示するメッセージ</param>
        /// <param name="caption">メッセージBOXのタイトル（デフォルト："警告"）</param>
        /// <returns>DialogResult | 結果</returns>
        public DialogResult ShowWarning(string text, string caption = "警告")
        {
            return MessageBox.Show(text, caption, MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        /// <summary>
        /// 指定した text を表示するメッセージBOXを表示します。
        /// ※「OK」,「Cancel」ボタン付き。Exclamationアイコン付き。
        /// </summary>
        /// <param name="text">表示するメッセージ</param>
        /// <param name="caption">メッセージBOXのタイトル（デフォルト："確認"）</param>
        /// <returns>DialogResult | 結果</returns>
        public DialogResult ShowOkCancel(string text, string caption = "確認")
        {
            return MessageBox.Show(text, caption, MessageBoxButtons.OKCancel,
                MessageBoxIcon.Exclamation);
        }

        /// <summary>
        /// 指定した text を表示するメッセージBOXを表示します。
        /// ※「Yes」,「No」ボタン付き。Exclamationアイコン付き。
        /// </summary>
        /// <param name="text">表示するメッセージ</param>
        /// <param name="caption">メッセージBOXのタイトル（デフォルト："確認"）</param>
        /// <returns>DialogResult | 結果</returns>
        public DialogResult ShowYesNo(string text, string caption = "確認")
        {
            return MessageBox.Show(text, caption, MessageBoxButtons.YesNo,
                MessageBoxIcon.Exclamation);
        }

        /// <summary>
        /// 指定した text を表示するメッセージBOXを表示します。
        /// ※「Yes」,「No」,「Cancel」ボタン付き。Exclamationアイコン付き。
        /// </summary>
        /// <param name="text">表示するメッセージ</param>
        /// <param name="caption">メッセージBOXのタイトル（デフォルト："確認"）</param>
        /// <returns>DialogResult | 結果</returns>
        public DialogResult ShowYesNoCancel(string text, string caption = "確認")
        {
            return MessageBox.Show(text, caption, MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Exclamation);
        }

        /// <summary>
        /// 指定した text を表示するメッセージBOXを表示します。
        /// ※「Retry」,「Cancel」ボタン付き。Exclamationアイコン付き。
        /// </summary>
        /// <param name="text">表示するメッセージ</param>
        /// <param name="caption">メッセージBOXのタイトル（デフォルト："失敗"）</param>
        /// <returns>DialogResult | 結果</returns>
        public DialogResult ShowRetryCancel(string text, string caption = "失敗")
        {
            return MessageBox.Show(text, caption, MessageBoxButtons.RetryCancel,
                MessageBoxIcon.Exclamation);
        }

        /// <summary>
        /// 指定した text を表示するメッセージBOXを表示します。
        /// ※「Abort」,「Retry」,「Ignore」ボタン付き。Exclamationアイコン付き。
        /// </summary>
        /// <param name="text">表示するメッセージ</param>
        /// <param name="caption">メッセージBOXのタイトル（デフォルト："失敗"）</param>
        /// <returns>DialogResult | 結果</returns>
        public DialogResult ShowAbortRetryIgnore(string text, string caption = "失敗")
        {
            return MessageBox.Show(text, caption, MessageBoxButtons.AbortRetryIgnore,
                MessageBoxIcon.Exclamation);
        }
    }
}
