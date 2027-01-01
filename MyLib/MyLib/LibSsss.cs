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
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace CommonClass
{
    /// <summary>
    /// SSSSファイル関連のクラス
    /// </summary>
    public class LibSsss
    {
        private LibData libData = new LibData();

        /// <summary>
        /// DataSetをSSSSファイルに保存します。
        /// </summary>
        /// <param name="ds">保存するDataSet</param>
        /// <param name="filePath">保存先のファイルパス</param>
        /// <param name="omitTrailingDelimiters">true:行末の省略可能なデリミタを省略する。（デフォルト）   false:省略しない</param>
        /// <returns>bool | true:成功   false:失敗</returns>
        public bool SsssSave(DataSet ds, string filePath, bool omitTrailingDelimiters = true)
        {
            try
            {
                string content = libData.DataSetToString(ds, omitTrailingDelimiters);

                if (content == null)
                {
                    content = ""; 
                }

                File.WriteAllText(filePath, content, System.Text.Encoding.UTF8);
                
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// SSSSファイルを読み込み、DataSetとして返します。
        /// </summary>
        /// <param name="filePath">読み込むSSSSファイルのパス</param>
        /// <returns>DataSet | 読み込んだDataSet   失敗:null</returns>
        public DataSet SsssLoad(string filePath)
        {
            try
            {
                string content = File.ReadAllText(filePath, System.Text.Encoding.UTF8);

                return libData.DataSetFromString(content, true);
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>
        /// SSSSファイルを読み込み、指定されたテーブルをDataTableとして返します。
        /// </summary>
        /// <param name="filePath">読み込むSSSSファイルのパス</param>
        /// <param name="tableName">取得するテーブル名</param>
        /// <returns>DataTable | 読み込んだDataTable   失敗またはテーブルが存在しない場合:null</returns>
        public DataTable SsssLoadTable(string filePath, string tableName)
        {
            try
            {
                DataSet ds = SsssLoad(filePath);

                if (ds == null || !ds.Tables.Contains(tableName))
                {
                    return null;
                }

                return ds.Tables[tableName];
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>
        /// DataTableをSSSSファイル（テーブル1個）として保存します。
        /// </summary>
        /// <param name="dt">保存するDataTable</param>
        /// <param name="filePath">保存先のファイルパス</param>
        /// <param name="omitTrailingDelimiters">true:行末の省略可能なデリミタを省略する。（デフォルト）   false:省略しない</param>
        /// <returns>bool | true:成功   false:失敗</returns>
        public bool SsssSaveTable(DataTable dt, string filePath, bool omitTrailingDelimiters = true)
        {
            try
            {
                DataSet ds = new DataSet();
                ds.Tables.Add(dt.Copy());

                return SsssSave(ds, filePath, omitTrailingDelimiters);
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
