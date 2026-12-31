namespace funyaStageReader.funya2
{
    /// <summary>ステージの開始時に読み込まれる画像の指定。</summary>
    public sealed class BitmapResource
    {
        internal BitmapResource(int number, string path, string archivePath, string fileName, bool isTransparent)
        {
            Number = number;
            Path = path;
            ArchivePath = archivePath;
            FileName = fileName;
            IsTransparent = isTransparent;
        }

        /// <summary>ビットマップ番号 (0～9)。</summary>
        public int Number { get; }

        /// <summary>
        /// ファイルに書かれている画像のパス。"script/back.bmp" なら、script.f2s に格納されている back.bmp を指します。
        /// ゲームでは、script フォルダに back.bmp があればそちらが優先されます。
        /// </summary>
        public string Path { get; }

        /// <summary>
        /// 画像が格納されている .f2s ファイルのフルパス。ステージファイルのフォルダを基準にします。
        /// パスとして不正な場合や、ファイル以外から読み込んだ場合は null です。ファイルが存在するとは限りません。
        /// </summary>
        public string ArchivePath { get; }

        /// <summary>.f2s ファイルの中での画像のファイル名。</summary>
        public string FileName { get; }

        /// <summary>透過色を使う画像かどうか。</summary>
        public bool IsTransparent { get; }
    }
}
