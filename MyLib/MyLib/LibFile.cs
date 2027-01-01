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
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace CommonClass
{
    /// <summary>
    /// ファイルやディレクトリ（フォルダ）関連のクラス
    /// </summary>
    public class LibFile
    {
        static LibMsgBox libMsgBox = new LibMsgBox();

        /// <summary>
        /// フォルダを再帰的にコピーするための関数
        /// </summary>
        /// <param name="sourceDirName">コピー元のフォルダのパス</param>
        /// <param name="destDirName">コピー先のフォルダのパス</param>
        /// <param name="libLog">LibLogクラスのインスタンス。指定するとファイルコピーごとにログを出す。（デフォルト：null）</param>
        /// <param name="copySubDirs">true:再帰的にサブフォルダもコピーする（デフォルト）   false:しない</param>
        /// <returns>bool | true:成功   false:失敗</returns>
        public bool CopyDirectory(string sourceDirName, string destDirName, LibLog libLog = null, bool copySubDirs = true)
        {
            bool success = true;

            // コピー先のディレクトリがなければ作成
            if (!Directory.Exists(destDirName))
            {
                CreateDirectory(destDirName);
            }

            // コピー元のディレクトリ内のファイルをコピー
            foreach (string file in Directory.GetFiles(sourceDirName))
            {
                success = FileCopyNewer(file, Path.Combine(destDirName, Path.GetFileName(file)), libLog);

                if (success == false)
                {
                    return false;
                }
            }

            // サブディレクトリが存在する場合は、それらもコピー
            if (copySubDirs)
            {
                // コピー元のディレクトリ内のディレクトリに対して、再帰的に呼び出す
                foreach (string dir in Directory.GetDirectories(sourceDirName))
                {
                    success = CopyDirectory(dir, Path.Combine(destDirName, Path.GetFileName(dir)), libLog);

                    if (success == false)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        public bool CopyDirectoryWithExclusion(string sourceDirName, string destDirName, List<string> excludeFolders, LibLog libLog = null, bool copySubDirs = true)
        {
            bool success = true;

            // 除外リストのチェック
            string fullSourceDir = Path.GetFullPath(sourceDirName).TrimEnd(Path.DirectorySeparatorChar);
            if (excludeFolders != null)
            {
                foreach (string exclude in excludeFolders)
                {
                    string fullExclude = exclude.TrimEnd(Path.DirectorySeparatorChar); // excludeFoldersにはすでに正規化されたパスが格納されていると仮定
                    if (fullSourceDir.Equals(fullExclude, StringComparison.OrdinalIgnoreCase))
                    {
                        libLog?.WriteLine($"フォルダ「{sourceDirName}」は除外リストに含まれているため、コピーをスキップしました。");
                        return true;
                    }
                }
            }

            // コピー先のディレクトリがなければ作成
            if (!Directory.Exists(destDirName))
            {
                CreateDirectory(destDirName);
            }

            // コピー元のディレクトリ内のファイルをコピー
            foreach (string file in Directory.GetFiles(sourceDirName))
            {
                success = FileCopyNewer(file, Path.Combine(destDirName, Path.GetFileName(file)), libLog);
                if (!success) return false;
            }

            // サブディレクトリが存在する場合は、それらもコピー
            if (copySubDirs)
            {
                foreach (string dir in Directory.GetDirectories(sourceDirName))
                {
                    // 新しいメソッドを再帰的に呼び出す
                    success = CopyDirectoryWithExclusion(dir, Path.Combine(destDirName, Path.GetFileName(dir)), excludeFolders, libLog, copySubDirs);
                    if (!success) return false;
                }
            }

            return true;
        }

        /// <summary>
        /// 指定されたパラメータのディレクトリを作成します。
        /// </summary>
        /// <param name="dirPath">ディレクトリのパス</param>
        /// <returns>DirectoryInfo | 作成したディレクトリのDirectoryInfo</returns>
        public DirectoryInfo CreateDirectory(string dirPath)
        {
            DirectoryInfo dirInfo;

            dirInfo = Directory.CreateDirectory(dirPath);

            if (Directory.Exists(dirPath) == false)
            {
                libMsgBox.ShowInfo("dirPathが存在しません。");
            }

            return dirInfo;
        }

        /// <summary>
        /// Directoryを移動/名前変更します。
        /// </summary>
        /// <param name="oldPath">変更前のパス</param>
        /// <param name="newPath">変更後のパス</param>
        /// <returns>bool | true:成功   false:失敗</returns>
        public bool MoveDirectory(string oldPath, string newPath)
        {
            bool success = true;

            Directory.Move(oldPath, newPath);

            if (Directory.Exists(newPath) == false)
            {
                libMsgBox.ShowInfo("newPathが存在しません。");
            }

            if (Directory.Exists(oldPath) == true)
            {
                libMsgBox.ShowInfo("oldPathが存在します。");
            }

            return success;
        }

        /// <summary>
        /// ファイルをコピーします。
        /// ※ただし、コピー元が新しい場合のみコピーします。
        /// </summary>
        /// <param name="srcFilePath">コピー元ファイルのパス</param>
        /// <param name="dstFilePath">コピー先ファイルのパス</param>
        /// <param name="libLog">LibLogクラスのインスタンス。指定するとファイルコピーごとにログを出す。（デフォルト：null）</param>
        /// <returns>true:成功   false:失敗</returns>
        public bool FileCopyNewer(string srcFilePath, string dstFilePath, LibLog libLog = null)
        {
            bool result;
            DateTime dTimeSrc;
            DateTime dTimeDst;

            try
            {
                // コピー元ファイルが存在するかどうかを確認します。
                if (!System.IO.File.Exists(srcFilePath))
                {
                    if (libLog != null)
                    {
                        libLog.WriteLineError("ファイル（" + srcFilePath + "）は存在しません。");
                    }

                    return false;
                }

                dTimeSrc = File.GetLastWriteTime(srcFilePath);
                dTimeDst = File.GetLastWriteTime(dstFilePath);

                // コピー先ファイルが存在しない場合、またはコピー元ファイルが新しい場合、ファイルをコピーします。
                if (!File.Exists(dstFilePath))
                {
                    result = FileCopyFlush(srcFilePath, dstFilePath, libLog);

                    return result;
                }
                else if (dTimeSrc > dTimeDst)
                {
                    result = FileCopyFlush(srcFilePath, dstFilePath, libLog);

                    return result;
                }
                else if (dTimeSrc == dTimeDst)
                {
                    return true;
                }
                else if (dTimeSrc < dTimeDst)
                {
                    // コピー元ファイルがコピー先ファイルより古い場合、falseを返します。
                    if (libLog != null)
                    {
                        libLog.WriteLineError("ファイル（" + srcFilePath + "）より ファイル（" + dstFilePath + "）が新しいため コピー失敗しました。");
                    }

                    return false;
                }
            }
            catch (Exception ex)
            {
                if (libLog != null)
                {
                    libLog.WriteLineError("ファイル（" + srcFilePath + "）をファイル（" + dstFilePath + "）にコピー失敗しました。ex.Message = " + ex.Message);
                }
                
                return false;
            }

            // エラーが発生した場合は、falseを返します。
            if (libLog != null)
            {
                libLog.WriteLineError("ファイル（" + srcFilePath + "）をファイル（" + dstFilePath + "）にコピー失敗しました。");
            }

            return false;
        }

        /// <summary>
        /// ファイルコピーを行います。
        /// </summary>
        /// <param name="srcFilePath">コピー元のファイルのパス</param>
        /// <param name="dstFilePath">コピー先のファイルのパス</param>
        /// <param name="libLog">LibLogクラスのインスタンス。指定するとファイルコピーごとにログを出す。（デフォルト：null）</param>
        /// <returns>bool | true:成功   false:失敗</returns>
        public bool FileCopy(string srcFilePath, string dstFilePath, LibLog libLog = null)
        {
            try
            {
                FileInfo fileInfo = new FileInfo(srcFilePath);

                // USBフラッシュにコピーしたら、なぜかコピー先のタイムスタンプが新しくなってしまう。
                // （エクスプローラでも同じ）
                fileInfo.CopyTo(dstFilePath, true);

                // タイムスタンプを取得
                //DateTime lastWriteTime = System.IO.File.GetLastWriteTime(srcFilePath);

                // 新しいファイルのタイムスタンプを設定
                //File.SetLastWriteTime(dstFilePath, lastWriteTime);

                if (libLog != null)
                {
                    libLog.WriteLine("ファイル（" + srcFilePath + "）をファイル（" + dstFilePath + "）にコピーしました。");
                }

                return true;
            }
            catch (Exception)
            {
                if (libLog != null)
                {
                    libLog.WriteLineError("ファイル（" + srcFilePath + "）をファイル（" + dstFilePath + "）にコピー失敗しました。");
                }

                return false;
            }
        }

        /// <summary>
        /// ファイルコピーを行います。
        /// ※遅延書き込みはしないようにします。
        /// ※タイムスタンプ（更新日時）もコピーします。
        /// </summary>
        /// <param name="srcFilePath">コピー元のファイルのパス</param>
        /// <param name="dstFilePath">コピー先のファイルのパス</param>
        /// <param name="libLog">LibLogクラスのインスタンス。指定するとファイルコピーごとにログを出す。（デフォルト：null）</param>
        /// <param name="copyTimeStamp">true:タイムスタンプ（更新日時）もコピーする（デフォルト）   false:しない</param>
        /// <returns>bool | true:成功 false:失敗</returns>
        public bool FileCopyFlush(string srcFilePath, string dstFilePath, LibLog libLog = null, bool copyTimeStamp = true)
        {
            try
            {
                using (FileStream srcStream = new FileStream(srcFilePath, FileMode.Open, FileAccess.Read))
                using (FileStream dstStream = new FileStream(dstFilePath, FileMode.Create, FileAccess.Write))
                {
                    byte[] buffer = new byte[8192];
                    int bytesRead;

                    while ((bytesRead = srcStream.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        dstStream.Write(buffer, 0, bytesRead);
                    }

                    // データがディスクに確実に書き込まれるようにフラッシュします
                    dstStream.Flush(true);
                }

                if (copyTimeStamp)
                {
                    //DateTime creationTime = File.GetCreationTime(srcFilePath);
                    //DateTime lastAccessTime = File.GetLastAccessTime(srcFilePath);
                    DateTime lastWriteTime = File.GetLastWriteTime(srcFilePath);

                    //File.SetCreationTime(dstFilePath, creationTime);
                    //File.SetLastAccessTime(dstFilePath, lastAccessTime);
                    File.SetLastWriteTime(dstFilePath, lastWriteTime);

                    // アーカイブ属性を追加する（遅延書き込み防止のため）
                    File.SetAttributes(dstFilePath, File.GetAttributes(dstFilePath) | FileAttributes.Archive);

                    // アーカイブ属性を解除する
                    //File.SetAttributes(filePath, File.GetAttributes(filePath) & ~FileAttributes.Archive);
                }

                if (libLog != null)
                {
                    libLog.WriteLine("ファイル（" + srcFilePath + "）をファイル（" + dstFilePath + "）にコピーしました。");
                }

                return true;
            }
            catch (Exception ex)
            {
                // 例外（ファイルが見つからない、アクセス拒否など）を処理します
                if (libLog != null)
                {
                    libLog.WriteLineError("ファイル（" + srcFilePath + "）をファイル（" + dstFilePath + "）にコピー失敗しました。ex.Message = " + ex.Message);
                }

                return false;
            }
        }

        /// <summary>
        /// 指定されたパス（ワイルドカード含む）に該当するファイルのパスをリストにして返します。
        /// </summary>
        /// <param name="path">パス（ワイルドカード含む）</param>
        /// <returns>List＜string＞ | 該当するファイルのパスのリスト</returns>
        public List<string> GetFilePaths(string path)
        {
            string directory = Path.GetDirectoryName(path);
            string pattern = Path.GetFileName(path);

            if (directory == null)
            {
                directory = Directory.GetCurrentDirectory();
            }

            string[] files = Directory.GetFiles(directory, pattern);
            
            return files.ToList();
        }

        /// <summary>
        /// 指定されたフォルダ内に存在するファイルの数を返します。
        /// </summary>
        /// <param name="folderPath">フォルダのパス</param>
        /// <returns>int | ファイルの数</returns>
        public int GetFileCount(string folderPath)
        {
            if (!Directory.Exists(folderPath))
            {
                throw new DirectoryNotFoundException($"The directory '{folderPath}' does not exist.");
            }

            return Directory.GetFiles(folderPath).Length;
        }
    }
}
