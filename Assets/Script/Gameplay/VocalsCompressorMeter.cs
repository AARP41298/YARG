namespace YARG.Gameplay
{
    /// <summary>
    /// Live readout of the singers' mic level and the vocals compressor's gain reduction, published every
    /// gameplay frame by <see cref="GameManager"/> so the status bar can show it in builds (where the
    /// debug panel isn't available).
    /// </summary>
    public static class VocalsCompressorMeter
    {
        /// <summary>True while a song is running and at least one singer has a live mic.</summary>
        public static bool HasLiveMic { get; private set; }

        /// <summary>Loudest singer's mic level for the latest frame, in dBFS (0 = full scale).</summary>
        public static float LevelDbfs { get; private set; } = float.NegativeInfinity;

        /// <summary>
        /// Volume (0-1) currently sent to the vocal stem by the compressor, or null while it isn't compressing.
        /// </summary>
        public static float? VocalStemVolume { get; private set; }

        /// <summary>
        /// Increments every time new values are published, so readers can tell a fresh frame from a stale one.
        /// </summary>
        public static int Version { get; private set; }

        internal static void Publish(int micCount, double levelDbfs, double? vocalStemVolume)
        {
            HasLiveMic = micCount > 0;
            LevelDbfs = (float) levelDbfs;
            VocalStemVolume = (float?) vocalStemVolume;
            Version++;
        }

        internal static void Clear()
        {
            HasLiveMic = false;
            LevelDbfs = float.NegativeInfinity;
            VocalStemVolume = null;
            Version++;
        }
    }
}
