using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace funyaStageReader.funya2
{
    /// <summary>ふにゃ 2 (ふにゃふにゃ) のステージファイル (.f2s) を読み込みます。</summary>
    public static class StageReader
    {
        private const string StageFileName = "stage.dat";
        private const string ScriptFileName = "script.c";
        private const string ResourceFileName = "resource.dat";
        private const int IdentifierSize = 4;
        private const int TitleSize = 32;
        private const int BitmapResourceCount = 10;

        /// <summary>ステージファイルを読み込みます。</summary>
        /// <param name="path">.f2s ファイルのパス。</param>
        /// <exception cref="StageFormatException">内容が不正な場合。</exception>
        /// <exception cref="IOException">ファイルを読み込めない場合。</exception>
        public static StageData Load(string path)
        {
            var fullPath = Path.GetFullPath(path);
            return Parse(StageArchive.Load(fullPath), fullPath);
        }

        /// <summary>ストリームからステージを読み込みます。ストリームは閉じません。</summary>
        /// <param name="stream">.f2s ファイルの内容。</param>
        /// <exception cref="StageFormatException">内容が不正な場合。</exception>
        public static StageData Load(Stream stream) => Parse(StageArchive.Load(stream), null);

        /// <summary>
        /// ステージファイルを読み込みます。内容が不正な場合は false を返します。
        /// ファイルが見つからないなど、読み込み自体に失敗した場合は <see cref="Load(string)"/> と同じ例外が発生します。
        /// </summary>
        /// <param name="path">.f2s ファイルのパス。</param>
        /// <param name="stage">読み込んだステージ。失敗した場合は null。</param>
        public static bool TryLoad(string path, out StageData stage)
        {
            try
            {
                stage = Load(path);
                return true;
            }
            catch (StageFormatException)
            {
                stage = null;
                return false;
            }
        }

        /// <summary>
        /// ストリームからステージを読み込みます。内容が不正な場合は false を返します。ストリームは閉じません。
        /// </summary>
        /// <param name="stream">.f2s ファイルの内容。</param>
        /// <param name="stage">読み込んだステージ。失敗した場合は null。</param>
        public static bool TryLoad(Stream stream, out StageData stage)
        {
            try
            {
                stage = Load(stream);
                return true;
            }
            catch (StageFormatException)
            {
                stage = null;
                return false;
            }
        }

        private static StageData Parse(StageArchive archive, string fullPath)
        {
            var script = archive.Find(ScriptFileName);
            if (script == null)
            {
                throw new StageFormatException(null, ScriptFileName, "ファイルが格納されていません。");
            }

            // stage.dat と resource.dat はなくてもよい。
            var title = fullPath == null ? "" : Path.GetFileNameWithoutExtension(fullPath);
            MapData map = null;
            var stageFile = archive.Find(StageFileName);
            if (stageFile != null)
            {
                map = ReadStageFile(stageFile, out title);
            }

            return new StageData(
                title,
                map,
                script.ReadAllText(),
                ReadBitmapResources(archive.Find(ResourceFileName), fullPath == null ? null : Path.GetDirectoryName(fullPath)),
                archive);
        }

        private static MapData ReadStageFile(ArchiveFile file, out string title)
        {
            var data = file.Data;
            var identifier = Encoding.ASCII.GetString(data, 0, Math.Min(IdentifierSize, data.Length));
            switch (identifier)
            {
                case "f2s0":
                    // タイトルだけの形式。32 バイトより短いこともある。
                    title = ShiftJis.GetNullTerminatedString(data, IdentifierSize, TitleSize);
                    return null;
                case "f2s1":
                    var reader = new StageDataReader(file.Name, data, IdentifierSize);
                    reader.Require(TitleSize, "タイトル");
                    title = ShiftJis.GetNullTerminatedString(data, IdentifierSize, TitleSize);
                    reader.Skip(TitleSize);
                    return MapReader.Read(reader);
                default:
                    throw new StageFormatException(file.Name, "形式", "f2s0 でも f2s1 でもありません。");
            }
        }

        private static IReadOnlyList<BitmapResource> ReadBitmapResources(ArchiveFile file, string directory)
        {
            var resources = new List<BitmapResource>();
            if (file != null)
            {
                // 画像のパスと、透過色を使うかどうかが 1 行ずつ交互に並んでいる。
                var lines = file.ReadAllText().Split(new[] { "\r\n" }, StringSplitOptions.None);
                for (var i = 0; i < BitmapResourceCount && i * 2 < lines.Length; i++)
                {
                    var path = lines[i * 2];
                    if (path.Length > 0)
                    {
                        var isTransparent = i * 2 + 1 < lines.Length && lines[i * 2 + 1].StartsWith("1", StringComparison.Ordinal);
                        var separator = path.LastIndexOfAny(new[] { '/', '\\' });
                        resources.Add(new BitmapResource(
                            i,
                            path,
                            separator > 0 ? GetArchivePath(directory, path.Substring(0, separator)) : null,
                            path.Substring(separator + 1),
                            isTransparent));
                    }
                }
            }

            return resources.AsReadOnly();
        }

        private static string GetArchivePath(string directory, string name)
        {
            if (directory == null)
            {
                return null;
            }

            try
            {
                return Path.GetFullPath(Path.Combine(directory, name + ".f2s"));
            }
            catch (Exception e) when (e is ArgumentException || e is NotSupportedException || e is PathTooLongException)
            {
                return null;
            }
        }
    }
}
